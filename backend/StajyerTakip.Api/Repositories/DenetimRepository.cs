using Microsoft.EntityFrameworkCore;
using StajyerTakip.Api.Data;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public class DenetimRepository(AppDbContext db) : IDenetimRepository
{
    public void Ekle(DenetimKaydi kayit)
    {
        db.DenetimKayitlari.Add(kayit);
    }

    public Task KaydetAsync()
    {
        return db.SaveChangesAsync();
    }

    public async Task<(List<DenetimKaydi> Kayitlar, int Toplam)> ListeleAsync(
        DenetimIslemi? islem, int sayfa, int sayfaBoyutu)
    {
        var sorgu = db.DenetimKayitlari.AsNoTracking();

        if (islem is not null)
        {
            sorgu = sorgu.Where(k => k.Islem == islem);
        }

        var toplam = await sorgu.CountAsync();
        var kayitlar = await sorgu
            .OrderByDescending(k => k.Id)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .ToListAsync();

        return (kayitlar, toplam);
    }
}
