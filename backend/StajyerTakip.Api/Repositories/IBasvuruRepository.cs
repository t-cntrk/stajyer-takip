using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public interface IBasvuruRepository
{
    Task<Kullanici?> OgrenciBulAsync(int kullaniciId);

    Task<bool> AktifBasvuruVarMiAsync(int kullaniciId);

    Task<List<Basvuru>> OgrencininBasvurulariAsync(int kullaniciId);

    Task<Basvuru?> BulAsync(int id);

    Task<List<DurumNedeni>> NedenleriListeleAsync();

    Task<DurumNedeni?> NedenBulAsync(int id);

    void Ekle(Basvuru basvuru);

    Task KaydetAsync();
}
