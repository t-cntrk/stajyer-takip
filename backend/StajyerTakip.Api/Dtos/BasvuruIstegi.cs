using System.ComponentModel.DataAnnotations;
using StajyerTakip.Api.Dogrulama;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public class BasvuruIstegi
{
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "T.C. kimlik no zorunludur.")]
    [TcKimlikNo(ErrorMessage = "T.C. kimlik no geçerli değil.")]
    public string TcKimlikNo { get; set; } = "";

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    public DateOnly? DogumTarihi { get; set; }

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [RegularExpression(@"^\+?[0-9 ]{10,16}$", ErrorMessage = "Geçerli bir telefon numarası girin.")]
    public string Telefon { get; set; } = "";

    [Required(ErrorMessage = "Adres zorunludur.")]
    [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir.")]
    public string Adres { get; set; } = "";

    [Required(ErrorMessage = "Üniversite zorunludur.")]
    [StringLength(150, ErrorMessage = "Üniversite en fazla 150 karakter olabilir.")]
    public string Universite { get; set; } = "";

    [Required(ErrorMessage = "Fakülte zorunludur.")]
    [StringLength(150, ErrorMessage = "Fakülte en fazla 150 karakter olabilir.")]
    public string Fakulte { get; set; } = "";

    [Required(ErrorMessage = "Bölüm zorunludur.")]
    [StringLength(150, ErrorMessage = "Bölüm en fazla 150 karakter olabilir.")]
    public string Bolum { get; set; } = "";

    [Required(ErrorMessage = "Sınıf zorunludur.")]
    [Range(1, 6, ErrorMessage = "Sınıf 1 ile 6 arasında olmalıdır.")]
    public int? Sinif { get; set; }

    [Required(ErrorMessage = "Öğrenci numarası zorunludur.")]
    [StringLength(30, ErrorMessage = "Öğrenci numarası en fazla 30 karakter olabilir.")]
    public string OgrenciNo { get; set; } = "";

    [Required(ErrorMessage = "Genel not ortalaması zorunludur.")]
    [Range(0.0, 4.0, ErrorMessage = "Genel not ortalaması 0 ile 4 arasında olmalıdır.")]
    public decimal? GenelNotOrtalamasi { get; set; }

    [Required(ErrorMessage = "Staj türü zorunludur.")]
    [EnumDataType(typeof(StajTuru), ErrorMessage = "Staj türü geçerli değil.")]
    public StajTuru? StajTuru { get; set; }

    [Required(ErrorMessage = "Staj süresi zorunludur.")]
    [Range(1, 260, ErrorMessage = "Staj süresi 1 ile 260 iş günü arasında olmalıdır.")]
    public int? IstenenIsGunu { get; set; }

    [Required(ErrorMessage = "En erken başlangıç tarihi zorunludur.")]
    public DateOnly? EnErkenBaslangic { get; set; }

    [Required(ErrorMessage = "En geç bitiş tarihi zorunludur.")]
    public DateOnly? EnGecBitis { get; set; }

    [Required(ErrorMessage = "Tercih edilen birim zorunludur.")]
    [StringLength(150, ErrorMessage = "Tercih edilen birim en fazla 150 karakter olabilir.")]
    public string TercihEdilenBirim { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Not en fazla 1000 karakter olabilir.")]
    public string? OgrenciNotu { get; set; }

    [AllowedValues(true, ErrorMessage = "KVKK aydınlatma metnini onaylamanız gerekir.")]
    public bool KvkkOnay { get; set; }

    [Required(ErrorMessage = "KVKK metin sürümü zorunludur.")]
    public string KvkkMetinSurumu { get; set; } = "";

    [MaxLength(3, ErrorMessage = "En fazla 3 dosya yükleyebilirsiniz.")]
    public List<IFormFile> Dosyalar { get; set; } = [];
}
