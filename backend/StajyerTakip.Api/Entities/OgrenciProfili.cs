namespace StajyerTakip.Api.Entities;

public class OgrenciProfili
{
    public int KullaniciId { get; set; }

    public string AdSoyad { get; set; } = "";

    public string SifreliTcKimlikNo { get; set; } = "";

    public DateOnly DogumTarihi { get; set; }

    public string Telefon { get; set; } = "";

    public string Adres { get; set; } = "";

    public string Universite { get; set; } = "";

    public string Fakulte { get; set; } = "";

    public string Bolum { get; set; } = "";

    public int Sinif { get; set; }

    public string OgrenciNo { get; set; } = "";

    public decimal GenelNotOrtalamasi { get; set; }
}
