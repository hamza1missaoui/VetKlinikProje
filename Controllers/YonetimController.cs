using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Formlar;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Admin")]
public class YonetimController : Controller
{
    private readonly VetKlinikDbContext _db;

    public YonetimController(VetKlinikDbContext db)
    {
        _db = db;
    }

    // Gereksinim 3: Admin paneli ozet istatistik kartlari
    public async Task<IActionResult> Index()
    {
        ViewBag.HastaSayisi = await _db.HastaHayvanlar.CountAsync();
        ViewBag.HekimSayisi = await _db.Hekimler.CountAsync();
        ViewBag.BekleyenRandevu = await _db.RandevuKayitlari
            .CountAsync(r => r.Durum == RandevuOnayDurumu.OnayBekliyor);

        // SQLite decimal Sum kisiti nedeniyle bellege alip topla
        var gelirUcretleri = await _db.RandevuKayitlari
            .Where(r => r.Durum == RandevuOnayDurumu.Onayli || r.Durum == RandevuOnayDurumu.Tamamlandi)
            .Select(r => r.ToplamUcret)
            .ToListAsync();
        ViewBag.ToplamGelir = gelirUcretleri.Sum();

        return View();
    }

    // Gereksinim 3: Tek klinik bilgisinin goruntulenmesi ve guncellenmesi
    [HttpGet]
    public async Task<IActionResult> KlinikBilgileri()
    {
        var klinik = await _db.KlinikBilgileri.FirstOrDefaultAsync();
        if (klinik == null)
        {
            return NotFound();
        }

        var form = new KlinikBilgisiFormu
        {
            KlinikAdi = klinik.KlinikAdi,
            Telefon = klinik.Telefon,
            Adres = klinik.Adres,
            MesaiBaslangic = klinik.MesaiBaslangic,
            MesaiBitis = klinik.MesaiBitis
        };

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KlinikBilgileri(KlinikBilgisiFormu form)
    {
        if (form.MesaiBitis <= form.MesaiBaslangic)
        {
            ModelState.AddModelError("", "Mesai bitiş saati, başlangıç saatinden sonra olmalıdır.");
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var klinik = await _db.KlinikBilgileri.FirstOrDefaultAsync();
        if (klinik == null)
        {
            return NotFound();
        }

        klinik.KlinikAdi = form.KlinikAdi.Trim();
        klinik.Telefon = form.Telefon.Trim();
        klinik.Adres = form.Adres.Trim();
        klinik.MesaiBaslangic = form.MesaiBaslangic;
        klinik.MesaiBitis = form.MesaiBitis;

        await _db.SaveChangesAsync();

        TempData["Bildirim"] = "Klinik bilgileri güncellendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(KlinikBilgileri));
    }

    // Gereksinim 6: jQuery ile /api/istatistik/gelir ucundan beslenen gelir raporu sayfasi
    [HttpGet]
    public IActionResult GelirRaporu()
    {
        return View();
    }
}
