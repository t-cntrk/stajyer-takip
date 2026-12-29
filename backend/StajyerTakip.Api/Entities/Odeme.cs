namespace StajyerTakip.Api.Entities;

public class Odeme
{
    public int Id { get; set; }

    public int BasvuruId { get; set; }

    public string Donem { get; set; } = "";

    public decimal Tutar { get; set; }

    public DateOnly OdemeTarihi { get; set; }

    public string? DekontAdi { get; set; }

    public string? DekontDepoAdi { get; set; }

    public string? DekontIcerikTuru { get; set; }
}
