namespace StajyerTakip.Api.Entities;

public class BasvuruDosyasi
{
    public int Id { get; set; }

    public int BasvuruId { get; set; }

    public string Ad { get; set; } = "";

    public string DepoAdi { get; set; } = "";

    public string IcerikTuru { get; set; } = "";

    public long Boyut { get; set; }

    public DateTime YuklenmeZamani { get; set; } = DateTime.UtcNow;
}
