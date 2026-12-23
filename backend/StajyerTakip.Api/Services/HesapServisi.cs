using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using StajyerTakip.Api.Ayarlar;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class HesapServisi(
    IKullaniciRepository repository,
    JetonServisi jetonServisi,
    IPasswordHasher<Kullanici> sifreleyici,
    IEpostaGonderici epostaGonderici,
    IOptions<UygulamaAyarlari> ayarlar,
    ILogger<HesapServisi> logger)
{
    private static readonly TimeSpan DogrulamaSuresi = TimeSpan.FromHours(24);
    private static readonly TimeSpan SifirlamaSuresi = TimeSpan.FromHours(1);

    public async Task KayitOlAsync(KayitIstegi istek)
    {
        var eposta = EpostaDuzenle(istek.Eposta);

        if (await repository.EpostaIleBulAsync(eposta) is not null)
        {
            throw new IsKuraliException("Bu e-posta adresiyle kayıtlı bir hesap var.", StatusCodes.Status409Conflict);
        }

        var kullanici = new Kullanici { Eposta = eposta, SifreKarmasi = "", Rol = Rol.Ogrenci };
        kullanici.SifreKarmasi = sifreleyici.HashPassword(kullanici, istek.Sifre);
        repository.Ekle(kullanici);

        var jeton = jetonServisi.Olustur(kullanici, JetonTuru.EpostaDogrulama, DogrulamaSuresi);
        await repository.KaydetAsync();

        try
        {
            await DogrulamaEpostasiGonderAsync(eposta, jeton);
        }
        catch (Exception hata)
        {
            logger.LogError(hata, "Doğrulama e-postası gönderilemedi. Kullanıcı: {KullaniciId}", kullanici.Id);
            throw new IsKuraliException(
                "Hesabınız oluşturuldu ancak doğrulama e-postası gönderilemedi. Lütfen yeni bağlantı isteyin.",
                StatusCodes.Status503ServiceUnavailable);
        }
    }

    public async Task EpostaDogrulaAsync(string hamJeton)
    {
        var jeton = await jetonServisi.GecerliJetonBulAsync(hamJeton, JetonTuru.EpostaDogrulama)
            ?? throw new IsKuraliException("Doğrulama bağlantısı geçersiz veya süresi dolmuş.");

        jeton.KullanilmaZamani = DateTime.UtcNow;
        jeton.Kullanici.EpostaDogrulandi = true;
        await repository.KaydetAsync();
    }

    public async Task DogrulamaYenileAsync(string eposta)
    {
        var kullanici = await repository.EpostaIleBulAsync(EpostaDuzenle(eposta));

        if (kullanici is null || kullanici.EpostaDogrulandi)
        {
            return;
        }

        await repository.KullanilmamisJetonlariSilAsync(kullanici.Id, JetonTuru.EpostaDogrulama);

        var jeton = jetonServisi.Olustur(kullanici, JetonTuru.EpostaDogrulama, DogrulamaSuresi);
        await repository.KaydetAsync();
        await DogrulamaEpostasiGonderAsync(kullanici.Eposta, jeton);
    }

    public async Task SifreSifirlamaIsteAsync(string eposta)
    {
        var kullanici = await repository.EpostaIleBulAsync(EpostaDuzenle(eposta));

        if (kullanici is null)
        {
            return;
        }

        await repository.KullanilmamisJetonlariSilAsync(kullanici.Id, JetonTuru.SifreSifirlama);

        var jeton = jetonServisi.Olustur(kullanici, JetonTuru.SifreSifirlama, SifirlamaSuresi);
        await repository.KaydetAsync();

        await epostaGonderici.GonderAsync(
            kullanici.Eposta,
            "Şifrenizi sıfırlayın",
            $"""
             Merhaba,

             Yeni şifre belirlemek için aşağıdaki bağlantıya tıklayın:

             {ayarlar.Value.WebAdres}/sifre-sifirla?jeton={jeton}

             Bağlantı 1 saat geçerlidir ve yalnızca bir kez kullanılabilir.
             Bu isteği siz yapmadıysanız bu e-postayı dikkate almayın, şifreniz değişmez.
             """);
    }

    public async Task SifreSifirlaAsync(SifreSifirlamaIstegi istek)
    {
        var jeton = await jetonServisi.GecerliJetonBulAsync(istek.Jeton, JetonTuru.SifreSifirlama)
            ?? throw new IsKuraliException("Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş.");

        var kullanici = jeton.Kullanici;
        kullanici.SifreKarmasi = sifreleyici.HashPassword(kullanici, istek.YeniSifre);
        kullanici.EpostaDogrulandi = true;
        kullanici.GuvenlikDamgasi = Guid.NewGuid().ToString("N");
        kullanici.HataliGirisSayisi = 0;
        kullanici.KilitBitisi = null;
        jeton.KullanilmaZamani = DateTime.UtcNow;

        await repository.KullanilmamisJetonlariSilAsync(kullanici.Id, JetonTuru.IkiAdimliGiris);
        await repository.KaydetAsync();
    }

    public static string EpostaDuzenle(string eposta)
    {
        return eposta.Trim().ToLowerInvariant();
    }

    private Task DogrulamaEpostasiGonderAsync(string eposta, string jeton)
    {
        return epostaGonderici.GonderAsync(
            eposta,
            "E-posta adresinizi doğrulayın",
            $"""
             Merhaba,

             Stajyer Takip Sistemi hesabınızı doğrulamak için aşağıdaki bağlantıya tıklayın:

             {ayarlar.Value.Adres}/api/hesap/eposta-dogrula?jeton={jeton}

             Bağlantı 24 saat geçerlidir ve yalnızca bir kez kullanılabilir.
             Bu hesabı siz açmadıysanız bu e-postayı dikkate almayın.
             """);
    }
}
