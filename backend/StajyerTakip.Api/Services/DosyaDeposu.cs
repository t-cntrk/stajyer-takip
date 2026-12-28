using Microsoft.Extensions.Options;
using StajyerTakip.Api.Ayarlar;
using StajyerTakip.Api.Hatalar;

namespace StajyerTakip.Api.Services;

public record DepolananDosya(string Ad, string DepoAdi, string IcerikTuru, long Boyut);

public class DosyaDeposu(
    SifrelemeServisi sifreleme,
    IOptions<DepolamaAyarlari> ayarlar,
    IWebHostEnvironment ortam)
{
    private const long EnFazlaBoyut = 10 * 1024 * 1024;

    private const string ButunTurler = "pdf,jpg,png";

    private static readonly Dictionary<string, (string IcerikTuru, byte[] Imza)> Turler = new()
    {
        ["pdf"] = ("application/pdf", "%PDF-"u8.ToArray()),
        ["jpg"] = ("image/jpeg", [0xFF, 0xD8, 0xFF]),
        ["png"] = ("image/png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])
    };

    private readonly string klasor = Path.Combine(ortam.ContentRootPath, ayarlar.Value.Klasor);

    public async Task<DepolananDosya> KaydetAsync(IFormFile dosya, string kabulEdilenTurler = ButunTurler)
    {
        var ad = Path.GetFileName(dosya.FileName);

        if (dosya.Length > EnFazlaBoyut)
        {
            throw new IsKuraliException($"\"{ad}\" çok büyük. Dosyalar en fazla 10 MB olabilir.");
        }

        var uzanti = Path.GetExtension(ad).TrimStart('.').ToLowerInvariant().Replace("jpeg", "jpg");

        if (!kabulEdilenTurler.Split(',').Contains(uzanti) || !Turler.TryGetValue(uzanti, out var tur))
        {
            throw new IsKuraliException(
                $"\"{ad}\" yüklenemedi. Kabul edilen dosya türleri: {kabulEdilenTurler.ToUpperInvariant().Replace(",", ", ")}.");
        }

        if (ad.Length > 200)
        {
            throw new IsKuraliException("Dosya adı en fazla 200 karakter olabilir.");
        }

        using var bellek = new MemoryStream();
        await dosya.CopyToAsync(bellek);
        var icerik = bellek.ToArray();

        if (!icerik.AsSpan().StartsWith(tur.Imza))
        {
            throw new IsKuraliException($"\"{ad}\" dosyasının içeriği uzantısıyla uyuşmuyor veya dosya bozuk.");
        }

        return await IcerikKaydetAsync(ad, icerik, tur.IcerikTuru);
    }

    public async Task<DepolananDosya> IcerikKaydetAsync(string ad, byte[] icerik, string icerikTuru)
    {
        var depoAdi = Guid.NewGuid().ToString("N");

        Directory.CreateDirectory(klasor);
        await File.WriteAllBytesAsync(Path.Combine(klasor, depoAdi), sifreleme.Sifrele(icerik));

        return new DepolananDosya(ad, depoAdi, icerikTuru, icerik.Length);
    }

    public async Task<byte[]> OkuAsync(string depoAdi)
    {
        return sifreleme.Coz(await File.ReadAllBytesAsync(Path.Combine(klasor, depoAdi)));
    }

    public void Sil(string depoAdi)
    {
        File.Delete(Path.Combine(klasor, depoAdi));
    }
}
