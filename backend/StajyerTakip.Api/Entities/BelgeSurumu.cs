namespace StajyerTakip.Api.Entities;

public class BelgeSurumu
{
    public int Id { get; set; }

    public int BelgeId { get; set; }

    public string Ad { get; set; } = "";

    public string DepoAdi { get; set; } = "";

    public string IcerikTuru { get; set; } = "";

    public long Boyut { get; set; }

    public bool TeslimAlindi { get; set; }

    public int YukleyenId { get; set; }

    public Kullanici Yukleyen { get; set; } = null!;

    public DateTime YuklenmeZamani { get; set; } = DateTime.UtcNow;
}
