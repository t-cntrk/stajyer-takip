using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dtos;

public class RaporDegerlendirmeIstegi
{
    [Required(ErrorMessage = "Karar zorunludur.")]
    public bool? Onaylandi { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Aciklama { get; set; }
}

public class OkulaTeslimIstegi
{
    [Required(ErrorMessage = "Teslim tarihi zorunludur.")]
    public DateOnly? Tarih { get; set; }
}
