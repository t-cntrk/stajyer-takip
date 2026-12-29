using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Services;

public static class DurumKurallari
{
    private static readonly Dictionary<BasvuruDurumu, BasvuruDurumu[]> Gecisler = new()
    {
        [BasvuruDurumu.BasvuruAlindi] = [BasvuruDurumu.IncelemeyeAlindi, BasvuruDurumu.OgrenciVazgecti],
        [BasvuruDurumu.IncelemeyeAlindi] =
            [BasvuruDurumu.MulakatYapildi, BasvuruDurumu.Reddedildi, BasvuruDurumu.OgrenciVazgecti],
        [BasvuruDurumu.MulakatYapildi] =
            [BasvuruDurumu.KabulEdildi, BasvuruDurumu.Reddedildi, BasvuruDurumu.OgrenciVazgecti],
        [BasvuruDurumu.KabulEdildi] = [BasvuruDurumu.StajDevamEdiyor],
        [BasvuruDurumu.StajDevamEdiyor] = [BasvuruDurumu.StajTamamlandi],
        [BasvuruDurumu.StajTamamlandi] = [BasvuruDurumu.Kapandi],
        [BasvuruDurumu.Kapandi] = [],
        [BasvuruDurumu.Reddedildi] = [],
        [BasvuruDurumu.OgrenciVazgecti] = []
    };

    public static List<BasvuruDurumu> SonrakiDurumlar(BasvuruDurumu durum)
    {
        return [.. Gecisler[durum]];
    }

    public static bool GecilebilirMi(BasvuruDurumu mevcut, BasvuruDurumu yeni)
    {
        return Gecisler[mevcut].Contains(yeni);
    }

    public static bool BittiMi(BasvuruDurumu durum)
    {
        return Gecisler[durum].Length == 0;
    }

    public static bool NedenGerekliMi(BasvuruDurumu yeni)
    {
        return yeni is BasvuruDurumu.Reddedildi or BasvuruDurumu.OgrenciVazgecti;
    }
}
