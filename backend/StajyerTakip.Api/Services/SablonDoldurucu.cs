using System.Globalization;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Services;

public static class SablonDoldurucu
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public static string Doldur(string sablon, Basvuru basvuru, string tcKimlikNo, string firmaAdi, DateOnly bugun)
    {
        var profil = basvuru.Kullanici.Profil!;

        var alanlar = new Dictionary<string, string>
        {
            ["{FirmaAdi}"] = firmaAdi,
            ["{BasvuruNo}"] = basvuru.BasvuruNo,
            ["{AdSoyad}"] = profil.AdSoyad,
            ["{TcKimlikNo}"] = tcKimlikNo,
            ["{DogumTarihi}"] = TarihYaz(profil.DogumTarihi),
            ["{Universite}"] = profil.Universite,
            ["{Fakulte}"] = profil.Fakulte,
            ["{Bolum}"] = profil.Bolum,
            ["{Sinif}"] = profil.Sinif.ToString(),
            ["{OgrenciNo}"] = profil.OgrenciNo,
            ["{StajTuru}"] = basvuru.StajTuru == StajTuru.Zorunlu ? "zorunlu" : "gönüllü",
            ["{BaslangicTarihi}"] = TarihYaz(basvuru.KesinBaslangic!.Value),
            ["{BitisTarihi}"] = TarihYaz(basvuru.KesinBitis!.Value),
            ["{IsGunu}"] = basvuru.KesinIsGunu!.Value.ToString(),
            ["{Tarih}"] = TarihYaz(bugun)
        };

        return alanlar.Aggregate(sablon, (metin, alan) => metin.Replace(alan.Key, alan.Value));
    }

    private static string TarihYaz(DateOnly tarih)
    {
        return tarih.ToString("d MMMM yyyy", Turkce);
    }
}
