using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public record RaporDosyasiYaniti(int Id, string Ad, bool Imzali, DateTime YuklenmeZamani);

public record RaporYaniti(
    int Id,
    RaporDurumu Durum,
    string? Aciklama,
    string? Onaylayan,
    DateTime? OnayZamani,
    DateOnly? OkulaTeslimTarihi,
    List<RaporDosyasiYaniti> Dosyalar)
{
    public static RaporYaniti Olustur(Rapor rapor)
    {
        return new RaporYaniti(
            rapor.Id,
            rapor.Durum,
            rapor.Aciklama,
            rapor.Onaylayan?.Eposta,
            rapor.OnayZamani,
            rapor.OkulaTeslimTarihi,
            rapor.Dosyalar
                .OrderByDescending(d => d.YuklenmeZamani)
                .Select(d => new RaporDosyasiYaniti(d.Id, d.Ad, d.Imzali, d.YuklenmeZamani))
                .ToList());
    }
}

public record StajyerYaniti(
    int Id,
    string BasvuruNo,
    string AdSoyad,
    string Universite,
    string Bolum,
    BasvuruDurumu Durum,
    DateOnly Baslangic,
    DateOnly Bitis,
    RaporDurumu? RaporDurumu)
{
    public static StajyerYaniti Olustur(Basvuru basvuru)
    {
        var profil = basvuru.Kullanici.Profil!;

        return new StajyerYaniti(
            basvuru.Id,
            basvuru.BasvuruNo,
            profil.AdSoyad,
            profil.Universite,
            profil.Bolum,
            basvuru.Durum,
            basvuru.KesinBaslangic!.Value,
            basvuru.KesinBitis!.Value,
            basvuru.Rapor?.Durum);
    }
}
