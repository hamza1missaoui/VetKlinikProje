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

        ViewBag.Klinik = klinik;
        return View(islemler);
    }
}
