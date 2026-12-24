using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class JetonIstegi
{
    [Required(ErrorMessage = "Bağlantı geçersiz.")]
    public string Jeton { get; set; } = "";
}
