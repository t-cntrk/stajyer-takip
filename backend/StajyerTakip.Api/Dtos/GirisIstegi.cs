using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class GirisIstegi
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    public string Eposta { get; set; } = "";

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, ErrorMessage = "Şifre en fazla 100 karakter olabilir.")]
    public string Sifre { get; set; } = "";
}
