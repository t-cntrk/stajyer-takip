using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public interface IRaporRepository
{
    Task<Rapor?> BulAsync(int id);

    Task KaydetAsync();
}
