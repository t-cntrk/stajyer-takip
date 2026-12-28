using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/belgeler")]
public class BelgelerController(BelgeServisi belgeServisi) : ControllerBase
{
    private const int EnFazlaIstekBoyutu = 11 * 1024 * 1024;

    [Authorize(Roles = $"{nameof(Rol.Ogrenci)},{nameof(Rol.IkYetkilisi)}")]
    [RequestSizeLimit(EnFazlaIstekBoyutu)]
    [HttpPost("{id:int}/dosya")]
    public async Task<IActionResult> DosyaYukle(int id, IFormFile dosya)
    {
        return Ok(await belgeServisi.DosyaYukleAsync(id, dosya, User.KullaniciId(), User.KullaniciRolu()));
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPost("{id:int}/pdf")]
    public async Task<IActionResult> PdfOlustur(int id)
    {
        return Ok(await belgeServisi.PdfOlusturAsync(id, User.KullaniciId(), User.KullaniciRolu()));
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPost("{id:int}/gonder")]
    public async Task<IActionResult> OgrenciyeGonder(int id)
    {
        return Ok(await belgeServisi.OgrenciyeGonderAsync(id, User.KullaniciId(), User.KullaniciRolu()));
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPost("{id:int}/degerlendir")]
    public async Task<IActionResult> Degerlendir(int id, BelgeDegerlendirmeIstegi istek)
    {
        return Ok(await belgeServisi.DegerlendirAsync(id, istek, User.KullaniciId(), User.KullaniciRolu()));
    }

    [HttpGet("{id:int}/surumler/{surumId:int}")]
    public async Task<IActionResult> DosyaGetir(int id, int surumId, [FromQuery] bool onizleme = false)
    {
        var (surum, icerik) = await belgeServisi.DosyaGetirAsync(
            id, surumId, User.KullaniciId(), User.KullaniciRolu());

        Response.Headers.XContentTypeOptions = "nosniff";

        return onizleme ? File(icerik, surum.IcerikTuru) : File(icerik, surum.IcerikTuru, surum.Ad);
    }
}
