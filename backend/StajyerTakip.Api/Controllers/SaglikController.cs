using Microsoft.AspNetCore.Mvc;

namespace StajyerTakip.Api.Controllers;

[ApiController]
[Route("api/saglik")]
public class SaglikController : ControllerBase
{
    [HttpGet]
    public IActionResult Getir()
    {
        return Ok(new { durum = "çalışıyor", zaman = DateTime.UtcNow });
    }
}
