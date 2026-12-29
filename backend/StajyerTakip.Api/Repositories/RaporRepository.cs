using Microsoft.EntityFrameworkCore;
using StajyerTakip.Api.Data;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public class RaporRepository(AppDbContext db) : IRaporRepository
{
    public Task<Rapor?> BulAsync(int id)
    {
        return db.Raporlar
            .Include(r => r.Dosyalar)
            .Include(r => r.Onaylayan)
            .Include(r => r.Basvuru)
            .ThenInclude(b => b.Kullanici)
            .ThenInclude(k => k.Profil)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public Task KaydetAsync()
    {
        return db.SaveChangesAsync();
    }
}
