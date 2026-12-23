using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class SifreSifirlamaIstegi
{
    [Required(ErrorMessage = "Jeton zorunludur.")]
    public string Jeton { get; set; } = "";

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre 8 ile 100 karakter arasında olmalıdır.")]
    public string YeniSifre { get; set; } = "";
}
