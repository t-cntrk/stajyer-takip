using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(Rol.IkYetkilisi))]
[Route("api/basvurular/{id:int}")]
public class StajSonuController(
    BasvuruServisi basvuruServisi,
    DevletKatkisiServisi devletKatkisiServisi,
    OdemeServisi odemeServisi) : ControllerBase
{
    private const int EnFazlaIstekBoyutu = 11 * 1024 * 1024;

    [HttpPut("devlet-katkisi")]
    public async Task<IActionResult> DevletKatkisiIsaretle(int id, DevletKatkisiIsareti istek)
    {
        await devletKatkisiServisi.IsaretleAsync(id, istek.Isaretli);

        return await BasvuruYanitiAsync(id);
    }

    [RequestSizeLimit(EnFazlaIstekBoyutu)]
    [HttpPost("devlet-katkisi/adim")]
    public async Task<IActionResult> DevletKatkisiAdimi(int id, [FromForm] DevletKatkisiAdimIstegi istek)
    {
        await devletKatkisiServisi.AdimKaydetAsync(id, istek, User.KullaniciId());

        return await BasvuruYanitiAsync(id);
    }

    [RequestSizeLimit(EnFazlaIstekBoyutu)]
    [HttpPost("odemeler")]
    public async Task<IActionResult> OdemeEkle(int id, [FromForm] OdemeIstegi istek)
    {
        await odemeServisi.EkleAsync(id, istek);

        return await BasvuruYanitiAsync(id);
    }

    [RequestSizeLimit(EnFazlaIstekBoyutu)]
    [HttpPut("odemeler/{odemeId:int}")]
    public async Task<IActionResult> OdemeGuncelle(int id, int odemeId, [FromForm] OdemeIstegi istek)
    {
        await odemeServisi.GuncelleAsync(id, odemeId, istek);

        return await BasvuruYanitiAsync(id);
    }

    [HttpDelete("odemeler/{odemeId:int}")]
    public async Task<IActionResult> OdemeSil(int id, int odemeId)
    {
        await odemeServisi.SilAsync(id, odemeId);

        return await BasvuruYanitiAsync(id);
    }

    [RequestSizeLimit(EnFazlaIstekBoyutu)]
    [HttpPost("odemeler/{odemeId:int}/dekont")]
    public async Task<IActionResult> DekontEkle(int id, int odemeId, IFormFile dosya)
    {
        await odemeServisi.DekontEkleAsync(id, odemeId, dosya);

        return await BasvuruYanitiAsync(id);
    }

    [HttpGet("odemeler/{odemeId:int}/dekont")]
    public async Task<IActionResult> DekontGetir(int id, int odemeId)
    {
        var (odeme, icerik) = await odemeServisi.DekontGetirAsync(id, odemeId);

        return File(icerik, odeme.DekontIcerikTuru!, odeme.DekontAdi);
    }

    private async Task<IActionResult> BasvuruYanitiAsync(int id)
    {
        return Ok(await basvuruServisi.GetirAsync(id, User.KullaniciId(), User.KullaniciRolu()));
    }
}
