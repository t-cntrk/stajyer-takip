using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Services;

public static class DurumAdlari
{
    public static string Ad(this BasvuruDurumu durum)
    {
        return durum switch
        {
            BasvuruDurumu.BasvuruAlindi => "Başvuru Alındı",
            BasvuruDurumu.IncelemeyeAlindi => "İncelemeye Alındı",
            BasvuruDurumu.MulakatYapildi => "Mülakat Yapıldı",
            BasvuruDurumu.KabulEdildi => "Kabul Edildi",
            BasvuruDurumu.StajDevamEdiyor => "Staj Devam Ediyor",
            BasvuruDurumu.StajTamamlandi => "Staj Tamamlandı",
            BasvuruDurumu.Kapandi => "Kapandı",
            BasvuruDurumu.Reddedildi => "Reddedildi",
            BasvuruDurumu.OgrenciVazgecti => "Öğrenci Vazgeçti",
            _ => durum.ToString()
        };
    }
}
