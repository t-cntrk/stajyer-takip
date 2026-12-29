using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public record BasvuruDosyasiYaniti(int Id, string Ad, long Boyut);

public record MulakatYaniti(DateTime Zaman, string Yer);

public record KabulYaniti(
    DateOnly KesinBaslangic,
    DateOnly KesinBitis,
    int KesinIsGunu,
    string? Egitici,
    string? TarihSapmaNedeni);

public record BasvuruOzeti(
    int Id,
    string BasvuruNo,
    BasvuruDurumu Durum,
    StajTuru StajTuru,
    int IstenenIsGunu,
    DateOnly EnErkenBaslangic,
    DateOnly EnGecBitis,
    DateTime OlusturulmaZamani)
{
    public static BasvuruOzeti Olustur(Basvuru basvuru)
    {
        return new BasvuruOzeti(
            basvuru.Id,
            basvuru.BasvuruNo,
            basvuru.Durum,
            basvuru.StajTuru,
            basvuru.IstenenIsGunu,
            basvuru.EnErkenBaslangic,
            basvuru.EnGecBitis,
            basvuru.OlusturulmaZamani);
    }
}

public record BasvuruYaniti(
    BasvuruOzeti Ozet,
    string AdSoyad,
    string? TcKimlikNo,
    DateOnly DogumTarihi,
    string Telefon,
    string Eposta,
    string Adres,
    string Universite,
    string Fakulte,
    string Bolum,
    int Sinif,
    string OgrenciNo,
    decimal GenelNotOrtalamasi,
    string TercihEdilenBirim,
    string? OgrenciNotu,
    List<BasvuruDosyasiYaniti> Dosyalar,
    KabulYaniti? Kabul,
    MulakatYaniti? Mulakat,
    int? SorumluId,
    List<BelgeYaniti> Belgeler,
    RaporYaniti? Rapor,
    DevletKatkisiYaniti? DevletKatkisi,
    List<OdemeYaniti> Odemeler,
    List<DurumGecmisiYaniti> Gecmis,
    List<BasvuruDurumu> SonrakiDurumlar,
    DateTime? VeriSilinmeZamani);
