using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class EpostaIstegi
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    public string Eposta { get; set; } = "";
}
