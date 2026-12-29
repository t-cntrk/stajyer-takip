using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Services;

public static class HatirlatmaKurallari
{
    public const int BelgeIcinKalanGun = 3;

    public const int RaporIcinGecenGun = 7;

    public static List<Belge> HatirlatilacakBelgeler(Basvuru basvuru, DateOnly bugun)
    {
        if (basvuru.Durum is not (BasvuruDurumu.KabulEdildi or BasvuruDurumu.StajDevamEdiyor))
        {
            return [];
        }

        return basvuru.Belgeler
            .Where(b => b.HatirlatmaZamani is null
                && b.Durum is (BelgeDurumu.Bekleniyor or BelgeDurumu.DuzeltmeIstendi)
                && b.SonTarih <= bugun.AddDays(BelgeIcinKalanGun)
                && (b.BelgeTuru.Yon == BelgeYonu.OgrencidenFirmaya || b.GonderimZamani is not null))
            .ToList();
    }

    public static bool RaporHatirlatilsinMi(Basvuru basvuru, DateOnly bugun)
    {
        return basvuru.Durum == BasvuruDurumu.StajTamamlandi
            && basvuru.Rapor is { Durum: RaporDurumu.Bekleniyor, HatirlatmaZamani: null }
            && basvuru.KesinBitis <= bugun.AddDays(-RaporIcinGecenGun);
    }
}
