namespace StajyerTakip.Api.Entities;

public class Belge
{
    public int Id { get; set; }

    public int BasvuruId { get; set; }

    public Basvuru Basvuru { get; set; } = null!;

    public int BelgeTuruId { get; set; }

    public BelgeTuru BelgeTuru { get; set; } = null!;

    public BelgeDurumu Durum { get; set; }

    public DateOnly? SonTarih { get; set; }

    public string? Aciklama { get; set; }

    public DateTime? GonderimZamani { get; set; }

    public DateTime? HatirlatmaZamani { get; set; }

    public List<BelgeSurumu> Surumler { get; set; } = [];
}
