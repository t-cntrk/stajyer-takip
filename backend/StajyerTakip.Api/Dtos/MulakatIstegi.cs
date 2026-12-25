using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class MulakatIstegi
{
    [Required(ErrorMessage = "Mülakat zamanı zorunludur.")]
    public DateTimeOffset? Zaman { get; set; }

    [Required(ErrorMessage = "Yer veya bağlantı zorunludur.")]
    [StringLength(300, ErrorMessage = "Yer veya bağlantı en fazla 300 karakter olabilir.")]
    public string Yer { get; set; } = "";
}
