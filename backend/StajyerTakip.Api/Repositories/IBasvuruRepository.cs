using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public interface IBasvuruRepository
{
    Task<Kullanici?> OgrenciBulAsync(int kullaniciId);

    Task<bool> AktifBasvuruVarMiAsync(int kullaniciId);

    Task<List<Basvuru>> OgrencininBasvurulariAsync(int kullaniciId);

    Task<(List<Basvuru> Kayitlar, int Toplam)> ListeleAsync(BasvuruFiltresi filtre);

    Task<List<Basvuru>> StajyerleriListeleAsync(int egiticiId);

    Task<List<Kullanici>> PersonelListeleAsync();

    Task<bool> PersonelVarMiAsync(int kullaniciId, Rol rol);

    Task<Basvuru?> BulAsync(int id);

    Task<List<Basvuru>> HatirlatmaAdaylariniListeleAsync(DateOnly belgeSiniri, DateOnly raporSiniri);

    Task<List<int>> SuresiDolanOgrencileriBulAsync(DateTime sinir);

    Task<List<DurumNedeni>> NedenleriListeleAsync();

    Task<DurumNedeni?> NedenBulAsync(int id);

    void Ekle(Basvuru basvuru);

    Task KaydetAsync();
}
