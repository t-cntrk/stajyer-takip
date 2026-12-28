using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class BelgeTuruServisi(IBelgeRepository repository)
{
    public Task<List<BelgeTuru>> ListeleAsync()
    {
        return repository.TurleriListeleAsync();
    }

    public async Task<BelgeTuru> EkleAsync(BelgeTuruIstegi istek)
    {
        var tur = new BelgeTuru();
        Doldur(tur, istek);

        repository.TurEkle(tur);
        await repository.KaydetAsync();

        return tur;
    }

    public async Task<BelgeTuru> GuncelleAsync(int id, BelgeTuruIstegi istek)
    {
        var tur = await repository.TurBulAsync(id)
            ?? throw new IsKuraliException("Belge türü bulunamadı.", StatusCodes.Status404NotFound);

        Doldur(tur, istek);
        await repository.KaydetAsync();

        return tur;
    }

    private static void Doldur(BelgeTuru tur, BelgeTuruIstegi istek)
    {
        tur.Ad = istek.Ad.Trim();
        tur.Aciklama = istek.Aciklama?.Trim();
        tur.Yon = istek.Yon;
        tur.Zorunlu = istek.Zorunlu;
        tur.GecerliStajTuru = istek.GecerliStajTuru;
        tur.KabulEdilenTurler = istek.KabulEdilenTurler;
        tur.Sablon = string.IsNullOrWhiteSpace(istek.Sablon) ? null : istek.Sablon.Trim();
        tur.SonTarihGunu = istek.SonTarihGunu;
        tur.Aktif = istek.Aktif;
    }
}
