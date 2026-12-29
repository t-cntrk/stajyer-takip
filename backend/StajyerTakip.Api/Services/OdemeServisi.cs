using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class OdemeServisi(IBasvuruRepository repository, DosyaDeposu dosyaDeposu, DenetimServisi denetimServisi)
{
    public async Task EkleAsync(int basvuruId, OdemeIstegi istek)
    {
        var basvuru = await DegistirilebilirBasvuruBulAsync(basvuruId);
        var odeme = new Odeme();

        Doldur(odeme, istek);
        basvuru.Odemeler.Add(odeme);
        await DekontlaKaydetAsync(odeme, istek.Dekont);
    }

    public async Task GuncelleAsync(int basvuruId, int odemeId, OdemeIstegi istek)
    {
        var basvuru = await DegistirilebilirBasvuruBulAsync(basvuruId);
        var odeme = OdemeBul(basvuru, odemeId);
        var eskiHali = Ozet(odeme);
        var eskiDekont = odeme.DekontDepoAdi;

        Doldur(odeme, istek);
        denetimServisi.Ekle(
            DenetimIslemi.OdemeDegisikligi,
            $"{basvuru.BasvuruNo}, Ödeme",
            $"Düzenlendi: {eskiHali} → {Ozet(odeme)}{(istek.Dekont is null ? "" : ", yeni dekont yüklendi")}");
        await DekontlaKaydetAsync(odeme, istek.Dekont);

        if (eskiDekont is not null && eskiDekont != odeme.DekontDepoAdi)
        {
            dosyaDeposu.Sil(eskiDekont);
        }
    }

    public async Task SilAsync(int basvuruId, int odemeId)
    {
        var basvuru = await DegistirilebilirBasvuruBulAsync(basvuruId);
        var odeme = OdemeBul(basvuru, odemeId);

        basvuru.Odemeler.Remove(odeme);
        denetimServisi.Ekle(DenetimIslemi.OdemeDegisikligi, $"{basvuru.BasvuruNo}, Ödeme", $"Silindi: {Ozet(odeme)}");
        await repository.KaydetAsync();

        if (odeme.DekontDepoAdi is not null)
        {
            dosyaDeposu.Sil(odeme.DekontDepoAdi);
        }
    }

    public async Task DekontEkleAsync(int basvuruId, int odemeId, IFormFile dekont)
    {
        var odeme = OdemeBul(await BasvuruBulAsync(basvuruId), odemeId);

        if (odeme.DekontDepoAdi is not null)
        {
            throw new IsKuraliException("Bu ödemenin dekontu zaten yüklü.", StatusCodes.Status409Conflict);
        }

        await DekontlaKaydetAsync(odeme, dekont);
    }

    public async Task<(Odeme Odeme, byte[] Icerik)> DekontGetirAsync(int basvuruId, int odemeId)
    {
        var basvuru = await BasvuruBulAsync(basvuruId);
        var odeme = OdemeBul(basvuru, odemeId);

        if (odeme.DekontDepoAdi is null)
        {
            throw new IsKuraliException("Dosya bulunamadı.", StatusCodes.Status404NotFound);
        }

        denetimServisi.Ekle(DenetimIslemi.BelgeIndirme, $"{basvuru.BasvuruNo}, Ödeme dekontu", odeme.DekontAdi);
        await denetimServisi.KaydetAsync();

        return (odeme, await dosyaDeposu.OkuAsync(odeme.DekontDepoAdi));
    }

    private async Task DekontlaKaydetAsync(Odeme odeme, IFormFile? dekont)
    {
        var dosya = dekont is null ? null : await dosyaDeposu.KaydetAsync(dekont);

        if (dosya is not null)
        {
            odeme.DekontAdi = dosya.Ad;
            odeme.DekontDepoAdi = dosya.DepoAdi;
            odeme.DekontIcerikTuru = dosya.IcerikTuru;
        }

        try
        {
            await repository.KaydetAsync();
        }
        catch when (dosya is not null)
        {
            dosyaDeposu.Sil(dosya.DepoAdi);
            throw;
        }
    }

    private async Task<Basvuru> DegistirilebilirBasvuruBulAsync(int basvuruId)
    {
        var basvuru = await BasvuruBulAsync(basvuruId);

        return basvuru.Durum is BasvuruDurumu.StajDevamEdiyor or BasvuruDurumu.StajTamamlandi
            ? basvuru
            : throw new IsKuraliException(
                "Ödemeler yalnızca başlamış ve kapanmamış stajlarda değiştirilebilir.", StatusCodes.Status409Conflict);
    }

    private async Task<Basvuru> BasvuruBulAsync(int basvuruId)
    {
        return await repository.BulAsync(basvuruId)
            ?? throw new IsKuraliException("Başvuru bulunamadı.", StatusCodes.Status404NotFound);
    }

    private static void Doldur(Odeme odeme, OdemeIstegi istek)
    {
        if (istek.OdemeTarihi!.Value > DateOnly.FromDateTime(DateTime.Now))
        {
            throw new IsKuraliException("Ödeme tarihi ileri bir tarih olamaz.");
        }

        odeme.Donem = istek.Donem;
        odeme.Tutar = istek.Tutar!.Value;
        odeme.OdemeTarihi = istek.OdemeTarihi.Value;
    }

    private static string Ozet(Odeme odeme)
    {
        return $"{odeme.Donem}, {odeme.Tutar:0.00} TL, {odeme.OdemeTarihi:dd.MM.yyyy}";
    }

    private static Odeme OdemeBul(Basvuru basvuru, int odemeId)
    {
        return basvuru.Odemeler.FirstOrDefault(o => o.Id == odemeId)
            ?? throw new IsKuraliException("Ödeme bulunamadı.", StatusCodes.Status404NotFound);
    }
}
