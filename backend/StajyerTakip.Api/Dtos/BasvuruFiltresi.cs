using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public class BasvuruFiltresi
{
    public BasvuruDurumu? Durum { get; set; }

    public StajTuru? StajTuru { get; set; }

    public string? Bolum { get; set; }

    public DateOnly? Baslangic { get; set; }

    public DateOnly? Bitis { get; set; }

    public int? SorumluId { get; set; }

    public bool EksikBelge { get; set; }

    public string? Arama { get; set; }

    public int Sayfa { get; set; } = 1;

    public int SayfaBoyutu { get; set; } = 20;
}
