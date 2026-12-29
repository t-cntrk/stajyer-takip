using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class RaporServisi(
    IRaporRepository repository,
    DosyaDeposu dosyaDeposu,
    BildirimServisi bildirimServisi,
    DenetimServisi denetimServisi)
{
    public async Task<RaporYaniti> DosyaYukleAsync(int raporId, IFormFile dosya, int kullaniciId, Rol rol)
    {
        var rapor = await RaporBulAsync(raporId, kullaniciId, rol);
        var imzali = rol == Rol.EgiticiPersonel;

        var yuklenebilir = imzali
            ? rapor.Durum == RaporDurumu.EgiticiOnayinda && rapor.OnayZamani is not null
            : rapor.Durum is RaporDurumu.Bekleniyor or RaporDurumu.Yuklendi;

        DurumuKontrolEt(yuklenebilir, "Bu aşamada rapor dosyası yüklenemez.");

        var depolanan = await dosyaDeposu.KaydetAsync(dosya, "pdf");

        rapor.Dosyalar.Add(new RaporDosyasi
        {
            Ad = depolanan.Ad,
            DepoAdi = depolanan.DepoAdi,
            IcerikTuru = depolanan.IcerikTuru,
            Boyut = depolanan.Boyut,
            Imzali = imzali
        });
        rapor.Durum = imzali ? RaporDurumu.Imzalandi : RaporDurumu.Yuklendi;
        rapor.Aciklama = null;

        try
        {
            await repository.KaydetAsync();
        }
        catch
        {
            dosyaDeposu.Sil(depolanan.DepoAdi);
            throw;
        }

        return RaporYaniti.Olustur(rapor);
    }

    public async Task<RaporYaniti> EgiticiyeGonderAsync(int raporId, int kullaniciId, Rol rol)
    {
        var rapor = await RaporBulAsync(raporId, kullaniciId, rol);

        DurumuKontrolEt(rapor.Durum == RaporDurumu.Yuklendi, "Eğitici onayına gönderilecek bir rapor yok.");

        rapor.Durum = RaporDurumu.EgiticiOnayinda;
        await repository.KaydetAsync();

        return RaporYaniti.Olustur(rapor);
    }

    public async Task<RaporYaniti> DegerlendirAsync(
        int raporId, RaporDegerlendirmeIstegi istek, int kullaniciId, Rol rol)
    {
        var rapor = await RaporBulAsync(raporId, kullaniciId, rol);

        DurumuKontrolEt(
            rapor.Durum == RaporDurumu.EgiticiOnayinda && rapor.OnayZamani is null, "Onay bekleyen bir rapor yok.");

        if (istek.Onaylandi!.Value)
        {
            rapor.OnaylayanId = kullaniciId;
            rapor.OnayZamani = DateTime.UtcNow;
            denetimServisi.Ekle(DenetimIslemi.BelgeOnayi, NesneAdi(rapor));
            await repository.KaydetAsync();

            return RaporYaniti.Olustur((await repository.BulAsync(raporId))!);
        }

        if (string.IsNullOrWhiteSpace(istek.Aciklama))
        {
            throw new IsKuraliException("Nedenini yazmalısınız.");
        }

        rapor.Durum = RaporDurumu.Bekleniyor;
        rapor.Aciklama = istek.Aciklama.Trim();
        denetimServisi.Ekle(DenetimIslemi.BelgeDuzeltme, NesneAdi(rapor), rapor.Aciklama);
        await repository.KaydetAsync();
        await bildirimServisi.RaporDuzeltmesiIstendiAsync(rapor);

        return RaporYaniti.Olustur(rapor);
    }

    public async Task<RaporYaniti> OkulaTeslimEtAsync(int raporId, DateOnly tarih, int kullaniciId, Rol rol)
    {
        var rapor = await RaporBulAsync(raporId, kullaniciId, rol);

        DurumuKontrolEt(rapor.Durum == RaporDurumu.Imzalandi, "Yalnızca imzalanmış rapor okula teslim edilebilir.");

        if (tarih > DateOnly.FromDateTime(DateTime.Now) || tarih < DateOnly.FromDateTime(rapor.OnayZamani!.Value))
        {
            throw new IsKuraliException("Teslim tarihi, onay tarihi ile bugün arasında olmalıdır.");
        }

        rapor.Durum = RaporDurumu.OkulaTeslimEdildi;
        rapor.OkulaTeslimTarihi = tarih;
        await repository.KaydetAsync();

        return RaporYaniti.Olustur(rapor);
    }

    public async Task<(RaporDosyasi Dosya, byte[] Icerik)> DosyaGetirAsync(
        int raporId, int dosyaId, int kullaniciId, Rol rol)
    {
        var rapor = await RaporBulAsync(raporId, kullaniciId, rol);
        var dosya = rapor.Dosyalar.FirstOrDefault(d => d.Id == dosyaId)
            ?? throw new IsKuraliException("Dosya bulunamadı.", StatusCodes.Status404NotFound);

        denetimServisi.Ekle(DenetimIslemi.BelgeIndirme, NesneAdi(rapor), dosya.Ad);
        await denetimServisi.KaydetAsync();

        return (dosya, await dosyaDeposu.OkuAsync(dosya.DepoAdi));
    }

    private async Task<Rapor> RaporBulAsync(int raporId, int kullaniciId, Rol rol)
    {
        var rapor = await repository.BulAsync(raporId);

        var erisebilir = rapor is not null && rol switch
        {
            Rol.IkYetkilisi => true,
            Rol.Ogrenci => rapor.Basvuru.KullaniciId == kullaniciId,
            Rol.EgiticiPersonel => rapor.Basvuru.EgiticiId == kullaniciId,
            _ => false
        };

        return erisebilir
            ? rapor!
            : throw new IsKuraliException("Rapor bulunamadı.", StatusCodes.Status404NotFound);
    }

    private static void DurumuKontrolEt(bool gecerli, string mesaj)
    {
        if (!gecerli)
        {
            throw new IsKuraliException(mesaj, StatusCodes.Status409Conflict);
        }
    }

    private static string NesneAdi(Rapor rapor)
    {
        return $"{rapor.Basvuru.BasvuruNo}, Staj raporu";
    }
}
