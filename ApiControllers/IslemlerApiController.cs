using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.ApiModelleri;
using VetKlinik.Veri;

namespace VetKlinik.ApiControllers;

[ApiController]
[Route("api/islemler")]
public class IslemlerApiController : ControllerBase
{
    private readonly VetKlinikDbContext _db;

    public IslemlerApiController(VetKlinikDbContext db)
    {
        _db = db;
    }

    // Gereksinim 6: Tum islem turlerini DTO olarak donduren herkese acik REST API
    [HttpGet]
    public async Task<ActionResult<List<IslemDto>>> Listele()
    {
        var liste = await _db.IslemTurleri
            .OrderBy(i => i.Baslik)
            .Select(i => new IslemDto
            {
                Id = i.Id,
                Baslik = i.Baslik,
                SureDk = i.SureDk,
                Fiyat = i.Fiyat
            })
            .ToListAsync();

        return Ok(liste);
    }
}
