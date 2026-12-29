using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using StajyerTakip.Api.Ayarlar;
using StajyerTakip.Api.Data;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;
using StajyerTakip.Api.Services;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

var baglanti = builder.Configuration.GetConnectionString("Varsayilan")
    ?? throw new InvalidOperationException(
        "Veritabanı bağlantısı tanımlı değil. README'deki user-secrets adımını uygulayın.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(baglanti));

builder.Services.Configure<UygulamaAyarlari>(builder.Configuration.GetSection("Uygulama"));
builder.Services.Configure<EpostaAyarlari>(builder.Configuration.GetSection("Eposta"));
builder.Services.Configure<IlkYoneticiAyarlari>(builder.Configuration.GetSection("IlkYonetici"));
builder.Services.Configure<SifrelemeAyarlari>(builder.Configuration.GetSection("Sifreleme"));
builder.Services.Configure<DepolamaAyarlari>(builder.Configuration.GetSection("Depolama"));

builder.Services.AddScoped<IKullaniciRepository, KullaniciRepository>();
builder.Services.AddScoped<IBasvuruRepository, BasvuruRepository>();
builder.Services.AddScoped<IBelgeRepository, BelgeRepository>();
builder.Services.AddScoped<IRaporRepository, RaporRepository>();
builder.Services.AddScoped<IDenetimRepository, DenetimRepository>();
builder.Services.AddScoped<IEpostaGonderici, SmtpEpostaGonderici>();
builder.Services.AddScoped<JetonServisi>();
builder.Services.AddScoped<HesapServisi>();
builder.Services.AddScoped<GirisServisi>();
builder.Services.AddScoped<KullaniciServisi>();
builder.Services.AddScoped<BasvuruServisi>();
builder.Services.AddScoped<DurumServisi>();
builder.Services.AddScoped<BildirimServisi>();
builder.Services.AddScoped<BelgeTuruServisi>();
builder.Services.AddScoped<BelgeServisi>();
builder.Services.AddScoped<RaporServisi>();
builder.Services.AddScoped<DevletKatkisiServisi>();
builder.Services.AddScoped<OdemeServisi>();
builder.Services.AddScoped<HatirlatmaServisi>();
builder.Services.AddScoped<VeriSilmeServisi>();
builder.Services.AddHostedService<GunlukIsler>();
builder.Services.AddScoped<DenetimServisi>();
builder.Services.AddSingleton<IPdfUretici, PdfUretici>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<SifrelemeServisi>();
builder.Services.AddSingleton<DosyaDeposu>();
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
builder.Services
    .AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false)));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<HataYakalayici>();

var app = builder.Build();

app.Services.GetRequiredService<SifrelemeServisi>();

using (var kapsam = app.Services.CreateScope())
{
    if (app.Configuration.GetValue<bool>("Veritabani:OtomatikGuncelle"))
    {
        await kapsam.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    await kapsam.ServiceProvider.GetRequiredService<KullaniciServisi>().IlkYoneticiyiOlusturAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
