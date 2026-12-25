using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/basvurular")]
public class BasvurularController(BasvuruServisi basvuruServisi, DurumServisi durumServisi) : ControllerBase
{
    private const int EnFazlaIstekBoyutu = 32 * 1024 * 1024;

    [AllowAnonymous]
    [HttpGet("kvkk-metni")]
    public IActionResult Kvkk()
    {
        return Ok(new KvkkYaniti(KvkkMetni.Surum, KvkkMetni.Metin));
    }

    [Authorize(Roles = nameof(Rol.Ogrenci))]
    [RequestSizeLimit(EnFazlaIstekBoyutu)]
    [HttpPost]
    public async Task<IActionResult> Basvur([FromForm] BasvuruIstegi istek)
    {
        var basvuru = await basvuruServisi.BasvurAsync(User.KullaniciId(), istek);

        return CreatedAtAction(nameof(Getir), new { id = basvuru.Ozet.Id }, basvuru);
    }

    [Authorize(Roles = nameof(Rol.Ogrenci))]
    [HttpGet("benim")]
    public async Task<IActionResult> Benim()
    {
        return Ok(await basvuruServisi.BenimBasvurularimAsync(User.KullaniciId()));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id)
    {
        return Ok(await basvuruServisi.GetirAsync(id, User.KullaniciId(), KullaniciRolu));
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpGet("durum-nedenleri")]
    public async Task<IActionResult> DurumNedenleri()
    {
        return Ok(await durumServisi.NedenleriListeleAsync());
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPost("{id:int}/durum")]
    public async Task<IActionResult> DurumDegistir(int id, DurumIstegi istek)
    {
        await durumServisi.DurumDegistirAsync(id, istek, User.KullaniciId());

        return Ok(await basvuruServisi.GetirAsync(id, User.KullaniciId(), KullaniciRolu));
    }

    [HttpGet("{id:int}/dosyalar/{dosyaId:int}")]
    public async Task<IActionResult> DosyaIndir(int id, int dosyaId)
    {
        var (dosya, icerik) = await basvuruServisi.DosyaGetirAsync(id, dosyaId, User.KullaniciId(), KullaniciRolu);

        return File(icerik, dosya.IcerikTuru, dosya.Ad);
    }

    private Rol KullaniciRolu => Enum.Parse<Rol>(User.FindFirstValue(ClaimTypes.Role)!);
}
