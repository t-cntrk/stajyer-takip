using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class JetonServisi(IKullaniciRepository repository)
{
    public string Olustur(Kullanici kullanici, JetonTuru tur, TimeSpan sure, string? kod = null)
    {
        var hamJeton = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

        repository.JetonEkle(new KullaniciJetonu
        {
            Kullanici = kullanici,
            Tur = tur,
            JetonKarmasi = KarmaHesapla(hamJeton),
            KodKarmasi = kod is null ? null : KarmaHesapla($"{hamJeton}:{kod}"),
            SonKullanma = DateTime.UtcNow.Add(sure)
        });

        return hamJeton;
    }

    public async Task<KullaniciJetonu?> GecerliJetonBulAsync(string hamJeton, JetonTuru tur)
    {
        var jeton = await repository.JetonBulAsync(KarmaHesapla(hamJeton), tur);

        if (jeton is null || jeton.KullanilmaZamani is not null || jeton.SonKullanma < DateTime.UtcNow)
        {
            return null;
        }

        return jeton;
    }

    public bool KodDogruMu(KullaniciJetonu jeton, string hamJeton, string kod)
    {
        return jeton.KodKarmasi == KarmaHesapla($"{hamJeton}:{kod}");
    }

    private static string KarmaHesapla(string metin)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(metin)));
    }
}
