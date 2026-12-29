using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Services;

public static class BelgeListesi
{
    public static List<Belge> Olustur(IEnumerable<BelgeTuru> turler, StajTuru stajTuru, DateOnly baslangic)
    {
        return turler
            .Where(tur => tur.Aktif && !tur.DevletKatkisi && (tur.GecerliStajTuru is null || tur.GecerliStajTuru == stajTuru))
            .Select(tur => new Belge
            {
                BelgeTuru = tur,
                Durum = BelgeDurumu.Bekleniyor,
                SonTarih = tur.SonTarihGunu is { } gun ? baslangic.AddDays(-gun) : null
            })
            .ToList();
    }

    public static bool TamamMi(Belge belge)
    {
        return belge.Durum is BelgeDurumu.Onaylandi or BelgeDurumu.Muaf;
    }

    public static bool EksikVarMi(IEnumerable<Belge> belgeler)
    {
        return belgeler.Any(belge => belge.BelgeTuru.Zorunlu && !TamamMi(belge));
    }
}
