namespace StajyerTakip.Api.Entities;

public class DurumGecmisi
{
    public int Id { get; set; }

    public int BasvuruId { get; set; }

    public BasvuruDurumu? OncekiDurum { get; set; }

    public BasvuruDurumu YeniDurum { get; set; }

    public int? NedenId { get; set; }

    public DurumNedeni? Neden { get; set; }

    public string? Aciklama { get; set; }

    public int YapanId { get; set; }

    public Kullanici Yapan { get; set; } = null!;

    public DateTime Zaman { get; set; } = DateTime.UtcNow;
}
