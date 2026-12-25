using System.ComponentModel.DataAnnotations;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public class DurumIstegi
{
    public required BasvuruDurumu YeniDurum { get; set; }

    public int? NedenId { get; set; }

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Aciklama { get; set; }
}
