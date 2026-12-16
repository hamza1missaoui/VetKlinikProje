using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.ApiModelleri;
using VetKlinik.Business;
using VetKlinik.Veri;

namespace VetKlinik.ApiControllers;

[ApiController]
[Route("api/hekimler")]
public class HekimlerApiController : ControllerBase
{
    private readonly VetKlinikDbContext _db;
    private readonly RandevuYoneticisi _randevuYoneticisi;

    public HekimlerApiController(VetKlinikDbContext db, RandevuYoneticisi randevuYoneticisi)
    {
        _db = db;
        _randevuYoneticisi = randevuYoneticisi;
    }

    // Gereksinim 6: Secilen islem ve tarih icin musait hekim saatlerini donduren REST API
    [HttpGet("musaitlik")]
    public async Task<ActionResult<List<HekimMusaitlikDto>>> MusaitlikGetir(
        [FromQuery] int islemId,
        [FromQuery] string? tarih)
    {
        if (islemId <= 0 || string.IsNullOrWhiteSpace(tarih) || !DateOnly.TryParse(tarih, out var seciliTarih))
        {
            return BadRequest(new { mesaj = "Geçerli bir islemId ve tarih (YYYY-AA-GG) parametresi giriniz." });
        }

        if (seciliTarih < DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new { mesaj = "Geçmiş bir tarih için müsaitlik sorgulanamaz." });
        }

        var islemVarMi = await _db.IslemTurleri.AnyAsync(i => i.Id == islemId);
        if (!islemVarMi)
        {
            return NotFound(new { mesaj = "Belirtilen işlem türü bulunamadı." });
        }

        var slotlar = await _randevuYoneticisi.MusaitSlotlariBul(islemId, seciliTarih);
        return Ok(slotlar);
    }
}
