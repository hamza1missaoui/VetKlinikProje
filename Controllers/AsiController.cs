using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Formlar;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Uye")]
public class AsiController : Controller
{
    private readonly VetKlinikDbContext _db;

    public AsiController(VetKlinikDbContext db)
    {
        _db = db;
    }

    private string KullaniciIdGetir() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Gereksinim 3: Uyenin kendi hayvanina ait asi gecmisini listeleme
    public async Task<IActionResult> Liste(int hastaId)
    {
        var sahipId = KullaniciIdGetir();
        var hasta = await _db.HastaHayvanlar
            .Include(h => h.Asilar)
            .FirstOrDefaultAsync(h => h.Id == hastaId && h.SahipId == sahipId);

        if (hasta == null)
        {
            return NotFound();
        }

        hasta.Asilar = hasta.Asilar
            .OrderByDescending(a => a.UygulamaTarihi)
            .ToList();

        return View(hasta);
    }

    [HttpGet]
    public async Task<IActionResult> Yeni(int hastaId)
    {
        var sahipId = KullaniciIdGetir();
        var hasta = await _db.HastaHayvanlar
            .FirstOrDefaultAsync(h => h.Id == hastaId && h.SahipId == sahipId);

        if (hasta == null)
        {
            return NotFound();
        }

        ViewBag.HastaIsim = hasta.Isim;
        return View(new AsiFormu { HastaHayvanId = hasta.Id });
    }

    // Gereksinim 3: IDOR korumali yeni asi kaydi ekleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Yeni(AsiFormu form)
    {
        var sahipId = KullaniciIdGetir();
        var hasta = await _db.HastaHayvanlar
            .FirstOrDefaultAsync(h => h.Id == form.HastaHayvanId && h.SahipId == sahipId);

        if (hasta == null)
        {
            return NotFound();
        }

        if (form.TekrarTarihi.HasValue && form.TekrarTarihi.Value < form.UygulamaTarihi)
        {
            ModelState.AddModelError("", "Tekrar tarihi uygulama tarihinden önce olamaz.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.HastaIsim = hasta.Isim;
            return View(form);
        }

        var yeniAsi = new AsiGecmisi
        {
            HastaHayvanId = hasta.Id,
            AsiIsmi = form.AsiIsmi.Trim(),
            UygulamaTarihi = form.UygulamaTarihi,
            TekrarTarihi = form.TekrarTarihi
        };

        _db.AsiGecmisleri.Add(yeniAsi);
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{yeniAsi.AsiIsmi} kaydı eklendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Liste), new { hastaId = hasta.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var sahipId = KullaniciIdGetir();
        var asi = await _db.AsiGecmisleri
            .Include(a => a.HastaHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.HastaHayvan!.SahipId == sahipId);

        if (asi == null)
        {
            return NotFound();
        }

        ViewBag.HastaIsim = asi.HastaHayvan!.Isim;
        var form = new AsiFormu
        {
            Id = asi.Id,
            HastaHayvanId = asi.HastaHayvanId,
            AsiIsmi = asi.AsiIsmi,
            UygulamaTarihi = asi.UygulamaTarihi,
            TekrarTarihi = asi.TekrarTarihi
        };

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, AsiFormu form)
    {
        var sahipId = KullaniciIdGetir();
        var asi = await _db.AsiGecmisleri
            .Include(a => a.HastaHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.HastaHayvan!.SahipId == sahipId);

        if (asi == null)
        {
            return NotFound();
        }

        if (form.TekrarTarihi.HasValue && form.TekrarTarihi.Value < form.UygulamaTarihi)
        {
            ModelState.AddModelError("", "Tekrar tarihi uygulama tarihinden önce olamaz.");
        }

        if (!ModelState.IsValid)
        {
            form.Id = asi.Id;
            form.HastaHayvanId = asi.HastaHayvanId;
            ViewBag.HastaIsim = asi.HastaHayvan!.Isim;
            return View(form);
        }

        asi.AsiIsmi = form.AsiIsmi.Trim();
        asi.UygulamaTarihi = form.UygulamaTarihi;
        asi.TekrarTarihi = form.TekrarTarihi;

        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{asi.AsiIsmi} kaydı güncellendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Liste), new { hastaId = asi.HastaHayvanId });
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var sahipId = KullaniciIdGetir();
        var asi = await _db.AsiGecmisleri
            .Include(a => a.HastaHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.HastaHayvan!.SahipId == sahipId);

        if (asi == null)
        {
            return NotFound();
        }

        return View(asi);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var sahipId = KullaniciIdGetir();
        var asi = await _db.AsiGecmisleri
            .Include(a => a.HastaHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.HastaHayvan!.SahipId == sahipId);

        if (asi == null)
        {
            return NotFound();
        }

        var hastaId = asi.HastaHayvanId;
        _db.AsiGecmisleri.Remove(asi);
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{asi.AsiIsmi} kaydı silindi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Liste), new { hastaId });
    }
}
