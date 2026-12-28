using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using StajyerTakip.Api.Ayarlar;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class KullaniciServisi(
    IKullaniciRepository repository,
    JetonServisi jetonServisi,
    IPasswordHasher<Kullanici> sifreleyici,
    IEpostaGonderici epostaGonderici,
    IOptions<UygulamaAyarlari> uygulamaAyarlari,
    IOptions<IlkYoneticiAyarlari> ilkYonetici,
    DenetimServisi denetimServisi,
    ILogger<KullaniciServisi> logger)
{
    private const int SayfaBoyutu = 20;
    private static readonly TimeSpan DavetSuresi = TimeSpan.FromDays(3);

    public async Task<SayfaYaniti<KullaniciYaniti>> ListeleAsync(Rol? rol, int sayfa)
    {
        sayfa = Math.Max(sayfa, 1);

        var (kullanicilar, toplam) = await repository.ListeleAsync(rol, sayfa, SayfaBoyutu);

        return new SayfaYaniti<KullaniciYaniti>(
            toplam, sayfa, SayfaBoyutu, kullanicilar.Select(KullaniciYaniti.Olustur).ToList());
    }

    public async Task<KullaniciYaniti> PersonelEkleAsync(PersonelIstegi istek)
    {
        if (istek.Rol == Rol.Ogrenci)
        {
            throw new IsKuraliException("Öğrenciler hesaplarını kendileri açar.");
        }

        var eposta = HesapServisi.EpostaDuzenle(istek.Eposta);

        if (await repository.EpostaIleBulAsync(eposta) is not null)
        {
            throw new IsKuraliException("Bu e-posta adresiyle kayıtlı bir hesap var.", StatusCodes.Status409Conflict);
        }

        var geciciSifre = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var kullanici = KullaniciOlustur(eposta, geciciSifre, istek.Rol);
        repository.Ekle(kullanici);

        denetimServisi.Ekle(DenetimIslemi.YetkiDegisikligi, eposta, $"Hesap açıldı: {istek.Rol}");

        var jeton = jetonServisi.Olustur(kullanici, JetonTuru.SifreSifirlama, DavetSuresi);
        await repository.KaydetAsync();

        try
        {
            await DavetGonderAsync(eposta, jeton);
        }
        catch (Exception hata)
        {
            logger.LogError(hata, "Davet e-postası gönderilemedi. Kullanıcı: {KullaniciId}", kullanici.Id);
            throw new IsKuraliException(
                "Hesap oluşturuldu ancak davet e-postası gönderilemedi. Kullanıcı, şifre sıfırlama ile yeni bağlantı isteyebilir.",
                StatusCodes.Status503ServiceUnavailable);
        }

        return KullaniciYaniti.Olustur(kullanici);
    }

    public async Task<KullaniciYaniti> RolDegistirAsync(int kullaniciId, Rol yeniRol, int islemiYapanId)
    {
        if (kullaniciId == islemiYapanId)
        {
            throw new IsKuraliException("Kendi rolünüzü değiştiremezsiniz.");
        }

        var kullanici = await repository.IdIleBulAsync(kullaniciId)
            ?? throw new IsKuraliException("Kullanıcı bulunamadı.", StatusCodes.Status404NotFound);

        if (kullanici.Rol != yeniRol)
        {
            denetimServisi.Ekle(DenetimIslemi.YetkiDegisikligi, kullanici.Eposta, $"{kullanici.Rol} → {yeniRol}");
            kullanici.Rol = yeniRol;
            kullanici.IkiAdimliDogrulama &= yeniRol is Rol.IkYetkilisi or Rol.Yonetici;
            kullanici.GuvenlikDamgasi = Guid.NewGuid().ToString("N");
            await repository.KaydetAsync();
        }

        return KullaniciYaniti.Olustur(kullanici);
    }

    public async Task IlkYoneticiyiOlusturAsync()
    {
        var ayar = ilkYonetici.Value;

        if (string.IsNullOrWhiteSpace(ayar.Eposta) || string.IsNullOrWhiteSpace(ayar.Sifre))
        {
            return;
        }

        if (await repository.YoneticiVarMiAsync())
        {
            return;
        }

        var kullanici = KullaniciOlustur(HesapServisi.EpostaDuzenle(ayar.Eposta), ayar.Sifre, Rol.Yonetici);
        kullanici.EpostaDogrulandi = true;
        repository.Ekle(kullanici);
        await repository.KaydetAsync();

        logger.LogInformation("İlk yönetici hesabı oluşturuldu.");
    }

    private Kullanici KullaniciOlustur(string eposta, string sifre, Rol rol)
    {
        var kullanici = new Kullanici { Eposta = eposta, SifreKarmasi = "", Rol = rol };
        kullanici.SifreKarmasi = sifreleyici.HashPassword(kullanici, sifre);

        return kullanici;
    }

    private Task DavetGonderAsync(string eposta, string jeton)
    {
        return epostaGonderici.GonderAsync(
            eposta,
            "Hesabınız oluşturuldu",
            $"""
             Merhaba,

             Stajyer Takip Sistemi'nde adınıza bir hesap açıldı.
             Şifrenizi belirlemek için aşağıdaki bağlantıya tıklayın:

             {uygulamaAyarlari.Value.WebAdres}/sifre-sifirla?jeton={jeton}

             Bağlantı 3 gün geçerlidir ve yalnızca bir kez kullanılabilir.
             """);
    }
}
