using Microsoft.AspNetCore.Authentication.Cookies;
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
builder.Services.AddScoped<JetonServisi>();
builder.Services.AddScoped<HesapServisi>();
builder.Services.AddScoped<GirisServisi>();
builder.Services.AddScoped<OturumOlaylari>();
builder.Services.AddSingleton<IPasswordHasher<Kullanici>, PasswordHasher<Kullanici>>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "StajyerTakip.Oturum";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.EventsType = typeof(OturumOlaylari);
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<HataYakalayici>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
