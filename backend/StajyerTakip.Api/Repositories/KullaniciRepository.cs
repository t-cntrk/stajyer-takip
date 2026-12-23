using Microsoft.EntityFrameworkCore;
using Npgsql;
using StajyerTakip.Api.Data;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;

namespace StajyerTakip.Api.Repositories;

public class KullaniciRepository(AppDbContext db) : IKullaniciRepository
{
    public Task<Kullanici?> EpostaIleBulAsync(string eposta)
    {
        return db.Kullanicilar.FirstOrDefaultAsync(k => k.Eposta == eposta);
    }

    public Task<Kullanici?> IdIleBulAsync(int id)
    {
        return db.Kullanicilar.FirstOrDefaultAsync(k => k.Id == id);
    }

    public Task<KullaniciJetonu?> JetonBulAsync(string jetonKarmasi, JetonTuru tur)
    {
        return db.KullaniciJetonlari
            .Include(j => j.Kullanici)
            .FirstOrDefaultAsync(j => j.JetonKarmasi == jetonKarmasi && j.Tur == tur);
    }

    public Task KullanilmamisJetonlariSilAsync(int kullaniciId, JetonTuru tur)
    {
        return db.KullaniciJetonlari
            .Where(j => j.KullaniciId == kullaniciId && j.Tur == tur && j.KullanilmaZamani == null)
            .ExecuteDeleteAsync();
    }

    public void Ekle(Kullanici kullanici)
    {
        db.Kullanicilar.Add(kullanici);
    }

    public void JetonEkle(KullaniciJetonu jeton)
    {
        db.KullaniciJetonlari.Add(jeton);
    }

    public async Task KaydetAsync()
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException hata) when (hata.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_Kullanicilar_Eposta"
        })
        {
            throw new IsKuraliException("Bu e-posta adresiyle kayıtlı bir hesap var.", StatusCodes.Status409Conflict);
        }
    }
}
