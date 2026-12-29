using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Services;

public static class KapanisKurallari
{
    public static List<string> Eksikler(Basvuru basvuru)
    {
        var eksikler = new List<string>();

        if (basvuru.Rapor?.Durum != RaporDurumu.OkulaTeslimEdildi)
        {
            eksikler.Add("staj raporu okula teslim edilmedi");
        }

        if (basvuru.DevletKatkisi is { OkulaTeslimTarihi: null })
        {
            eksikler.Add("devlet katkısı belgesi okula teslim edilmedi");
        }

        return eksikler;
    }
}
