using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Formlar;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Admin")]
public class IslemTuruController : Controller
{
    private readonly VetKlinikDbContext _db;

    public IslemTuruController(VetKlinikDbContext db)
    {
        _db = db;
    }

    // Gereksinim 3: Admin islem turleri listesi
    public async Task<IActionResult> Index()
    {
        var islemler = await _db.IslemTurleri
            .OrderBy(i => i.Baslik)
            .ToListAsync();

        return View(islemler);
    }

    [HttpGet]
    public IActionResult Yeni()
    {
        return View(new IslemTuruFormu());
    }

    // Gereksinim 3: Yeni islem turu ekleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Yeni(IslemTuruFormu form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var yeniIslem = new IslemTuru
        {
            Baslik = form.Baslik.Trim(),
            SureDk = form.SureDk,
            Fiyat = form.Fiyat
        };

        _db.IslemTurleri.Add(yeniIslem);
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{yeniIslem.Baslik} işlem türü eklendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var islem = await _db.IslemTurleri.FindAsync(id);
        if (islem == null)
        {
            return NotFound();
        }

        var form = new IslemTuruFormu
        {
            Id = islem.Id,
            Baslik = islem.Baslik,
            SureDk = islem.SureDk,
            Fiyat = islem.Fiyat
        };

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, IslemTuruFormu form)
    {
        var islem = await _db.IslemTurleri.FindAsync(id);
        if (islem == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            form.Id = id;
            return View(form);
        }

        islem.Baslik = form.Baslik.Trim();
        islem.SureDk = form.SureDk;
        islem.Fiyat = form.Fiyat;

        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{islem.Baslik} işlem türü güncellendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var islem = await _db.IslemTurleri.FindAsync(id);
        if (islem == null)
        {
            return NotFound();
        }

        return View(islem);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var islem = await _db.IslemTurleri.FindAsync(id);
        if (islem == null)
        {
            return NotFound();
        }

        // Randevuda kullanilan islem turunun silinmesini engelle
        var randevudaKullaniliyorMu = await _db.RandevuKayitlari.AnyAsync(r => r.IslemTuruId == id);
        if (randevudaKullaniliyorMu)
        {
            TempData["Bildirim"] = "Bu işlem türü mevcut randevularda kullanıldığı için silinemez.";
            TempData["BildirimTipi"] = "danger";
            return RedirectToAction(nameof(Index));
        }

        _db.IslemTurleri.Remove(islem);
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"{islem.Baslik} işlem türü silindi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Index));
    }
}
