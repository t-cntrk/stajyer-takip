using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public record DevletKatkisiYaniti(
    DateOnly? FirmaImzaTarihi,
    DateOnly? OgrenciyeVerilmeTarihi,
    DateOnly? OkulaTeslimTarihi,
    string? TeslimEden)
{
    public static DevletKatkisiYaniti Olustur(DevletKatkisi katki)
    {
        return new DevletKatkisiYaniti(
            katki.FirmaImzaTarihi, katki.OgrenciyeVerilmeTarihi, katki.OkulaTeslimTarihi, katki.TeslimEden);
    }
}

public record OdemeYaniti(int Id, string Donem, decimal Tutar, DateOnly OdemeTarihi, string? DekontAdi)
{
    public static OdemeYaniti Olustur(Odeme odeme)
    {
        return new OdemeYaniti(odeme.Id, odeme.Donem, odeme.Tutar, odeme.OdemeTarihi, odeme.DekontAdi);
    }
}
