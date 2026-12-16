using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.ApiModelleri;
using VetKlinik.Business;

namespace VetKlinik.ApiControllers;

[ApiController]
[Route("api/hastalar")]
[Authorize]
public class HastalarApiController : ControllerBase
{
    private readonly HastaTakipYoneticisi _hastaTakipYoneticisi;

    public HastalarApiController(HastaTakipYoneticisi hastaTakipYoneticisi)
    {
        _hastaTakipYoneticisi = hastaTakipYoneticisi;
    }

    // Gereksinim 6: Yalnizca hayvan sahibine acik asi takvimi REST API ucu
    [HttpGet("{id:int}/asilar")]
    public async Task<ActionResult<HastaAsiTakvimiDto>> AsilariGetir(int id)
    {
        var sahipId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var sonuc = await _hastaTakipYoneticisi.AsiTakvimiGetir(sahipId, hayvanId: id);
        var kayit = sonuc.FirstOrDefault();

        if (kayit == null)
        {
            return NotFound(new { mesaj = "Evcil hayvan bulunamadı." });
        }

        return Ok(kayit);
    }
}
