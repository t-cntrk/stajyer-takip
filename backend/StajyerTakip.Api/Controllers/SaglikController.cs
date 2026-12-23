using Microsoft.AspNetCore.Mvc;

namespace StajyerTakip.Api.Controllers;

/// <summary>API'nin ayakta olup olmadığını kontrol etmek için kullanılır.</summary>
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
