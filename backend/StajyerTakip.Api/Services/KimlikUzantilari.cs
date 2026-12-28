using System.Security.Claims;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Services;

public static class KimlikUzantilari
{
    public static int KullaniciId(this ClaimsPrincipal kullanici)
    {
        return int.Parse(kullanici.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public static Rol KullaniciRolu(this ClaimsPrincipal kullanici)
    {
        return Enum.Parse<Rol>(kullanici.FindFirstValue(ClaimTypes.Role)!);
    }
}
