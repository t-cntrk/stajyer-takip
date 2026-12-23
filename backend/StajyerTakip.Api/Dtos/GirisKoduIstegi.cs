using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class GirisKoduIstegi
{
    [Required(ErrorMessage = "Jeton zorunludur.")]
    public string Jeton { get; set; } = "";

    [Required(ErrorMessage = "Kod zorunludur.")]
    [RegularExpression("^[0-9]{6}$", ErrorMessage = "Kod 6 haneli olmalıdır.")]
    public string Kod { get; set; } = "";
}
