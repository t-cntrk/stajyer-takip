using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StajyerTakip.Api.Ayarlar;
using StajyerTakip.Api.Data;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;
using StajyerTakip.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var baglanti = builder.Configuration.GetConnectionString("Varsayilan")
    ?? throw new InvalidOperationException(
        "Veritabanı bağlantısı tanımlı değil. README'deki user-secrets adımını uygulayın.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(baglanti));

builder.Services.Configure<UygulamaAyarlari>(builder.Configuration.GetSection("Uygulama"));
builder.Services.Configure<EpostaAyarlari>(builder.Configuration.GetSection("Eposta"));

builder.Services.AddScoped<IKullaniciRepository, KullaniciRepository>();
builder.Services.AddScoped<IEpostaGonderici, SmtpEpostaGonderici>();
builder.Services.AddScoped<HesapServisi>();
builder.Services.AddSingleton<IPasswordHasher<Kullanici>, PasswordHasher<Kullanici>>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<HataYakalayici>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapControllers();

app.Run();
