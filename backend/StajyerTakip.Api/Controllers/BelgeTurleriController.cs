using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/belge-turleri")]
[Authorize(Roles = nameof(Rol.Yonetici))]
public class BelgeTurleriController(BelgeTuruServisi belgeTuruServisi) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele()
    {
        return Ok(await belgeTuruServisi.ListeleAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(BelgeTuruIstegi istek)
    {
        return StatusCode(StatusCodes.Status201Created, await belgeTuruServisi.EkleAsync(istek));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, BelgeTuruIstegi istek)
    {
        return Ok(await belgeTuruServisi.GuncelleAsync(id, istek));
    }
}
