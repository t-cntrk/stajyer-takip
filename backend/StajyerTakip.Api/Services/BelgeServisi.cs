using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class BelgeServisi(IBelgeRepository repository, DosyaDeposu dosyaDeposu, BildirimServisi bildirimServisi)
{
    public async Task<BelgeYaniti> DosyaYukleAsync(int belgeId, IFormFile dosya, int kullaniciId, Rol rol)
    {
        var belge = await BelgeBulAsync(belgeId, kullaniciId, rol);

        if (BelgeListesi.TamamMi(belge))
        {
            throw new IsKuraliException("Tamamlanmış belgeye dosya yüklenemez.", StatusCodes.Status409Conflict);
        }

        var firmaBelgesi = belge.BelgeTuru.Yon == BelgeYonu.FirmadanOgrenciye;

        if (rol == Rol.IkYetkilisi && !firmaBelgesi)
        {
            throw new IsKuraliException("Bu belgeyi öğrenci yükler.");
        }

        var depolanan = await dosyaDeposu.KaydetAsync(dosya, belge.BelgeTuru.KabulEdilenTurler);

        belge.Surumler.Add(new BelgeSurumu
        {
            Ad = depolanan.Ad,
            DepoAdi = depolanan.DepoAdi,
            IcerikTuru = depolanan.IcerikTuru,
            Boyut = depolanan.Boyut,
            YukleyenId = kullaniciId
        });

        if (rol == Rol.Ogrenci)
        {
            belge.Durum = BelgeDurumu.Yuklendi;
            belge.Aciklama = null;
        }

        try
        {
            await repository.KaydetAsync();
        }
        catch
        {
            dosyaDeposu.Sil(depolanan.DepoAdi);
            throw;
        }

        return BelgeYaniti.Olustur((await repository.BulAsync(belgeId))!, rol == Rol.IkYetkilisi);
    }

    public async Task<BelgeYaniti> OgrenciyeGonderAsync(int belgeId, int kullaniciId, Rol rol)
    {
        var belge = await BelgeBulAsync(belgeId, kullaniciId, rol);

        if (belge.BelgeTuru.Yon != BelgeYonu.FirmadanOgrenciye || BelgeListesi.TamamMi(belge))
        {
            throw new IsKuraliException("Bu belge öğrenciye gönderilemez.", StatusCodes.Status409Conflict);
        }

        if (belge.Surumler.Count == 0)
        {
            throw new IsKuraliException("Önce belgenin dosyasını ekleyin.");
        }

        belge.GonderimZamani = DateTime.UtcNow;
        await repository.KaydetAsync();
        await bildirimServisi.BelgeGonderildiAsync(belge);

        return BelgeYaniti.Olustur(belge, firmaMi: true);
    }

    public async Task<BelgeYaniti> DegerlendirAsync(
        int belgeId, BelgeDegerlendirmeIstegi istek, int kullaniciId, Rol rol)
    {
        var belge = await BelgeBulAsync(belgeId, kullaniciId, rol);
        var aciklama = istek.Aciklama?.Trim();

        var gecerli = istek.Durum switch
        {
            BelgeDurumu.Onaylandi or BelgeDurumu.DuzeltmeIstendi => belge.Durum == BelgeDurumu.Yuklendi,
            BelgeDurumu.Muaf => !BelgeListesi.TamamMi(belge),
            _ => false
        };

        if (!gecerli)
        {
            throw new IsKuraliException("Belge bu duruma geçirilemez.", StatusCodes.Status409Conflict);
        }

        if (istek.Durum != BelgeDurumu.Onaylandi && string.IsNullOrEmpty(aciklama))
        {
            throw new IsKuraliException("Nedenini yazmalısınız.");
        }

        belge.Durum = istek.Durum;
        belge.Aciklama = istek.Durum == BelgeDurumu.Onaylandi ? null : aciklama;
        await repository.KaydetAsync();
        await bildirimServisi.BelgeDegerlendirildiAsync(belge);

        return BelgeYaniti.Olustur(belge, firmaMi: true);
    }

    public async Task<(BelgeSurumu Surum, byte[] Icerik)> DosyaGetirAsync(
        int belgeId, int surumId, int kullaniciId, Rol rol)
    {
        var belge = await BelgeBulAsync(belgeId, kullaniciId, rol);
        var surum = belge.Surumler.FirstOrDefault(s => s.Id == surumId)
            ?? throw new IsKuraliException("Dosya bulunamadı.", StatusCodes.Status404NotFound);

        return (surum, await dosyaDeposu.OkuAsync(surum.DepoAdi));
    }

    private async Task<Belge> BelgeBulAsync(int belgeId, int kullaniciId, Rol rol)
    {
        var belge = await repository.BulAsync(belgeId);

        var erisebilir = belge is not null && rol switch
        {
            Rol.IkYetkilisi => true,
            Rol.Ogrenci => belge.Basvuru.KullaniciId == kullaniciId && OgrenciGorebilirMi(belge),
            _ => false
        };

        return erisebilir
            ? belge!
            : throw new IsKuraliException("Belge bulunamadı.", StatusCodes.Status404NotFound);
    }

    private static bool OgrenciGorebilirMi(Belge belge)
    {
        return belge.BelgeTuru.Yon == BelgeYonu.OgrencidenFirmaya || belge.GonderimZamani is not null;
    }
}
