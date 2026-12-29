using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class OdemeIstegi
{
    [Required(ErrorMessage = "Dönem zorunludur.")]
    [RegularExpression(@"^20\d{2}-(0[1-9]|1[0-2])$", ErrorMessage = "Dönemi yıl ve ay olarak girin (örnek: 2026-12).")]
    public string Donem { get; set; } = "";

    [Required(ErrorMessage = "Tutar zorunludur.")]
    [Range(0.01, 9_999_999, ErrorMessage = "Tutar sıfırdan büyük olmalıdır.")]
    public decimal? Tutar { get; set; }

    [Required(ErrorMessage = "Ödeme tarihi zorunludur.")]
    public DateOnly? OdemeTarihi { get; set; }

    public IFormFile? Dekont { get; set; }
}
