namespace StajyerTakip.Api.Entities;

public class Basvuru
{
    public int Id { get; set; }

    public string BasvuruNo { get; set; } = null!;

    public int KullaniciId { get; set; }

    public Kullanici Kullanici { get; set; } = null!;

    public StajTuru StajTuru { get; set; }

    public int IstenenIsGunu { get; set; }

    public DateOnly EnErkenBaslangic { get; set; }

    public DateOnly EnGecBitis { get; set; }

    public string TercihEdilenBirim { get; set; } = "";

    public string? OgrenciNotu { get; set; }

    public BasvuruDurumu Durum { get; set; }

    public DateOnly? KesinBaslangic { get; set; }

    public DateOnly? KesinBitis { get; set; }

    public int? KesinIsGunu { get; set; }

    public string? TarihSapmaNedeni { get; set; }

    public int? EgiticiId { get; set; }

    public Kullanici? Egitici { get; set; }

    public int? SorumluId { get; set; }

    public Kullanici? Sorumlu { get; set; }

    public DateTime KvkkOnayZamani { get; set; }

    public string KvkkMetinSurumu { get; set; } = "";

    public DateTime OlusturulmaZamani { get; set; } = DateTime.UtcNow;

    public List<BasvuruDosyasi> Dosyalar { get; set; } = [];

    public List<DurumGecmisi> Gecmis { get; set; } = [];

    public List<Mulakat> Mulakatlar { get; set; } = [];

    public List<Belge> Belgeler { get; set; } = [];

    public Rapor? Rapor { get; set; }

    public DevletKatkisi? DevletKatkisi { get; set; }

    public List<Odeme> Odemeler { get; set; } = [];
}
