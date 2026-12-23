using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/hesap")]
public class HesapController(HesapServisi hesapServisi) : ControllerBase
{
    [HttpPost("kayit")]
    public async Task<IActionResult> KayitOl(KayitIstegi istek)
    {
        await hesapServisi.KayitOlAsync(istek);

        return StatusCode(
            StatusCodes.Status201Created,
            new MesajYaniti("Hesabınız oluşturuldu. E-postanıza gelen bağlantıyla adresinizi doğrulayın."));
    }

    [HttpGet("eposta-dogrula")]
    public async Task<IActionResult> EpostaDogrula([FromQuery] string jeton)
    {
        await hesapServisi.EpostaDogrulaAsync(jeton);

        return Ok(new MesajYaniti("E-posta adresiniz doğrulandı."));
    }

    [HttpPost("dogrulama-yenile")]
    public async Task<IActionResult> DogrulamaYenile(EpostaIstegi istek)
    {
        await hesapServisi.DogrulamaYenileAsync(istek.Eposta);

        return Ok(new MesajYaniti("Doğrulanmamış bir hesabınız varsa yeni bağlantı e-postanıza gönderildi."));
    }
}
