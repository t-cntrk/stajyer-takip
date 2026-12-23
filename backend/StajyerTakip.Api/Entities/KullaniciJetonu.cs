namespace StajyerTakip.Api.Entities;

public class KullaniciJetonu
{
    public int Id { get; set; }

    public int KullaniciId { get; set; }

    public Kullanici Kullanici { get; set; } = null!;

    public JetonTuru Tur { get; set; }

    public required string JetonKarmasi { get; set; }

    public string? KodKarmasi { get; set; }

    public DateTime SonKullanma { get; set; }

    public DateTime? KullanilmaZamani { get; set; }
}
