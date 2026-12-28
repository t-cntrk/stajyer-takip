using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class OturumOlaylari(IKullaniciRepository repository) : CookieAuthenticationEvents
{
    private const string DamgaBilgisi = "guvenlik_damgasi";

    public static ClaimsPrincipal KimlikOlustur(Kullanici kullanici)
    {
        var bilgiler = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new Claim(ClaimTypes.Email, kullanici.Eposta),
            new Claim(ClaimTypes.Role, kullanici.Rol.ToString()),
            new Claim(DamgaBilgisi, kullanici.GuvenlikDamgasi)
        };

        return new ClaimsPrincipal(new ClaimsIdentity(bilgiler, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        var damga = context.Principal?.FindFirstValue(DamgaBilgisi);

        var kullanici = int.TryParse(id, out var kullaniciId)
            ? await repository.IdIleBulAsync(kullaniciId)
            : null;

        if (kullanici is null || kullanici.GuvenlikDamgasi != damga)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }

    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }
}
