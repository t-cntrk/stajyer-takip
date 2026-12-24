using System.Security.Claims;

namespace StajyerTakip.Api.Services;

public static class KimlikUzantilari
{
    public static int KullaniciId(this ClaimsPrincipal kullanici)
    {
        return int.Parse(kullanici.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
