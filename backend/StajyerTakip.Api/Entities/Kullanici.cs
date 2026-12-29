namespace StajyerTakip.Api.Entities;

public class Kullanici
{
    public int Id { get; set; }

    public required string Eposta { get; set; }

    public required string SifreKarmasi { get; set; }

    public Rol Rol { get; set; }

    public bool EpostaDogrulandi { get; set; }

    public bool IkiAdimliDogrulama { get; set; }

    public int HataliGirisSayisi { get; set; }

    public DateTime? KilitBitisi { get; set; }

    public string GuvenlikDamgasi { get; set; } = Guid.NewGuid().ToString("N");

    public DateTime OlusturulmaZamani { get; set; } = DateTime.UtcNow;

    public DateTime? SilinmeZamani { get; set; }

    public OgrenciProfili? Profil { get; set; }
}
