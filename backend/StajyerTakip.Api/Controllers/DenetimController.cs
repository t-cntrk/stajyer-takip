using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/denetim")]
[Authorize(Roles = nameof(Rol.Yonetici))]
public class DenetimController(DenetimServisi denetimServisi) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] DenetimIslemi? islem, [FromQuery] int sayfa = 1)
    {
        return Ok(await denetimServisi.ListeleAsync(islem, sayfa));
    }
}
