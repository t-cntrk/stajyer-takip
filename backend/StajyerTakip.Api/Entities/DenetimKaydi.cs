namespace StajyerTakip.Api.Entities;

public class DenetimKaydi
{
    public long Id { get; set; }

    public DenetimIslemi Islem { get; set; }

    public string Nesne { get; set; } = "";

    public string? Ayrinti { get; set; }

    public int YapanId { get; set; }

    public string YapanEposta { get; set; } = "";

    public DateTime Zaman { get; set; } = DateTime.UtcNow;
}
