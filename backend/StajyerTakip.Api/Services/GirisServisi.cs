using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class GirisServisi(
    IKullaniciRepository repository,
    JetonServisi jetonServisi,
    IPasswordHasher<Kullanici> sifreleyici,
    IEpostaGonderici epostaGonderici)
{
    private const int EnFazlaHataliGiris = 5;
    private static readonly TimeSpan KilitSuresi = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan KodSuresi = TimeSpan.FromMinutes(10);

    public async Task<(Kullanici Kullanici, string? KodJetonu)> GirisYapAsync(GirisIstegi istek)
    {
        var kullanici = await repository.EpostaIleBulAsync(HesapServisi.EpostaDuzenle(istek.Eposta))
            ?? throw new IsKuraliException("E-posta veya şifre hatalı.", StatusCodes.Status401Unauthorized);

        KilitKontrolEt(kullanici);

        var sonuc = sifreleyici.VerifyHashedPassword(kullanici, kullanici.SifreKarmasi, istek.Sifre);

        if (sonuc == PasswordVerificationResult.Failed)
        {
            await HataliGirisKaydetAsync(kullanici);
            throw new IsKuraliException("E-posta veya şifre hatalı.", StatusCodes.Status401Unauthorized);
        }

        if (kullanici.IkiAdimliDogrulama)
        {
            return (kullanici, await KodGonderAsync(kullanici));
        }

        await BasariliGirisKaydetAsync(kullanici);

        return (kullanici, null);
    }

    public async Task<Kullanici> KodDogrulaAsync(GirisKoduIstegi istek)
    {
        var jeton = await jetonServisi.GecerliJetonBulAsync(istek.Jeton, JetonTuru.IkiAdimliGiris)
            ?? throw new IsKuraliException("Kodun süresi dolmuş. Lütfen yeniden giriş yapın.", StatusCodes.Status401Unauthorized);

        var kullanici = jeton.Kullanici;
        KilitKontrolEt(kullanici);

        if (!jetonServisi.KodDogruMu(jeton, istek.Jeton, istek.Kod))
        {
            await HataliGirisKaydetAsync(kullanici);
            throw new IsKuraliException("Kod hatalı.", StatusCodes.Status401Unauthorized);
        }

        jeton.KullanilmaZamani = DateTime.UtcNow;
        await BasariliGirisKaydetAsync(kullanici);

        return kullanici;
    }

    public async Task<Kullanici> KullaniciGetirAsync(int kullaniciId)
    {
        return await repository.IdIleBulAsync(kullaniciId)
            ?? throw new IsKuraliException("Kullanıcı bulunamadı.", StatusCodes.Status404NotFound);
    }

    public async Task IkiAdimliAyarlaAsync(int kullaniciId, bool acik)
    {
        var kullanici = await KullaniciGetirAsync(kullaniciId);

        kullanici.IkiAdimliDogrulama = acik;
        await repository.KaydetAsync();
    }

    private static void KilitKontrolEt(Kullanici kullanici)
    {
        if (kullanici.KilitBitisi is not { } kilitBitisi || kilitBitisi <= DateTime.UtcNow)
        {
            return;
        }

        var kalanDakika = (int)Math.Ceiling((kilitBitisi - DateTime.UtcNow).TotalMinutes);

        throw new IsKuraliException(
            $"Çok fazla hatalı deneme yapıldı. {kalanDakika} dakika sonra tekrar deneyin.",
            StatusCodes.Status423Locked);
    }

    private async Task HataliGirisKaydetAsync(Kullanici kullanici)
    {
        kullanici.HataliGirisSayisi++;

        if (kullanici.HataliGirisSayisi >= EnFazlaHataliGiris)
        {
            kullanici.HataliGirisSayisi = 0;
            kullanici.KilitBitisi = DateTime.UtcNow.Add(KilitSuresi);
        }

        await repository.KaydetAsync();
    }

    private async Task BasariliGirisKaydetAsync(Kullanici kullanici)
    {
        kullanici.HataliGirisSayisi = 0;
        kullanici.KilitBitisi = null;
        await repository.KaydetAsync();
    }

    private async Task<string> KodGonderAsync(Kullanici kullanici)
    {
        await repository.KullanilmamisJetonlariSilAsync(kullanici.Id, JetonTuru.IkiAdimliGiris);

        var kod = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var jeton = jetonServisi.Olustur(kullanici, JetonTuru.IkiAdimliGiris, KodSuresi, kod);
        await repository.KaydetAsync();

        await epostaGonderici.GonderAsync(
            kullanici.Eposta,
            "Giriş kodunuz",
            $"""
             Merhaba,

             Giriş kodunuz: {kod}

             Kod 10 dakika geçerlidir. Giriş yapmaya çalışan siz değilseniz şifrenizi değiştirin.
             """);

        return jeton;
    }
}
