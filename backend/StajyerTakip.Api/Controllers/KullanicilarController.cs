using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/kullanicilar")]
[Authorize(Roles = nameof(Rol.Yonetici))]
public class KullanicilarController(KullaniciServisi kullaniciServisi) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] Rol? rol, [FromQuery] int sayfa = 1)
    {
        return Ok(await kullaniciServisi.ListeleAsync(rol, sayfa));
    }

    [HttpPost]
    public async Task<IActionResult> PersonelEkle(PersonelIstegi istek)
    {
        var kullanici = await kullaniciServisi.PersonelEkleAsync(istek);

        return StatusCode(StatusCodes.Status201Created, kullanici);
    }

    [HttpPut("{id:int}/rol")]
    public async Task<IActionResult> RolDegistir(int id, RolIstegi istek)
    {
        var islemiYapanId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        return Ok(await kullaniciServisi.RolDegistirAsync(id, istek.Rol, islemiYapanId));
    }
}
