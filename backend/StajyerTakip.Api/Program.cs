using Microsoft.EntityFrameworkCore;
using StajyerTakip.Api.Data;

var builder = WebApplication.CreateBuilder(args);

var baglanti = builder.Configuration.GetConnectionString("Varsayilan")
    ?? throw new InvalidOperationException(
        "Veritabanı bağlantısı tanımlı değil. README'deki user-secrets adımını uygulayın.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(baglanti));

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
