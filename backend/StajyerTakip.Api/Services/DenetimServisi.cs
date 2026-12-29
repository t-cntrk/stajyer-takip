using System.Security.Claims;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class DenetimServisi(IDenetimRepository repository, IHttpContextAccessor httpContextAccessor)
{
    private const int SayfaBoyutu = 50;

    public void Ekle(DenetimIslemi islem, string nesne, string? ayrinti = null)
    {
        var kullanici = httpContextAccessor.HttpContext?.User;

        repository.Ekle(new DenetimKaydi
        {
            Islem = islem,
            Nesne = nesne,
            Ayrinti = ayrinti,
            YapanId = kullanici?.KullaniciId() ?? 0,
            YapanEposta = kullanici is null ? "Sistem" : kullanici.FindFirstValue(ClaimTypes.Email) ?? ""
        });
    }

    public Task KaydetAsync()
    {
        return repository.KaydetAsync();
    }

    public async Task<SayfaYaniti<DenetimKaydi>> ListeleAsync(DenetimIslemi? islem, int sayfa)
    {
        sayfa = Math.Clamp(sayfa, 1, 100_000);

        var (kayitlar, toplam) = await repository.ListeleAsync(islem, sayfa, SayfaBoyutu);

        return new SayfaYaniti<DenetimKaydi>(toplam, sayfa, SayfaBoyutu, kayitlar);
    }
}
