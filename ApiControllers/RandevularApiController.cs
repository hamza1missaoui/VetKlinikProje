using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.ApiModelleri;
using VetKlinik.Business;

namespace VetKlinik.ApiControllers;

[ApiController]
[Route("api/randevular")]
[Authorize(Roles = "Uye")]
public class RandevularApiController : ControllerBase
{
    private readonly RandevuYoneticisi _randevuYoneticisi;

    public RandevularApiController(RandevuYoneticisi randevuYoneticisi)
    {
        _randevuYoneticisi = randevuYoneticisi;
    }

    // Gereksinim 6: REST API uzerinden cakisma kontrollu yeni randevu olusturma
    [HttpPost]
    public async Task<IActionResult> Olustur([FromBody] RandevuIstekDto istek)
    {
        var sahipId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var sonuc = await _randevuYoneticisi.RandevuOlustur(
            sahipId,
            istek.HastaHayvanId,
            istek.HekimId,
            istek.IslemTuruId,
            istek.Tarih,
            istek.BaslangicSaati);

        if (!sonuc.Basarili)
        {
            return BadRequest(new { mesaj = sonuc.Mesaj });
        }

        return Created($"/api/randevular/{sonuc.KayitId}", new
        {
            id = sonuc.KayitId,
            mesaj = sonuc.Mesaj
        });
    }
}
