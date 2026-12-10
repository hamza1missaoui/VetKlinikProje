using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Veri;

namespace VetKlinik.Controllers;

public class AnaSayfaController : Controller
{
    private readonly VetKlinikDbContext _db;

    public AnaSayfaController(VetKlinikDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var klinik = await _db.KlinikBilgileri.FirstOrDefaultAsync();
        var islemler = await _db.IslemTurleri.OrderBy(x => x.Baslik).ToListAsync();
        var hekimler = await _db.Hekimler
            .Include(h => h.IslemBaglantilari)
                .ThenInclude(hi => hi.IslemTuru)
            .Include(h => h.Takvimler)
            .OrderBy(h => h.Ad)
            .ThenBy(h => h.Soyad)
            .ToListAsync();

        ViewBag.Klinik = klinik;
        ViewBag.Hekimler = hekimler;
        return View(islemler);
    }
}
