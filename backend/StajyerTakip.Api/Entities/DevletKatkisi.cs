namespace StajyerTakip.Api.Entities;

public class DevletKatkisi
{
    public int Id { get; set; }

    public int BasvuruId { get; set; }

    public DateOnly? FirmaImzaTarihi { get; set; }

    public DateOnly? OgrenciyeVerilmeTarihi { get; set; }

    public DateOnly? OkulaTeslimTarihi { get; set; }

    public string? TeslimEden { get; set; }
}
