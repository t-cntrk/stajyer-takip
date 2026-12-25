using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class KabulIstegi
{
    [Required(ErrorMessage = "Kesin başlangıç tarihi zorunludur.")]
    public DateOnly? KesinBaslangic { get; set; }

    [Required(ErrorMessage = "Kesin bitiş tarihi zorunludur.")]
    public DateOnly? KesinBitis { get; set; }

    [Required(ErrorMessage = "İş günü sayısı zorunludur.")]
    [Range(1, 260, ErrorMessage = "İş günü sayısı 1 ile 260 arasında olmalıdır.")]
    public int? KesinIsGunu { get; set; }

    [Required(ErrorMessage = "Eğitici personel seçin.")]
    public int? EgiticiId { get; set; }

    [StringLength(500, ErrorMessage = "Neden en fazla 500 karakter olabilir.")]
    public string? TarihSapmaNedeni { get; set; }
}
