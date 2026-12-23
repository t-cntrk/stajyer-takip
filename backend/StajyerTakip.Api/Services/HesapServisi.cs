using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using StajyerTakip.Api.Ayarlar;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class HesapServisi(
    IKullaniciRepository repository,
    IPasswordHasher<Kullanici> sifreleyici,
    IEpostaGonderici epostaGonderici,
    IOptions<UygulamaAyarlari> ayarlar,
    ILogger<HesapServisi> logger)
{
    private static readonly TimeSpan DogrulamaSuresi = TimeSpan.FromHours(24);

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

        var jeton = JetonOlustur(kullanici);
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
        var jeton = await repository.JetonBulAsync(KarmaHesapla(hamJeton), JetonTuru.EpostaDogrulama);

        if (jeton is null || jeton.KullanilmaZamani is not null || jeton.SonKullanma < DateTime.UtcNow)
        {
            throw new IsKuraliException("Doğrulama bağlantısı geçersiz veya süresi dolmuş.");
        }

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

        var jeton = JetonOlustur(kullanici);
        await repository.KaydetAsync();
        await DogrulamaEpostasiGonderAsync(kullanici.Eposta, jeton);
    }

    private string JetonOlustur(Kullanici kullanici)
    {
        var hamJeton = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

        repository.JetonEkle(new KullaniciJetonu
        {
            Kullanici = kullanici,
            Tur = JetonTuru.EpostaDogrulama,
            JetonKarmasi = KarmaHesapla(hamJeton),
            SonKullanma = DateTime.UtcNow.Add(DogrulamaSuresi)
        });

        return hamJeton;
    }

    private Task DogrulamaEpostasiGonderAsync(string eposta, string jeton)
    {
        var baglanti = $"{ayarlar.Value.Adres}/api/hesap/eposta-dogrula?jeton={jeton}";

        return epostaGonderici.GonderAsync(
            eposta,
            "E-posta adresinizi doğrulayın",
            $"""
             Merhaba,

             Stajyer Takip Sistemi hesabınızı doğrulamak için aşağıdaki bağlantıya tıklayın:

             {baglanti}

             Bağlantı 24 saat geçerlidir ve yalnızca bir kez kullanılabilir.
             Bu hesabı siz açmadıysanız bu e-postayı dikkate almayın.
             """);
    }

    private static string EpostaDuzenle(string eposta)
    {
        return eposta.Trim().ToLowerInvariant();
    }

    private static string KarmaHesapla(string hamJeton)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(hamJeton)));
    }
}
