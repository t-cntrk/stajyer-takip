using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public interface IDenetimRepository
{
    void Ekle(DenetimKaydi kayit);

    Task KaydetAsync();

    Task<(List<DenetimKaydi> Kayitlar, int Toplam)> ListeleAsync(DenetimIslemi? islem, int sayfa, int sayfaBoyutu);
}
