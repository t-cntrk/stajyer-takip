using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class DurumServisi(IBasvuruRepository repository)
{
    public async Task DurumDegistirAsync(int basvuruId, DurumIstegi istek, int yapanId)
    {
        var basvuru = await repository.BulAsync(basvuruId)
            ?? throw new IsKuraliException("Başvuru bulunamadı.", StatusCodes.Status404NotFound);

        if (!DurumKurallari.GecilebilirMi(basvuru.Durum, istek.YeniDurum))
        {
            throw new IsKuraliException("Başvuru bu duruma geçirilemez.", StatusCodes.Status409Conflict);
        }

        if (istek.YeniDurum == BasvuruDurumu.KabulEdildi)
        {
            throw new IsKuraliException("Kabul için kesin staj tarihleri girilmelidir.");
        }

        var neden = await NedenBulAsync(istek);

        basvuru.Gecmis.Add(new DurumGecmisi
        {
            OncekiDurum = basvuru.Durum,
            YeniDurum = istek.YeniDurum,
            Neden = neden,
            Aciklama = string.IsNullOrWhiteSpace(istek.Aciklama) ? null : istek.Aciklama.Trim(),
            YapanId = yapanId
        });
        basvuru.Durum = istek.YeniDurum;

        await repository.KaydetAsync();
    }

    public async Task<List<DurumNedeniYaniti>> NedenleriListeleAsync()
    {
        var nedenler = await repository.NedenleriListeleAsync();

        return nedenler.Select(n => new DurumNedeniYaniti(n.Id, n.Durum, n.Ad)).ToList();
    }

    private async Task<DurumNedeni?> NedenBulAsync(DurumIstegi istek)
    {
        if (!DurumKurallari.NedenGerekliMi(istek.YeniDurum))
        {
            return null;
        }

        var neden = istek.NedenId is { } nedenId ? await repository.NedenBulAsync(nedenId) : null;

        if (neden is null || !neden.Aktif || neden.Durum != istek.YeniDurum)
        {
            throw new IsKuraliException("Listeden bir neden seçmelisiniz.");
        }

        return neden;
    }
}
