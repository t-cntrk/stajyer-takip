using System.ComponentModel.DataAnnotations;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public class DevletKatkisiIsareti
{
    public required bool Isaretli { get; set; }
}

public class DevletKatkisiAdimIstegi
{
    [Required(ErrorMessage = "Adım zorunludur.")]
    public DevletKatkisiAdimi? Adim { get; set; }

    [Required(ErrorMessage = "Tarih zorunludur.")]
    public DateOnly? Tarih { get; set; }

    [StringLength(100, ErrorMessage = "Teslim eden en fazla 100 karakter olabilir.")]
    public string? TeslimEden { get; set; }

    public IFormFile? AlindiBelgesi { get; set; }
}
