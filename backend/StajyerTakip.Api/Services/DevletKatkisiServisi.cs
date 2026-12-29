using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class DevletKatkisiServisi(
    IBasvuruRepository repository,
    IBelgeRepository belgeRepository,
    DosyaDeposu dosyaDeposu)
{
    public async Task IsaretleAsync(int basvuruId, bool isaretli)
    {
        var basvuru = await BasvuruBulAsync(basvuruId);

        if (basvuru.Durum is not (BasvuruDurumu.KabulEdildi
            or BasvuruDurumu.StajDevamEdiyor
            or BasvuruDurumu.StajTamamlandi))
        {
            throw new IsKuraliException(
                "Devlet katkısı yalnızca kabul edilen ve kapanmamış stajlarda işaretlenebilir.",
                StatusCodes.Status409Conflict);
        }

        if (isaretli && basvuru.DevletKatkisi is null)
        {
            var tur = (await belgeRepository.TurleriListeleAsync()).FirstOrDefault(t => t.DevletKatkisi && t.Aktif)
                ?? throw new IsKuraliException("Devlet katkısı belge türü kullanımda değil.");

            basvuru.DevletKatkisi = new DevletKatkisi();
            basvuru.Belgeler.Add(new Belge { BelgeTuru = tur, Durum = BelgeDurumu.Bekleniyor });
        }

        if (!isaretli && basvuru.DevletKatkisi is not null)
        {
            var belge = BelgeBul(basvuru);

            if (belge.Surumler.Count > 0)
            {
                throw new IsKuraliException(
                    "Devlet katkısı belgesi hazırlandığı için işaret kaldırılamaz.", StatusCodes.Status409Conflict);
            }

            basvuru.Belgeler.Remove(belge);
            basvuru.DevletKatkisi = null;
        }

        await repository.KaydetAsync();
    }

    public async Task AdimKaydetAsync(int basvuruId, DevletKatkisiAdimIstegi istek, int kullaniciId)
    {
        var basvuru = await BasvuruBulAsync(basvuruId);
        var katki = basvuru.DevletKatkisi
            ?? throw new IsKuraliException("Bu stajda devlet katkısı talep edilmiyor.", StatusCodes.Status409Conflict);
        var belge = BelgeBul(basvuru);
        var tarih = istek.Tarih!.Value;

        if (istek.Adim != SonrakiAdim(katki))
        {
            throw new IsKuraliException("Adımlar sırayla kaydedilmelidir.", StatusCodes.Status409Conflict);
        }

        if (belge.Surumler.Count == 0)
        {
            throw new IsKuraliException("Önce belgenin dosyasını ekleyin.");
        }

        var oncekiTarih = katki.OgrenciyeVerilmeTarihi ?? katki.FirmaImzaTarihi;

        if (tarih > DateOnly.FromDateTime(DateTime.Now) || tarih < oncekiTarih)
        {
            throw new IsKuraliException("Tarih, önceki adımdan eski veya bugünden ileri olamaz.");
        }

        if (istek.Adim == DevletKatkisiAdimi.OkulaTeslimEdildi)
        {
            await OkulaTeslimEtAsync(katki, belge, istek, kullaniciId);
            return;
        }

        if (istek.Adim == DevletKatkisiAdimi.FirmaImzaladi)
        {
            katki.FirmaImzaTarihi = tarih;
        }
        else
        {
            katki.OgrenciyeVerilmeTarihi = tarih;
            belge.GonderimZamani = DateTime.UtcNow;
        }

        await repository.KaydetAsync();
    }

    private async Task OkulaTeslimEtAsync(
        DevletKatkisi katki, Belge belge, DevletKatkisiAdimIstegi istek, int kullaniciId)
    {
        if (string.IsNullOrWhiteSpace(istek.TeslimEden))
        {
            throw new IsKuraliException("Teslim eden kişiyi yazın.");
        }

        var dosya = istek.AlindiBelgesi is null ? null : await dosyaDeposu.KaydetAsync(istek.AlindiBelgesi);

        if (dosya is not null)
        {
            belge.Surumler.Add(new BelgeSurumu
            {
                Ad = dosya.Ad,
                DepoAdi = dosya.DepoAdi,
                IcerikTuru = dosya.IcerikTuru,
                Boyut = dosya.Boyut,
                TeslimAlindi = true,
                YukleyenId = kullaniciId
            });
        }

        katki.OkulaTeslimTarihi = istek.Tarih;
        katki.TeslimEden = istek.TeslimEden.Trim();
        belge.Durum = BelgeDurumu.Onaylandi;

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

    private async Task<Basvuru> BasvuruBulAsync(int basvuruId)
    {
        return await repository.BulAsync(basvuruId)
            ?? throw new IsKuraliException("Başvuru bulunamadı.", StatusCodes.Status404NotFound);
    }

    private static Belge BelgeBul(Basvuru basvuru)
    {
        return basvuru.Belgeler.First(b => b.BelgeTuru.DevletKatkisi);
    }

    private static DevletKatkisiAdimi? SonrakiAdim(DevletKatkisi katki)
    {
        return katki switch
        {
            { FirmaImzaTarihi: null } => DevletKatkisiAdimi.FirmaImzaladi,
            { OgrenciyeVerilmeTarihi: null } => DevletKatkisiAdimi.OgrenciyeVerildi,
            { OkulaTeslimTarihi: null } => DevletKatkisiAdimi.OkulaTeslimEdildi,
            _ => null
        };
    }
}
