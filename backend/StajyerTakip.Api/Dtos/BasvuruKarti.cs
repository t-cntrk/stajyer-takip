using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public record PersonelYaniti(int Id, string Eposta, Rol Rol);

public record BasvuruKarti(
    int Id,
    string BasvuruNo,
    string AdSoyad,
    string Universite,
    string Bolum,
    StajTuru StajTuru,
    BasvuruDurumu Durum,
    int IsGunu,
    DateOnly Baslangic,
    DateOnly Bitis,
    string? Sorumlu,
    DateTime OlusturulmaZamani)
{
    public static BasvuruKarti Olustur(Basvuru basvuru)
    {
        var profil = basvuru.Kullanici.Profil!;

        return new BasvuruKarti(
            basvuru.Id,
            basvuru.BasvuruNo,
            profil.AdSoyad,
            profil.Universite,
            profil.Bolum,
            basvuru.StajTuru,
            basvuru.Durum,
            basvuru.KesinIsGunu ?? basvuru.IstenenIsGunu,
            basvuru.KesinBaslangic ?? basvuru.EnErkenBaslangic,
            basvuru.KesinBitis ?? basvuru.EnGecBitis,
            basvuru.Sorumlu?.Eposta,
            basvuru.OlusturulmaZamani);
    }
}
