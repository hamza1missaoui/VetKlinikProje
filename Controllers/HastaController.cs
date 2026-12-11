using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Formlar;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Uye")]
public class HastaController : Controller
{
    private readonly VetKlinikDbContext _db;

    public HastaController(VetKlinikDbContext db)
    {
        _db = db;
    }

    private string KullaniciIdGetir() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Gereksinim 3: Uyenin kendi evcil hayvanlarini listelemesi
    public async Task<IActionResult> Index()
    {
        var sahipId = KullaniciIdGetir();
        var hastalar = await _db.HastaHayvanlar
            .Include(h => h.Asilar)
            .Where(h => h.SahipId == sahipId)
            .OrderBy(h => h.Isim)
            .ToListAsync();

        return View(hastalar);
    }

    [HttpGet]
    public IActionResult Yeni()
    {
        return View(new HastaFormu());
    }

    // Gereksinim 3: Yeni evcil hayvan ekleme (form modeli ve PRG deseni)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Yeni(HastaFormu form)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        if (form.DogumTarihi > bugun)
        {
            ModelState.AddModelError("", "Doğum tarihi bugünden ileri bir tarih olamaz.");
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var yeniHasta = new HastaHayvan
        {
            Isim = form.Isim.Trim(),
            Tur = form.Tur.Trim(),
            Cins = form.Cins.Trim(),
            DogumTarihi = form.DogumTarihi,
            AgirlikKg = form.AgirlikKg,
            SahipId = KullaniciIdGetir()
        };

        _db.HastaHayvanlar.Add(yeniHasta);
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{yeniHasta.Isim} başarıyla eklendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Index));
    }

    // Gereksinim 3: IDOR korumali evcil hayvan duzenleme
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var sahipId = KullaniciIdGetir();
        var hasta = await _db.HastaHayvanlar
            .FirstOrDefaultAsync(h => h.Id == id && h.SahipId == sahipId);

        if (hasta == null)
        {
            return NotFound();
        }

        var form = new HastaFormu
        {
            Id = hasta.Id,
            Isim = hasta.Isim,
            Tur = hasta.Tur,
            Cins = hasta.Cins,
            DogumTarihi = hasta.DogumTarihi,
            AgirlikKg = hasta.AgirlikKg
        };

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, HastaFormu form)
    {
        var sahipId = KullaniciIdGetir();
        var hasta = await _db.HastaHayvanlar
            .FirstOrDefaultAsync(h => h.Id == id && h.SahipId == sahipId);

        if (hasta == null)
        {
            return NotFound();
        }

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        if (form.DogumTarihi > bugun)
        {
            ModelState.AddModelError("", "Doğum tarihi bugünden ileri bir tarih olamaz.");
        }

        if (!ModelState.IsValid)
        {
            form.Id = id;
            return View(form);
        }

        hasta.Isim = form.Isim.Trim();
        hasta.Tur = form.Tur.Trim();
        hasta.Cins = form.Cins.Trim();
        hasta.DogumTarihi = form.DogumTarihi;
        hasta.AgirlikKg = form.AgirlikKg;

        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{hasta.Isim} bilgileri güncellendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var sahipId = KullaniciIdGetir();
        var hasta = await _db.HastaHayvanlar
            .FirstOrDefaultAsync(h => h.Id == id && h.SahipId == sahipId);

        if (hasta == null)
        {
            return NotFound();
        }

        return View(hasta);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var sahipId = KullaniciIdGetir();
        var hasta = await _db.HastaHayvanlar
            .FirstOrDefaultAsync(h => h.Id == id && h.SahipId == sahipId);

        if (hasta == null)
        {
            return NotFound();
        }

        // Randevu kaydi bulunan hayvanin silinmesini engelle
        var randevusuVarMi = await _db.RandevuKayitlari.AnyAsync(r => r.HastaHayvanId == id);
        if (randevusuVarMi)
        {
            TempData["Bildirim"] = "Bu evcil hayvana ait randevu kaydı bulunduğu için silinemez.";
            TempData["BildirimTipi"] = "danger";
            return RedirectToAction(nameof(Index));
        }

        _db.HastaHayvanlar.Remove(hasta);
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{hasta.Isim} kaydı silindi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Index));
    }
}
