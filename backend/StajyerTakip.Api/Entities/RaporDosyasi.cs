namespace StajyerTakip.Api.Entities;

public class RaporDosyasi
{
    public int Id { get; set; }

    public int RaporId { get; set; }

    public string Ad { get; set; } = "";

    public string DepoAdi { get; set; } = "";

    public string IcerikTuru { get; set; } = "";

    public long Boyut { get; set; }

    public bool Imzali { get; set; }

    public DateTime YuklenmeZamani { get; set; } = DateTime.UtcNow;
}
