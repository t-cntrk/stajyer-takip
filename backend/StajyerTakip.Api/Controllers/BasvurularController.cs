using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/basvurular")]
public class BasvurularController(
    BasvuruServisi basvuruServisi,
    DurumServisi durumServisi,
    VeriSilmeServisi veriSilmeServisi) : ControllerBase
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

    [Authorize(Roles = nameof(Rol.EgiticiPersonel))]
    [HttpGet("stajyerlerim")]
    public async Task<IActionResult> Stajyerlerim()
    {
        return Ok(await basvuruServisi.StajyerleriListeleAsync(User.KullaniciId()));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id)
    {
        return Ok(await basvuruServisi.GetirAsync(id, User.KullaniciId(), User.KullaniciRolu()));
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] BasvuruFiltresi filtre)
    {
        return Ok(await basvuruServisi.ListeleAsync(filtre));
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpGet("personel")]
    public async Task<IActionResult> Personel()
    {
        return Ok(await basvuruServisi.PersonelListeleAsync());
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

        return await Getir(id);
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPost("{id:int}/kabul")]
    public async Task<IActionResult> KabulEt(int id, KabulIstegi istek)
    {
        await durumServisi.KabulEtAsync(id, istek, User.KullaniciId());

        return await Getir(id);
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPost("{id:int}/mulakat")]
    public async Task<IActionResult> MulakataDavetEt(int id, MulakatIstegi istek)
    {
        await durumServisi.MulakataDavetEtAsync(id, istek);

        return await Getir(id);
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpPut("{id:int}/sorumlu")]
    public async Task<IActionResult> SorumluAta(int id, SorumluIstegi istek)
    {
        await durumServisi.SorumluAtaAsync(id, istek.SorumluId);

        return await Getir(id);
    }

    [Authorize(Roles = nameof(Rol.IkYetkilisi))]
    [HttpDelete("{id:int}/ogrenci-verileri")]
    public async Task<IActionResult> OgrenciVerileriniSil(int id)
    {
        await veriSilmeServisi.TaleptenSilAsync(id);

        return await Getir(id);
    }

    [HttpGet("{id:int}/dosyalar/{dosyaId:int}")]
    public async Task<IActionResult> DosyaIndir(int id, int dosyaId)
    {
        var (dosya, icerik) = await basvuruServisi.DosyaGetirAsync(id, dosyaId, User.KullaniciId(), User.KullaniciRolu());

        return File(icerik, dosya.IcerikTuru, dosya.Ad);
    }
}
