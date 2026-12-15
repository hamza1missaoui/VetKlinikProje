using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Business;
using VetKlinik.Models.Formlar;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Admin,Veteriner")]
public class RandevuYonetimController : Controller
{
    private readonly VetKlinikDbContext _db;
    private readonly RandevuYoneticisi _randevuYoneticisi;

    public RandevuYonetimController(VetKlinikDbContext db, RandevuYoneticisi randevuYoneticisi)
    {
        _db = db;
        _randevuYoneticisi = randevuYoneticisi;
    }

    private string KullaniciIdGetir() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Gereksinim 5: Admin tum randevulari, Veteriner yalnizca kendi randevularini filtreli listeler
    public async Task<IActionResult> Index(string? filtre = null)
    {
        var kullaniciId = KullaniciIdGetir();
        var adminMi = User.IsInRole("Admin");

        var sorgu = _db.RandevuKayitlari
            .Include(r => r.HastaHayvan)
                .ThenInclude(h => h!.Sahip)
            .Include(r => r.Hekim)
            .Include(r => r.IslemTuru)
            .AsQueryable();

        if (!adminMi)
        {
            sorgu = sorgu.Where(r => r.Hekim != null && r.Hekim.HesapId == kullaniciId);
        }

        sorgu = filtre?.ToLowerInvariant() switch
        {
            "bekleyen" => sorgu.Where(r => r.Durum == RandevuOnayDurumu.OnayBekliyor),
            "onayli" => sorgu.Where(r => r.Durum == RandevuOnayDurumu.Onayli),
            "tamamlanan" => sorgu.Where(r => r.Durum == RandevuOnayDurumu.Tamamlandi),
            _ => sorgu
        };

        var randevular = await sorgu
            .OrderByDescending(r => r.Tarih)
            .ThenByDescending(r => r.BaslangicSaati)
            .ToListAsync();

        ViewBag.AktifFiltre = filtre?.ToLowerInvariant() ?? "tumu";
        ViewBag.KullaniciId = kullaniciId;
        return View(randevular);
    }

    // Gereksinim 5: Randevu onaylama, reddetme ve tamamlama akisi
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumGuncelle(int id, RandevuOnayDurumu yeniDurum, string? filtre = null)
    {
        var kullaniciId = KullaniciIdGetir();
        var adminMi = User.IsInRole("Admin");

        var sonuc = await _randevuYoneticisi.DurumDegistir(id, yeniDurum, kullaniciId, adminMi);

        TempData["Bildirim"] = sonuc.Mesaj;
        TempData["BildirimTipi"] = sonuc.Basarili ? "success" : "danger";
        return RedirectToAction(nameof(Index), new { filtre });
    }

    // Gereksinim 5: Tamamlanan randevu icin veteriner hekim notu ekrani
    [HttpGet]
    public async Task<IActionResult> NotYaz(int id)
    {
        var kullaniciId = KullaniciIdGetir();
        var randevu = await _db.RandevuKayitlari
            .Include(r => r.HastaHayvan)
            .Include(r => r.IslemTuru)
            .Include(r => r.Hekim)
            .FirstOrDefaultAsync(r => r.Id == id && r.Hekim != null && r.Hekim.HesapId == kullaniciId);

        if (randevu == null)
        {
            return NotFound();
        }

        if (randevu.Durum != RandevuOnayDurumu.Tamamlandi)
        {
            TempData["Bildirim"] = "Hekim notu yalnızca tamamlanan randevulara yazılabilir.";
            TempData["BildirimTipi"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Randevu = randevu;
        return View(new HekimNotuFormu
        {
            RandevuId = randevu.Id,
            HekimNotu = randevu.HekimNotu ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NotYaz(HekimNotuFormu form)
    {
        var kullaniciId = KullaniciIdGetir();
        var randevu = await _db.RandevuKayitlari
            .Include(r => r.HastaHayvan)
            .Include(r => r.IslemTuru)
            .Include(r => r.Hekim)
            .FirstOrDefaultAsync(r => r.Id == form.RandevuId && r.Hekim != null && r.Hekim.HesapId == kullaniciId);

        if (randevu == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var sonuc = await _randevuYoneticisi.HekimNotuEkle(form.RandevuId, form.HekimNotu, kullaniciId);
            if (sonuc.Basarili)
            {
                TempData["Bildirim"] = sonuc.Mesaj;
                TempData["BildirimTipi"] = "success";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", sonuc.Mesaj ?? "Hekim notu kaydedilemedi.");
        }

        ViewBag.Randevu = randevu;
        return View(form);
    }
}
