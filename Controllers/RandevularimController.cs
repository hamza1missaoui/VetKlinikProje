using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Business;
using VetKlinik.Models.Formlar;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Uye")]
public class RandevularimController : Controller
{
    private readonly VetKlinikDbContext _db;
    private readonly RandevuYoneticisi _randevuYoneticisi;

    public RandevularimController(VetKlinikDbContext db, RandevuYoneticisi randevuYoneticisi)
    {
        _db = db;
        _randevuYoneticisi = randevuYoneticisi;
    }

    private string KullaniciIdGetir() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Gereksinim 4: Uyenin kendi randevularini ve tamamlanan muayene notlarini goruntulemesi
    public async Task<IActionResult> Index()
    {
        var sahipId = KullaniciIdGetir();
        var randevular = await _db.RandevuKayitlari
            .Include(r => r.HastaHayvan)
            .Include(r => r.Hekim)
            .Include(r => r.IslemTuru)
            .Where(r => r.HastaHayvan!.SahipId == sahipId)
            .OrderByDescending(r => r.Tarih)
            .ThenByDescending(r => r.BaslangicSaati)
            .ToListAsync();

        return View(randevular);
    }

    [HttpGet]
    public async Task<IActionResult> Yeni()
    {
        var sahipId = KullaniciIdGetir();
        var hastaVarMi = await _db.HastaHayvanlar.AnyAsync(h => h.SahipId == sahipId);
        if (!hastaVarMi)
        {
            TempData["Bildirim"] = "Randevu alabilmek için önce en az bir evcil hayvan eklemelisiniz.";
            TempData["BildirimTipi"] = "warning";
            return RedirectToAction("Yeni", "Hasta");
        }

        await SecimListeleriniDoldurAsync(sahipId);
        return View(new RandevuFormu());
    }

    // Gereksinim 4: Yeni randevu kaydi ve cakisma hatalarinin formda gosterilmesi
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Yeni(RandevuFormu form)
    {
        var sahipId = KullaniciIdGetir();

        if (ModelState.IsValid)
        {
            var sonuc = await _randevuYoneticisi.RandevuOlustur(
                sahipId,
                form.HastaHayvanId,
                form.HekimId,
                form.IslemTuruId,
                form.Tarih,
                form.BaslangicSaati);

            if (sonuc.Basarili)
            {
                TempData["Bildirim"] = sonuc.Mesaj;
                TempData["BildirimTipi"] = "success";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", sonuc.Mesaj ?? "Randevu oluşturulamadı.");
        }

        await SecimListeleriniDoldurAsync(sahipId);
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var sahipId = KullaniciIdGetir();
        var randevu = await _db.RandevuKayitlari
            .Include(r => r.HastaHayvan)
            .FirstOrDefaultAsync(r => r.Id == id && r.HastaHayvan!.SahipId == sahipId);

        if (randevu == null)
        {
            return NotFound();
        }

        if (randevu.Durum != RandevuOnayDurumu.OnayBekliyor)
        {
            TempData["Bildirim"] = "Yalnızca onay bekleyen randevular düzenlenebilir.";
            TempData["BildirimTipi"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        await SecimListeleriniDoldurAsync(sahipId);
        var form = new RandevuFormu
        {
            Id = randevu.Id,
            HastaHayvanId = randevu.HastaHayvanId,
            IslemTuruId = randevu.IslemTuruId,
            HekimId = randevu.HekimId,
            Tarih = randevu.Tarih,
            BaslangicSaati = randevu.BaslangicSaati
        };

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, RandevuFormu form)
    {
        var sahipId = KullaniciIdGetir();
        var randevuVarMi = await _db.RandevuKayitlari
            .AnyAsync(r => r.Id == id && r.HastaHayvan!.SahipId == sahipId);

        if (!randevuVarMi)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var sonuc = await _randevuYoneticisi.RandevuGuncelle(
                id,
                sahipId,
                form.HastaHayvanId,
                form.HekimId,
                form.IslemTuruId,
                form.Tarih,
                form.BaslangicSaati);

            if (sonuc.Basarili)
            {
                TempData["Bildirim"] = sonuc.Mesaj;
                TempData["BildirimTipi"] = "success";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", sonuc.Mesaj ?? "Randevu güncellenemedi.");
        }

        form.Id = id;
        await SecimListeleriniDoldurAsync(sahipId);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Iptal(int id)
    {
        var sahipId = KullaniciIdGetir();
        var sonuc = await _randevuYoneticisi.RandevuIptalEt(id, sahipId);

        TempData["Bildirim"] = sonuc.Mesaj;
        TempData["BildirimTipi"] = sonuc.Basarili ? "success" : "danger";
        return RedirectToAction(nameof(Index));
    }

    private async Task SecimListeleriniDoldurAsync(string sahipId)
    {
        var hastalar = await _db.HastaHayvanlar
            .Where(h => h.SahipId == sahipId)
            .OrderBy(h => h.Isim)
            .ToListAsync();

        var islemler = await _db.IslemTurleri
            .OrderBy(i => i.Baslik)
            .Select(i => new
            {
                i.Id,
                Metin = $"{i.Baslik} ({i.SureDk} dk - {i.Fiyat:N2} TL)"
            })
            .ToListAsync();

        var hekimler = await _db.Hekimler
            .OrderBy(h => h.Ad)
            .ThenBy(h => h.Soyad)
            .Select(h => new
            {
                h.Id,
                Metin = $"Dr. {h.Ad} {h.Soyad} ({h.UzmanlikAlani})"
            })
            .ToListAsync();

        ViewBag.Hastalar = new SelectList(hastalar, "Id", "Isim");
        ViewBag.Islemler = new SelectList(islemler, "Id", "Metin");
        ViewBag.Hekimler = new SelectList(hekimler, "Id", "Metin");
    }
}
