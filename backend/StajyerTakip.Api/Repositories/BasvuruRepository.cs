using Microsoft.EntityFrameworkCore;
using Npgsql;
using StajyerTakip.Api.Data;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;

namespace StajyerTakip.Api.Repositories;

public class BasvuruRepository(AppDbContext db) : IBasvuruRepository
{
    public Task<Kullanici?> OgrenciBulAsync(int kullaniciId)
    {
        return db.Kullanicilar
            .Include(k => k.Profil)
            .FirstOrDefaultAsync(k => k.Id == kullaniciId);
    }

    public Task<bool> AktifBasvuruVarMiAsync(int kullaniciId)
    {
        return db.Basvurular.AnyAsync(b =>
            b.KullaniciId == kullaniciId
            && b.Durum != BasvuruDurumu.Reddedildi
            && b.Durum != BasvuruDurumu.OgrenciVazgecti
            && b.Durum != BasvuruDurumu.Kapandi);
    }

    public Task<List<Basvuru>> OgrencininBasvurulariAsync(int kullaniciId)
    {
        return db.Basvurular
            .AsNoTracking()
            .Where(b => b.KullaniciId == kullaniciId)
            .OrderByDescending(b => b.Id)
            .ToListAsync();
    }

    public async Task<(List<Basvuru> Kayitlar, int Toplam)> ListeleAsync(BasvuruFiltresi filtre)
    {
        var sorgu = db.Basvurular
            .AsNoTracking()
            .Include(b => b.Kullanici)
            .ThenInclude(k => k.Profil)
            .Include(b => b.Sorumlu)
            .Include(b => b.Belgeler)
            .AsQueryable();

        if (filtre.Durum is { } durum)
        {
            sorgu = sorgu.Where(b => b.Durum == durum);
        }

        if (filtre.StajTuru is { } stajTuru)
        {
            sorgu = sorgu.Where(b => b.StajTuru == stajTuru);
        }

        if (filtre.EksikBelge)
        {
            sorgu = sorgu.Where(b => b.Belgeler.Any(belge =>
                belge.BelgeTuru.Zorunlu
                && belge.Durum != BelgeDurumu.Onaylandi
                && belge.Durum != BelgeDurumu.Muaf));
        }

        if (filtre.SorumluId is { } sorumluId)
        {
            sorgu = sorgu.Where(b => b.SorumluId == sorumluId);
        }

        if (filtre.Baslangic is { } baslangic)
        {
            sorgu = sorgu.Where(b => (b.KesinBitis ?? b.EnGecBitis) >= baslangic);
        }

        if (filtre.Bitis is { } bitis)
        {
            sorgu = sorgu.Where(b => (b.KesinBaslangic ?? b.EnErkenBaslangic) <= bitis);
        }

        if (!string.IsNullOrWhiteSpace(filtre.Bolum))
        {
            var bolum = $"%{filtre.Bolum.Trim()}%";
            sorgu = sorgu.Where(b => EF.Functions.ILike(b.Kullanici.Profil!.Bolum, bolum));
        }

        if (!string.IsNullOrWhiteSpace(filtre.Arama))
        {
            var arama = $"%{filtre.Arama.Trim()}%";
            sorgu = sorgu.Where(b =>
                EF.Functions.ILike(b.BasvuruNo, arama)
                || EF.Functions.ILike(b.Kullanici.Eposta, arama)
                || EF.Functions.ILike(b.Kullanici.Profil!.AdSoyad, arama)
                || EF.Functions.ILike(b.Kullanici.Profil!.Universite, arama));
        }

        var toplam = await sorgu.CountAsync();
        var kayitlar = await sorgu
            .OrderByDescending(b => b.Id)
            .Skip((filtre.Sayfa - 1) * filtre.SayfaBoyutu)
            .Take(filtre.SayfaBoyutu)
            .ToListAsync();

        return (kayitlar, toplam);
    }

    public Task<List<Basvuru>> StajyerleriListeleAsync(int egiticiId)
    {
        return db.Basvurular
            .AsNoTracking()
            .Include(b => b.Kullanici)
            .ThenInclude(k => k.Profil)
            .Include(b => b.Rapor)
            .Where(b => b.EgiticiId == egiticiId)
            .OrderByDescending(b => b.Id)
            .ToListAsync();
    }

    public Task<List<Kullanici>> PersonelListeleAsync()
    {
        return db.Kullanicilar
            .AsNoTracking()
            .Where(k => k.Rol == Rol.IkYetkilisi || k.Rol == Rol.EgiticiPersonel)
            .OrderBy(k => k.Eposta)
            .ToListAsync();
    }

    public Task<bool> PersonelVarMiAsync(int kullaniciId, Rol rol)
    {
        return db.Kullanicilar.AnyAsync(k => k.Id == kullaniciId && k.Rol == rol);
    }

    public Task<Basvuru?> BulAsync(int id)
    {
        return db.Basvurular
            .Include(b => b.Dosyalar)
            .Include(b => b.Mulakatlar)
            .Include(b => b.Belgeler)
            .ThenInclude(b => b.BelgeTuru)
            .Include(b => b.Belgeler)
            .ThenInclude(b => b.Surumler)
            .ThenInclude(s => s.Yukleyen)
            .Include(b => b.Rapor!)
            .ThenInclude(r => r.Dosyalar)
            .Include(b => b.Rapor!)
            .ThenInclude(r => r.Onaylayan)
            .Include(b => b.DevletKatkisi)
            .Include(b => b.Odemeler)
            .Include(b => b.Egitici)
            .Include(b => b.Sorumlu)
            .Include(b => b.Kullanici)
            .ThenInclude(k => k.Profil)
            .Include(b => b.Gecmis)
            .ThenInclude(g => g.Neden)
            .Include(b => b.Gecmis)
            .ThenInclude(g => g.Yapan)
            .AsSplitQuery()
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public Task<List<Basvuru>> HatirlatmaAdaylariniListeleAsync(DateOnly belgeSiniri, DateOnly raporSiniri)
    {
        return db.Basvurular
            .Include(b => b.Belgeler)
            .ThenInclude(b => b.BelgeTuru)
            .Include(b => b.Rapor)
            .Include(b => b.Kullanici)
            .ThenInclude(k => k.Profil)
            .Where(b =>
                ((b.Durum == BasvuruDurumu.KabulEdildi || b.Durum == BasvuruDurumu.StajDevamEdiyor)
                    && b.Belgeler.Any(belge =>
                        belge.HatirlatmaZamani == null
                        && belge.SonTarih <= belgeSiniri
                        && (belge.Durum == BelgeDurumu.Bekleniyor || belge.Durum == BelgeDurumu.DuzeltmeIstendi)))
                || (b.Durum == BasvuruDurumu.StajTamamlandi
                    && b.KesinBitis <= raporSiniri
                    && b.Rapor!.HatirlatmaZamani == null
                    && b.Rapor.Durum == RaporDurumu.Bekleniyor))
            .ToListAsync();
    }

    public Task<List<int>> SuresiDolanOgrencileriBulAsync(DateTime sinir)
    {
        return db.Kullanicilar
            .Where(k => k.Rol == Rol.Ogrenci && k.SilinmeZamani == null && k.OlusturulmaZamani < sinir)
            .Where(k => !db.Basvurular.Any(b =>
                b.KullaniciId == k.Id
                && (b.Gecmis.Any(g => g.Zaman >= sinir)
                    || (b.Durum != BasvuruDurumu.Reddedildi
                        && b.Durum != BasvuruDurumu.OgrenciVazgecti
                        && b.Durum != BasvuruDurumu.Kapandi))))
            .Select(k => k.Id)
            .ToListAsync();
    }

    public Task<List<DurumNedeni>> NedenleriListeleAsync()
    {
        return db.DurumNedenleri
            .AsNoTracking()
            .Where(n => n.Aktif)
            .OrderBy(n => n.Id)
            .ToListAsync();
    }

    public Task<DurumNedeni?> NedenBulAsync(int id)
    {
        return db.DurumNedenleri.FirstOrDefaultAsync(n => n.Id == id);
    }

    public void Ekle(Basvuru basvuru)
    {
        db.Basvurular.Add(basvuru);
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
            ConstraintName: AppDbContext.AktifBasvuruIndeksi
        })
        {
            throw new IsKuraliException("Devam eden bir başvurunuz var.", StatusCodes.Status409Conflict);
        }
    }
}
