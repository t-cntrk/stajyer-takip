using System.ComponentModel.DataAnnotations;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public class BelgeDegerlendirmeIstegi
{
    public required BelgeDurumu Durum { get; set; }

    [StringLength(500, ErrorMessage = "Neden en fazla 500 karakter olabilir.")]
    public string? Aciklama { get; set; }
}
