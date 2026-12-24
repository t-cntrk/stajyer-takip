using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using StajyerTakip.Api.Ayarlar;

namespace StajyerTakip.Api.Services;

public class SifrelemeServisi(IOptions<SifrelemeAyarlari> ayarlar)
{
    private const int NonceBoyutu = 12;
    private const int EtiketBoyutu = 16;

    private readonly byte[] anahtar = AnahtarCoz(ayarlar.Value.Anahtar);

    public string MetinSifrele(string metin)
    {
        return Convert.ToBase64String(Sifrele(Encoding.UTF8.GetBytes(metin)));
    }

    public string MetinCoz(string sifreliMetin)
    {
        return Encoding.UTF8.GetString(Coz(Convert.FromBase64String(sifreliMetin)));
    }

    public byte[] Sifrele(byte[] veri)
    {
        var sonuc = new byte[NonceBoyutu + EtiketBoyutu + veri.Length];
        var nonce = sonuc.AsSpan(0, NonceBoyutu);
        var etiket = sonuc.AsSpan(NonceBoyutu, EtiketBoyutu);
        var sifreli = sonuc.AsSpan(NonceBoyutu + EtiketBoyutu);

        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(anahtar, EtiketBoyutu);
        aes.Encrypt(nonce, veri, sifreli, etiket);

        return sonuc;
    }

    public byte[] Coz(byte[] sifreliVeri)
    {
        var veri = new byte[sifreliVeri.Length - NonceBoyutu - EtiketBoyutu];

        using var aes = new AesGcm(anahtar, EtiketBoyutu);
        aes.Decrypt(
            sifreliVeri.AsSpan(0, NonceBoyutu),
            sifreliVeri.AsSpan(NonceBoyutu + EtiketBoyutu),
            sifreliVeri.AsSpan(NonceBoyutu, EtiketBoyutu),
            veri);

        return veri;
    }

    private static byte[] AnahtarCoz(string metin)
    {
        var tampon = new byte[32];

        if (!Convert.TryFromBase64String(metin, tampon, out var uzunluk) || uzunluk != tampon.Length)
        {
            throw new InvalidOperationException(
                "Şifreleme anahtarı tanımlı değil veya geçersiz. README'deki şifreleme anahtarı adımını uygulayın.");
        }

        return tampon;
    }
}
