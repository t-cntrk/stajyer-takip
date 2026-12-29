namespace StajyerTakip.Api.Data;

public static class OrnekSablonlar
{
    public static readonly string StajSozlesmesi =
        """
        Başvuru no: {BasvuruNo}

        Bu sözleşme, {FirmaAdi} (Firma) ile {Universite}, {Fakulte}, {Bolum} bölümü {Sinif}. sınıf öğrencisi {AdSoyad} (Öğrenci) arasında yapılmıştır.

        Öğrencinin T.C. kimlik numarası: {TcKimlikNo}
        Öğrenci numarası: {OgrenciNo}

        1. Öğrenci, {StajTuru} stajını {BaslangicTarihi} ile {BitisTarihi} tarihleri arasında, {IsGunu} iş günü olarak yapacaktır.

        2. Öğrenci, staj süresince Firma'nın çalışma düzenine, iş sağlığı ve güvenliği kurallarına uyar.

        3. Öğrenci, staj sırasında öğrendiği Firma bilgilerini üçüncü kişilerle paylaşmaz.

        4. Firma, Öğrenci'ye staj konusuna uygun çalışma ortamı sağlar ve bir eğitici personel görevlendirir.

        Düzenlenme tarihi: {Tarih}
        """.ReplaceLineEndings("\n");

    public static readonly string StajKabulFormu =
        """
        Başvuru no: {BasvuruNo}

        {Universite} {Fakulte} {Bolum} bölümü öğrencisi {AdSoyad} (öğrenci no: {OgrenciNo}), {StajTuru} stajını yapmak üzere firmamıza kabul edilmiştir.

        Staj başlangıç tarihi: {BaslangicTarihi}
        Staj bitiş tarihi: {BitisTarihi}
        Staj süresi: {IsGunu} iş günü

        {FirmaAdi}

        Düzenlenme tarihi: {Tarih}
        """.ReplaceLineEndings("\n");

    public static readonly string DevletKatkisiBelgesi =
        """
        Başvuru no: {BasvuruNo}

        {Universite} {Fakulte} {Bolum} bölümü öğrencisi {AdSoyad} (T.C. kimlik no: {TcKimlikNo}, öğrenci no: {OgrenciNo}), firmamızda {StajTuru} staj yapmaktadır.

        Staj başlangıç tarihi: {BaslangicTarihi}
        Staj bitiş tarihi: {BitisTarihi}
        Staj süresi: {IsGunu} iş günü

        Bu belge, staj ücretine ilişkin devlet katkısı işlemlerinde kullanılmak üzere düzenlenmiştir.

        {FirmaAdi}

        Düzenlenme tarihi: {Tarih}
        """.ReplaceLineEndings("\n");
}
