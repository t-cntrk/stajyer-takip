using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class KayitIstegi
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(254, ErrorMessage = "E-posta en fazla 254 karakter olabilir.")]
    public string Eposta { get; set; } = "";

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre 8 ile 100 karakter arasında olmalıdır.")]
    public string Sifre { get; set; } = "";
}
