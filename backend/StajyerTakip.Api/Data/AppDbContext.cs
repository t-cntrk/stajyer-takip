using Microsoft.EntityFrameworkCore;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kullanici>(kullanici =>
        {
            kullanici.Property(k => k.Eposta).HasMaxLength(254);
            kullanici.HasIndex(k => k.Eposta).IsUnique();

            kullanici.Property(k => k.Rol).HasConversion<string>().HasMaxLength(30);
        });
    }
}
