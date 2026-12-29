using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class HatirlatmaServisi(IBasvuruRepository repository, BildirimServisi bildirimServisi)
{
    public async Task GonderAsync()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Now);
        var basvurular = await repository.HatirlatmaAdaylariniListeleAsync(
            bugun.AddDays(HatirlatmaKurallari.BelgeIcinKalanGun),
            bugun.AddDays(-HatirlatmaKurallari.RaporIcinGecenGun));

        foreach (var basvuru in basvurular)
        {
            var belgeler = HatirlatmaKurallari.HatirlatilacakBelgeler(basvuru, bugun);

            if (belgeler.Count > 0 && await bildirimServisi.BelgeHatirlatmasiAsync(basvuru, belgeler))
            {
                belgeler.ForEach(belge => belge.HatirlatmaZamani = DateTime.UtcNow);
            }

            if (HatirlatmaKurallari.RaporHatirlatilsinMi(basvuru, bugun)
                && await bildirimServisi.RaporHatirlatmasiAsync(basvuru))
            {
                basvuru.Rapor!.HatirlatmaZamani = DateTime.UtcNow;
            }

            await repository.KaydetAsync();
        }
    }
}
