using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public record BelgeSurumuYaniti(int Id, string Ad, long Boyut, bool FirmaYukledi, bool TeslimAlindi, DateTime YuklenmeZamani);

public record BelgeYaniti(
    int Id,
    string Ad,
    string? TurAciklamasi,
    BelgeYonu Yon,
    bool Zorunlu,
    string KabulEdilenTurler,
    bool SablonVar,
    bool DevletKatkisi,
    BelgeDurumu Durum,
    DateOnly? SonTarih,
    string? Aciklama,
    DateTime? GonderimZamani,
    List<BelgeSurumuYaniti> Surumler)
{
    public static BelgeYaniti Olustur(Belge belge, bool firmaMi)
    {
        var dosyalarGorunur = firmaMi || belge.BelgeTuru.Yon == BelgeYonu.OgrencidenFirmaya || belge.GonderimZamani is not null;

        return new BelgeYaniti(
            belge.Id,
            belge.BelgeTuru.Ad,
            belge.BelgeTuru.Aciklama,
            belge.BelgeTuru.Yon,
            belge.BelgeTuru.Zorunlu,
            belge.BelgeTuru.KabulEdilenTurler,
            belge.BelgeTuru.Sablon is not null,
            belge.BelgeTuru.DevletKatkisi,
            belge.Durum,
            belge.SonTarih,
            belge.Aciklama,
            belge.GonderimZamani,
            !dosyalarGorunur ? [] : belge.Surumler
                .OrderByDescending(s => s.YuklenmeZamani)
                .Select(s => new BelgeSurumuYaniti(
                    s.Id, s.Ad, s.Boyut, s.Yukleyen.Rol != Rol.Ogrenci, s.TeslimAlindi, s.YuklenmeZamani))
                .ToList());
    }
}
