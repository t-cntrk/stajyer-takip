namespace StajyerTakip.Api.Entities;

public class BelgeTuru
{
    public int Id { get; set; }

    public string Ad { get; set; } = "";

    public string? Aciklama { get; set; }

    public BelgeYonu Yon { get; set; }

    public bool Zorunlu { get; set; }

    public StajTuru? GecerliStajTuru { get; set; }

    public string KabulEdilenTurler { get; set; } = "pdf,jpg,png";

    public string? Sablon { get; set; }

    public int? SonTarihGunu { get; set; }

    public bool DevletKatkisi { get; set; }

    public bool Aktif { get; set; } = true;
}
