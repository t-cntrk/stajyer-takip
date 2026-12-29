using Microsoft.Extensions.Options;
using StajyerTakip.Api.Ayarlar;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class VeriSilmeServisi(
    IBasvuruRepository repository,
    IKullaniciRepository kullaniciRepository,
    DosyaDeposu dosyaDeposu,
    SifrelemeServisi sifreleme,
    DenetimServisi denetimServisi,
    IOptions<UygulamaAyarlari> ayarlar)
{
    public async Task TaleptenSilAsync(int basvuruId)
    {
        var basvuru = await repository.BulAsync(basvuruId)
            ?? throw new IsKuraliException("Başvuru bulunamadı.", StatusCodes.Status404NotFound);

        await SilAsync(basvuru.KullaniciId, "Talep üzerine");
    }

    public async Task SuresiDolanlariSilAsync()
    {
        var sinir = DateTime.UtcNow.AddYears(-ayarlar.Value.SaklamaSuresiYil);

        foreach (var ogrenciId in await repository.SuresiDolanOgrencileriBulAsync(sinir))
        {
            await SilAsync(ogrenciId, "Saklama süresi doldu");
        }
    }

    private async Task SilAsync(int ogrenciId, string neden)
    {
        var ogrenci = await repository.OgrenciBulAsync(ogrenciId);

        if (ogrenci is null || ogrenci.SilinmeZamani is not null)
        {
            throw new IsKuraliException("Öğrencinin verileri zaten silinmiş.", StatusCodes.Status409Conflict);
        }

        var basvurular = new List<Basvuru>();

        foreach (var ozet in await repository.OgrencininBasvurulariAsync(ogrenciId))
        {
            basvurular.Add((await repository.BulAsync(ozet.Id))!);
        }

        if (basvurular.Any(b => !DurumKurallari.BittiMi(b.Durum)))
        {
            throw new IsKuraliException(
                "Devam eden başvurusu olan öğrencinin verileri silinemez.", StatusCodes.Status409Conflict);
        }

        var dosyalar = basvurular.SelectMany(BasvuruyuAnonimlestir).ToList();
        OgrenciyiAnonimlestir(ogrenci);

        denetimServisi.Ekle(
            DenetimIslemi.VeriSilme,
            $"Öğrenci {ogrenciId}: {string.Join(", ", basvurular.Select(b => b.BasvuruNo))}",
            neden);

        await repository.KaydetAsync();
        await kullaniciRepository.JetonlariSilAsync(ogrenciId);
        dosyalar.ForEach(dosyaDeposu.Sil);
    }

    private void OgrenciyiAnonimlestir(Kullanici ogrenci)
    {
        ogrenci.Eposta = $"silinen-{ogrenci.Id}@anonim.invalid";
        ogrenci.SifreKarmasi = "";
        ogrenci.EpostaDogrulandi = false;
        ogrenci.GuvenlikDamgasi = Guid.NewGuid().ToString("N");
        ogrenci.SilinmeZamani = DateTime.UtcNow;

        if (ogrenci.Profil is not { } profil)
        {
            return;
        }

        profil.AdSoyad = "Silinen öğrenci";
        profil.SifreliTcKimlikNo = sifreleme.MetinSifrele("");
        profil.DogumTarihi = new DateOnly(1900, 1, 1);
        profil.Telefon = "";
        profil.Adres = "";
        profil.OgrenciNo = "";
        profil.GenelNotOrtalamasi = 0;
    }

    private static List<string> BasvuruyuAnonimlestir(Basvuru basvuru)
    {
        var dosyalar = basvuru.Dosyalar.Select(d => d.DepoAdi)
            .Concat(basvuru.Belgeler.SelectMany(b => b.Surumler).Select(s => s.DepoAdi))
            .Concat(basvuru.Rapor?.Dosyalar.Select(d => d.DepoAdi) ?? [])
            .Concat(basvuru.Odemeler.Select(o => o.DekontDepoAdi).OfType<string>())
            .ToList();

        basvuru.OgrenciNotu = null;
        basvuru.TarihSapmaNedeni = null;
        basvuru.Dosyalar.Clear();
        basvuru.Gecmis.ForEach(g => g.Aciklama = null);

        foreach (var belge in basvuru.Belgeler)
        {
            belge.Aciklama = null;
            belge.Surumler.Clear();
        }

        if (basvuru.Rapor is { } rapor)
        {
            rapor.Aciklama = null;
            rapor.Dosyalar.Clear();
        }

        if (basvuru.DevletKatkisi is { } katki)
        {
            katki.TeslimEden = null;
        }

        foreach (var odeme in basvuru.Odemeler)
        {
            odeme.DekontAdi = null;
            odeme.DekontDepoAdi = null;
            odeme.DekontIcerikTuru = null;
        }

        return dosyalar;
    }
}
