using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/raporlar")]
public class RaporlarController(RaporServisi raporServisi) : ControllerBase
{
    private const int EnFazlaIstekBoyutu = 11 * 1024 * 1024;

    [Authorize(Roles = $"{nameof(Rol.Ogrenci)},{nameof(Rol.EgiticiPersonel)}")]
    [RequestSizeLimit(EnFazlaIstekBoyutu)]
    [HttpPost("{id:int}/dosya")]
    public async Task<IActionResult> DosyaYukle(int id, IFormFile dosya)
    {
        return Ok(await raporServisi.DosyaYukleAsync(id, dosya, User.KullaniciId(), User.KullaniciRolu()));
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPost("{id:int}/egiticiye-gonder")]
    public async Task<IActionResult> EgiticiyeGonder(int id)
    {
        return Ok(await raporServisi.EgiticiyeGonderAsync(id, User.KullaniciId(), User.KullaniciRolu()));
    }

    [Authorize(Roles = nameof(Rol.EgiticiPersonel))]
    [HttpPost("{id:int}/degerlendir")]
    public async Task<IActionResult> Degerlendir(int id, RaporDegerlendirmeIstegi istek)
    {
        return Ok(await raporServisi.DegerlendirAsync(id, istek, User.KullaniciId(), User.KullaniciRolu()));
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPost("{id:int}/okula-teslim")]
    public async Task<IActionResult> OkulaTeslimEt(int id, OkulaTeslimIstegi istek)
    {
        return Ok(await raporServisi.OkulaTeslimEtAsync(
            id, istek.Tarih!.Value, User.KullaniciId(), User.KullaniciRolu()));
    }

    [HttpGet("{id:int}/dosyalar/{dosyaId:int}")]
    public async Task<IActionResult> DosyaGetir(int id, int dosyaId, [FromQuery] bool onizleme = false)
    {
        var (dosya, icerik) = await raporServisi.DosyaGetirAsync(
            id, dosyaId, User.KullaniciId(), User.KullaniciRolu());

        Response.Headers.XContentTypeOptions = "nosniff";

        return onizleme ? File(icerik, dosya.IcerikTuru) : File(icerik, dosya.IcerikTuru, dosya.Ad);
    }
}
