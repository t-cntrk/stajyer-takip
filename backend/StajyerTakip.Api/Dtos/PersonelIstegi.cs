using System.ComponentModel.DataAnnotations;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public class PersonelIstegi
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(254, ErrorMessage = "E-posta en fazla 254 karakter olabilir.")]
    public string Eposta { get; set; } = "";

    public required Rol Rol { get; set; }
}
