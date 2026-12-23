using Microsoft.EntityFrameworkCore;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    public DbSet<KullaniciJetonu> KullaniciJetonlari => Set<KullaniciJetonu>();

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
    }
}
