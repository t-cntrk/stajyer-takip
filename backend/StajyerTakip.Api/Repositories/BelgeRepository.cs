using Microsoft.EntityFrameworkCore;
using StajyerTakip.Api.Data;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public class BelgeRepository(AppDbContext db) : IBelgeRepository
{
    public Task<List<BelgeTuru>> TurleriListeleAsync()
    {
        return db.BelgeTurleri.OrderBy(t => t.Id).ToListAsync();
    }

    public Task<BelgeTuru?> TurBulAsync(int id)
    {
        return db.BelgeTurleri.FirstOrDefaultAsync(t => t.Id == id);
    }

    public void TurEkle(BelgeTuru tur)
    {
        db.BelgeTurleri.Add(tur);
    }

    public Task<Belge?> BulAsync(int id)
    {
        return db.Belgeler
            .Include(b => b.BelgeTuru)
            .Include(b => b.Surumler)
            .ThenInclude(s => s.Yukleyen)
            .Include(b => b.Basvuru)
            .ThenInclude(b => b.Kullanici)
            .ThenInclude(k => k.Profil)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public Task KaydetAsync()
    {
        return db.SaveChangesAsync();
    }
}
