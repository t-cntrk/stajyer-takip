using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public interface IBelgeRepository
{
    Task<List<BelgeTuru>> TurleriListeleAsync();

    Task<BelgeTuru?> TurBulAsync(int id);

    void TurEkle(BelgeTuru tur);

    Task<Belge?> BulAsync(int id);

    Task KaydetAsync();
}
