using Microsoft.EntityFrameworkCore;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public const string AktifBasvuruIndeksi = "IX_Basvurular_AktifBasvuru";

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    public DbSet<KullaniciJetonu> KullaniciJetonlari => Set<KullaniciJetonu>();

    public DbSet<Basvuru> Basvurular => Set<Basvuru>();

    public DbSet<DurumNedeni> DurumNedenleri => Set<DurumNedeni>();

    public DbSet<BelgeTuru> BelgeTurleri => Set<BelgeTuru>();

    public DbSet<Belge> Belgeler => Set<Belge>();

    public DbSet<Rapor> Raporlar => Set<Rapor>();

    public DbSet<DenetimKaydi> DenetimKayitlari => Set<DenetimKaydi>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if (ChangeTracker.Entries<DenetimKaydi>().Any(k => k.State is EntityState.Modified or EntityState.Deleted))
        {
            throw new InvalidOperationException("Denetim kayıtları değiştirilemez.");
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kullanici>(kullanici =>
        {
            kullanici.Property(k => k.Eposta).HasMaxLength(254);
            kullanici.HasIndex(k => k.Eposta).IsUnique();

            kullanici.Property(k => k.Rol).HasConversion<string>().HasMaxLength(30);

            kullanici.Property(k => k.GuvenlikDamgasi).HasMaxLength(32);
        });

        modelBuilder.Entity<KullaniciJetonu>(jeton =>
        {
            jeton.Property(j => j.JetonKarmasi).HasMaxLength(64);
            jeton.HasIndex(j => j.JetonKarmasi).IsUnique();

            jeton.Property(j => j.KodKarmasi).HasMaxLength(64);

            jeton.Property(j => j.Tur).HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<OgrenciProfili>(profil =>
        {
            profil.ToTable("OgrenciProfilleri");
            profil.HasKey(p => p.KullaniciId);
            profil.HasOne<Kullanici>().WithOne(k => k.Profil).HasForeignKey<OgrenciProfili>(p => p.KullaniciId);

            profil.Property(p => p.AdSoyad).HasMaxLength(100);
            profil.Property(p => p.SifreliTcKimlikNo).HasMaxLength(100);
            profil.Property(p => p.Telefon).HasMaxLength(20);
            profil.Property(p => p.Adres).HasMaxLength(500);
            profil.Property(p => p.Universite).HasMaxLength(150);
            profil.Property(p => p.Fakulte).HasMaxLength(150);
            profil.Property(p => p.Bolum).HasMaxLength(150);
            profil.Property(p => p.OgrenciNo).HasMaxLength(30);
            profil.Property(p => p.GenelNotOrtalamasi).HasPrecision(3, 2);
        });

        modelBuilder.HasSequence<int>("BasvuruNoSirasi");

        modelBuilder.Entity<Basvuru>(basvuru =>
        {
            basvuru.Property(b => b.BasvuruNo)
                .HasMaxLength(20)
                .HasDefaultValueSql(
                    """'STJ-' || to_char(now(), 'YYYY') || '-' || lpad(nextval('"BasvuruNoSirasi"')::text, 5, '0')""");
            basvuru.HasIndex(b => b.BasvuruNo).IsUnique();

            basvuru.HasIndex(b => b.KullaniciId)
                .IsUnique()
                .HasFilter("""
                           "Durum" NOT IN ('Reddedildi', 'OgrenciVazgecti', 'Kapandi')
                           """)
                .HasDatabaseName(AktifBasvuruIndeksi);

            basvuru.Property(b => b.StajTuru).HasConversion<string>().HasMaxLength(20);
            basvuru.Property(b => b.Durum).HasConversion<string>().HasMaxLength(30);
            basvuru.Property(b => b.TercihEdilenBirim).HasMaxLength(150);
            basvuru.Property(b => b.OgrenciNotu).HasMaxLength(1000);
            basvuru.Property(b => b.KvkkMetinSurumu).HasMaxLength(20);
            basvuru.Property(b => b.TarihSapmaNedeni).HasMaxLength(500);

            basvuru.HasOne(b => b.Kullanici).WithMany().HasForeignKey(b => b.KullaniciId);
            basvuru.HasOne(b => b.Egitici).WithMany().HasForeignKey(b => b.EgiticiId).OnDelete(DeleteBehavior.NoAction);
            basvuru.HasOne(b => b.Sorumlu).WithMany().HasForeignKey(b => b.SorumluId).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<BasvuruDosyasi>(dosya =>
        {
            dosya.ToTable("BasvuruDosyalari");
            dosya.Property(d => d.Ad).HasMaxLength(200);
            dosya.Property(d => d.DepoAdi).HasMaxLength(32);
            dosya.Property(d => d.IcerikTuru).HasMaxLength(50);
        });

        modelBuilder.Entity<Mulakat>(mulakat =>
        {
            mulakat.ToTable("Mulakatlar");
            mulakat.Property(m => m.Yer).HasMaxLength(300);
        });

        modelBuilder.Entity<DurumGecmisi>(gecmis =>
        {
            gecmis.ToTable("DurumGecmisi");
            gecmis.Property(g => g.OncekiDurum).HasConversion<string>().HasMaxLength(30);
            gecmis.Property(g => g.YeniDurum).HasConversion<string>().HasMaxLength(30);
            gecmis.Property(g => g.Aciklama).HasMaxLength(1000);
            gecmis.HasOne(g => g.Yapan).WithMany().HasForeignKey(g => g.YapanId).OnDelete(DeleteBehavior.NoAction);
            gecmis.HasOne(g => g.Neden).WithMany().HasForeignKey(g => g.NedenId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BelgeTuru>(tur =>
        {
            tur.Property(t => t.Ad).HasMaxLength(150);
            tur.Property(t => t.Aciklama).HasMaxLength(500);
            tur.Property(t => t.Yon).HasConversion<string>().HasMaxLength(30);
            tur.Property(t => t.GecerliStajTuru).HasConversion<string>().HasMaxLength(20);
            tur.Property(t => t.KabulEdilenTurler).HasMaxLength(20);
            tur.HasData(
                new BelgeTuru
                {
                    Id = 1, Ad = "Staj sözleşmesi", Yon = BelgeYonu.FirmadanOgrenciye, Zorunlu = true,
                    KabulEdilenTurler = "pdf", SonTarihGunu = 7, Sablon = OrnekSablonlar.StajSozlesmesi
                },
                new BelgeTuru
                {
                    Id = 2, Ad = "Staj kabul formu", Yon = BelgeYonu.FirmadanOgrenciye, Zorunlu = true,
                    KabulEdilenTurler = "pdf", SonTarihGunu = 7, Sablon = OrnekSablonlar.StajKabulFormu
                },
                new BelgeTuru
                {
                    Id = 3, Ad = "Kimlik fotokopisi", Yon = BelgeYonu.OgrencidenFirmaya, Zorunlu = true,
                    SonTarihGunu = 7
                },
                new BelgeTuru
                {
                    Id = 4, Ad = "İkametgâh belgesi", Yon = BelgeYonu.OgrencidenFirmaya, Zorunlu = true,
                    SonTarihGunu = 7
                },
                new BelgeTuru
                {
                    Id = 5, Ad = "Sağlık raporu", Yon = BelgeYonu.OgrencidenFirmaya, Zorunlu = true,
                    SonTarihGunu = 7
                },
                new BelgeTuru
                {
                    Id = 6, Ad = "Zorunlu staj belgesi", Aciklama = "Okuldan alınan, stajın zorunlu olduğunu gösteren belge",
                    Yon = BelgeYonu.OgrencidenFirmaya, Zorunlu = true, GecerliStajTuru = StajTuru.Zorunlu,
                    SonTarihGunu = 7
                },
                new BelgeTuru
                {
                    Id = 7, Ad = "Devlet katkısı belgesi", Yon = BelgeYonu.FirmadanOgrenciye,
                    KabulEdilenTurler = "pdf", Sablon = OrnekSablonlar.DevletKatkisiBelgesi, DevletKatkisi = true
                });
        });

        modelBuilder.Entity<Belge>(belge =>
        {
            belge.Property(b => b.Durum).HasConversion<string>().HasMaxLength(20);
            belge.Property(b => b.Aciklama).HasMaxLength(500);
            belge.HasOne(b => b.BelgeTuru).WithMany().HasForeignKey(b => b.BelgeTuruId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BelgeSurumu>(surum =>
        {
            surum.ToTable("BelgeSurumleri");
            surum.Property(s => s.Ad).HasMaxLength(200);
            surum.Property(s => s.DepoAdi).HasMaxLength(32);
            surum.Property(s => s.IcerikTuru).HasMaxLength(50);
            surum.HasOne(s => s.Yukleyen).WithMany().HasForeignKey(s => s.YukleyenId).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Rapor>(rapor =>
        {
            rapor.Property(r => r.Durum).HasConversion<string>().HasMaxLength(30);
            rapor.Property(r => r.Aciklama).HasMaxLength(500);
            rapor.HasOne(r => r.Basvuru).WithOne(b => b.Rapor).HasForeignKey<Rapor>(r => r.BasvuruId);
            rapor.HasOne(r => r.Onaylayan).WithMany().HasForeignKey(r => r.OnaylayanId).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<RaporDosyasi>(dosya =>
        {
            dosya.ToTable("RaporDosyalari");
            dosya.Property(d => d.Ad).HasMaxLength(200);
            dosya.Property(d => d.DepoAdi).HasMaxLength(32);
            dosya.Property(d => d.IcerikTuru).HasMaxLength(50);
        });

        modelBuilder.Entity<DevletKatkisi>(katki =>
        {
            katki.ToTable("DevletKatkilari");
            katki.Property(k => k.TeslimEden).HasMaxLength(100);
        });

        modelBuilder.Entity<Odeme>(odeme =>
        {
            odeme.ToTable("Odemeler");
            odeme.Property(o => o.Donem).HasMaxLength(7);
            odeme.Property(o => o.Tutar).HasPrecision(12, 2);
            odeme.Property(o => o.DekontAdi).HasMaxLength(200);
            odeme.Property(o => o.DekontDepoAdi).HasMaxLength(32);
            odeme.Property(o => o.DekontIcerikTuru).HasMaxLength(50);
        });

        modelBuilder.Entity<DenetimKaydi>(kayit =>
        {
            kayit.Property(k => k.Islem).HasConversion<string>().HasMaxLength(30);
            kayit.Property(k => k.Nesne).HasMaxLength(300);
            kayit.Property(k => k.Ayrinti).HasMaxLength(1000);
            kayit.Property(k => k.YapanEposta).HasMaxLength(254);
        });

        modelBuilder.Entity<DurumNedeni>(neden =>
        {
            neden.Property(n => n.Durum).HasConversion<string>().HasMaxLength(30);
            neden.Property(n => n.Ad).HasMaxLength(100);
            neden.HasData(
                new DurumNedeni { Id = 1, Durum = BasvuruDurumu.Reddedildi, Ad = "Kontenjan dolu" },
                new DurumNedeni { Id = 2, Durum = BasvuruDurumu.Reddedildi, Ad = "Tarihler uygun değil" },
                new DurumNedeni { Id = 3, Durum = BasvuruDurumu.Reddedildi, Ad = "Bölüm uygun değil" },
                new DurumNedeni { Id = 4, Durum = BasvuruDurumu.Reddedildi, Ad = "Mülakat olumsuz" },
                new DurumNedeni { Id = 5, Durum = BasvuruDurumu.Reddedildi, Ad = "Diğer" },
                new DurumNedeni { Id = 6, Durum = BasvuruDurumu.OgrenciVazgecti, Ad = "Başka yerde staj buldu" },
                new DurumNedeni { Id = 7, Durum = BasvuruDurumu.OgrenciVazgecti, Ad = "Kişisel nedenler" },
                new DurumNedeni { Id = 8, Durum = BasvuruDurumu.OgrenciVazgecti, Ad = "Tarihler uymadı" },
                new DurumNedeni { Id = 9, Durum = BasvuruDurumu.OgrenciVazgecti, Ad = "Diğer" });
        });
    }
}
