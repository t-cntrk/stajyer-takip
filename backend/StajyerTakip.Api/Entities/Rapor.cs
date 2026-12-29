namespace StajyerTakip.Api.Entities;

public class Rapor
{
    public int Id { get; set; }

    public int BasvuruId { get; set; }

    public Basvuru Basvuru { get; set; } = null!;

    public RaporDurumu Durum { get; set; }

    public string? Aciklama { get; set; }

    public int? OnaylayanId { get; set; }

    public Kullanici? Onaylayan { get; set; }

    public DateTime? OnayZamani { get; set; }

    public DateOnly? OkulaTeslimTarihi { get; set; }

    public DateTime? HatirlatmaZamani { get; set; }

    public List<RaporDosyasi> Dosyalar { get; set; } = [];
}
