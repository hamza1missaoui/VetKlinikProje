using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.ApiModelleri;
using VetKlinik.Business;

namespace VetKlinik.ApiControllers;

[ApiController]
[Route("api/istatistik")]
[Authorize(Roles = "Admin")]
public class IstatistikApiController : ControllerBase
{
    private readonly IstatistikYoneticisi _istatistikYoneticisi;

    public IstatistikApiController(IstatistikYoneticisi istatistikYoneticisi)
    {
        _istatistikYoneticisi = istatistikYoneticisi;
    }

    // Gereksinim 6: Yalnizca Admin erisimli tarih filtreli gelir ozeti REST API
    [HttpGet("gelir")]
    public async Task<ActionResult<List<GelirOzetiDto>>> GelirGetir(
        [FromQuery] DateOnly? baslangic,
        [FromQuery] DateOnly? bitis)
    {
        var ozet = await _istatistikYoneticisi.GelirOzetiGetir(baslangic, bitis);
        return Ok(ozet);
    }
}
