using System.ComponentModel.DataAnnotations;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public class BelgeTuruIstegi
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(150, ErrorMessage = "Ad en fazla 150 karakter olabilir.")]
    public string Ad { get; set; } = "";

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Aciklama { get; set; }

    public required BelgeYonu Yon { get; set; }

    public required bool Zorunlu { get; set; }

    public StajTuru? GecerliStajTuru { get; set; }

    [Required(ErrorMessage = "En az bir dosya türü seçin.")]
    [RegularExpression("^(pdf|jpg|png)(,(pdf|jpg|png))*$", ErrorMessage = "Dosya türleri pdf, jpg ve png olabilir.")]
    public string KabulEdilenTurler { get; set; } = "";

    [StringLength(10000, ErrorMessage = "Şablon en fazla 10000 karakter olabilir.")]
    public string? Sablon { get; set; }

    [Range(0, 365, ErrorMessage = "Son tarih kuralı 0 ile 365 gün arasında olmalıdır.")]
    public int? SonTarihGunu { get; set; }

    public required bool Aktif { get; set; }
}
