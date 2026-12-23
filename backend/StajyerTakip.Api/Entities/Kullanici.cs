namespace StajyerTakip.Api.Entities;

public class Kullanici
{
    public int Id { get; set; }

    public required string Eposta { get; set; }

    public required string SifreKarmasi { get; set; }

    public Rol Rol { get; set; }

    public bool EpostaDogrulandi { get; set; }

    public DateTime OlusturulmaZamani { get; set; } = DateTime.UtcNow;
}
