using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/hesap")]
public class HesapController(HesapServisi hesapServisi, GirisServisi girisServisi) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("kayit")]
    public async Task<IActionResult> KayitOl(KayitIstegi istek)
    {
        await hesapServisi.KayitOlAsync(istek);

        return StatusCode(
            StatusCodes.Status201Created,
            new MesajYaniti("Hesabınız oluşturuldu. E-postanıza gelen bağlantıyla adresinizi doğrulayın."));
    }

    [AllowAnonymous]
    [HttpGet("eposta-dogrula")]
    public async Task<IActionResult> EpostaDogrula([FromQuery] string jeton)
    {
        await hesapServisi.EpostaDogrulaAsync(jeton);

        return Ok(new MesajYaniti("E-posta adresiniz doğrulandı."));
    }

    [AllowAnonymous]
    [HttpPost("dogrulama-yenile")]
    public async Task<IActionResult> DogrulamaYenile(EpostaIstegi istek)
    {
        await hesapServisi.DogrulamaYenileAsync(istek.Eposta);

        return Ok(new MesajYaniti("Doğrulanmamış bir hesabınız varsa yeni bağlantı e-postanıza gönderildi."));
    }

    [AllowAnonymous]
    [HttpPost("giris")]
    public async Task<IActionResult> GirisYap(GirisIstegi istek)
    {
        var (kullanici, kodJetonu) = await girisServisi.GirisYapAsync(istek);

        if (kodJetonu is not null)
        {
            return Ok(new GirisYaniti(KodGerekli: true, kodJetonu, Kullanici: null));
        }

        return await OturumAcAsync(kullanici);
    }

    [AllowAnonymous]
    [HttpPost("giris/kod")]
    public async Task<IActionResult> KodDogrula(GirisKoduIstegi istek)
    {
        var kullanici = await girisServisi.KodDogrulaAsync(istek);

        return await OturumAcAsync(kullanici);
    }

    [AllowAnonymous]
    [HttpPost("cikis")]
    public async Task<IActionResult> CikisYap()
    {
        await HttpContext.SignOutAsync();

        return Ok(new MesajYaniti("Çıkış yapıldı."));
    }

    [AllowAnonymous]
    [HttpPost("sifre-sifirlama-iste")]
    public async Task<IActionResult> SifreSifirlamaIste(EpostaIstegi istek)
    {
        await hesapServisi.SifreSifirlamaIsteAsync(istek.Eposta);

        return Ok(new MesajYaniti("Bu adresle bir hesabınız varsa sıfırlama bağlantısı e-postanıza gönderildi."));
    }

    [AllowAnonymous]
    [HttpPost("sifre-sifirla")]
    public async Task<IActionResult> SifreSifirla(SifreSifirlamaIstegi istek)
    {
        await hesapServisi.SifreSifirlaAsync(istek);

        return Ok(new MesajYaniti("Şifreniz değiştirildi. Yeni şifrenizle giriş yapabilirsiniz."));
    }

    [Authorize]
    [HttpGet("ben")]
    public async Task<IActionResult> Ben()
    {
        var kullanici = await girisServisi.KullaniciGetirAsync(KullaniciId);

        return Ok(KullaniciYaniti.Olustur(kullanici));
    }

    [Authorize(Roles = $"{nameof(Rol.IkYetkilisi)},{nameof(Rol.Yonetici)}")]
    [HttpPut("iki-adimli-dogrulama")]
    public async Task<IActionResult> IkiAdimliAyarla(IkiAdimliIstegi istek)
    {
        await girisServisi.IkiAdimliAyarlaAsync(KullaniciId, istek.Acik);

        return Ok(new MesajYaniti(istek.Acik ? "İki adımlı doğrulama açıldı." : "İki adımlı doğrulama kapatıldı."));
    }

    private int KullaniciId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<IActionResult> OturumAcAsync(Kullanici kullanici)
    {
        await HttpContext.SignInAsync(OturumOlaylari.KimlikOlustur(kullanici));

        return Ok(new GirisYaniti(KodGerekli: false, Jeton: null, KullaniciYaniti.Olustur(kullanici)));
    }
}
