using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Formlar;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Controllers;

[Authorize(Roles = "Admin")]
public class HekimController : Controller
{
    private readonly VetKlinikDbContext _db;
    private readonly UserManager<UyeKullanici> _kullaniciYoneticisi;

    public HekimController(VetKlinikDbContext db, UserManager<UyeKullanici> kullaniciYoneticisi)
    {
        _db = db;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    // Gereksinim 3: Veteriner hekim listesi
    public async Task<IActionResult> Index()
    {
        var hekimler = await _db.Hekimler
            .Include(h => h.Hesap)
            .Include(h => h.IslemBaglantilari)
                .ThenInclude(hi => hi.IslemTuru)
            .Include(h => h.Takvimler)
            .OrderBy(h => h.Ad)
            .ThenBy(h => h.Soyad)
            .ToListAsync();

        return View(hekimler);
    }

    [HttpGet]
    public async Task<IActionResult> Yeni()
    {
        ViewBag.Islemler = await _db.IslemTurleri.OrderBy(i => i.Baslik).ToListAsync();
        return View(new HekimYeniFormu());
    }

    // Gereksinim 3: Yeni hekim olusturma, Veteriner rolu ve hizmet eslestirme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Yeni(HekimYeniFormu form)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Islemler = await _db.IslemTurleri.OrderBy(i => i.Baslik).ToListAsync();
            return View(form);
        }

        var ad = form.Ad.Trim();
        var soyad = form.Soyad.Trim();
        var eposta = form.Eposta.Trim();

        var yeniHesap = new UyeKullanici
        {
            UserName = eposta,
            Email = eposta,
            TamAd = $"Dr. {ad} {soyad}",
            EmailConfirmed = true
        };

        var hesapSonuc = await _kullaniciYoneticisi.CreateAsync(yeniHesap, form.Sifre);
        if (!hesapSonuc.Succeeded)
        {
            foreach (var hata in hesapSonuc.Errors)
            {
                ModelState.AddModelError("", hata.Description);
            }
            ViewBag.Islemler = await _db.IslemTurleri.OrderBy(i => i.Baslik).ToListAsync();
            return View(form);
        }

        await _kullaniciYoneticisi.AddToRoleAsync(yeniHesap, "Veteriner");

        var hekim = new Hekim
        {
            Ad = ad,
            Soyad = soyad,
            UzmanlikAlani = form.UzmanlikAlani.Trim(),
            HesapId = yeniHesap.Id
        };

        foreach (var islemId in form.SeciliIslemIdleri.Distinct())
        {
            hekim.IslemBaglantilari.Add(new HekimIslem { IslemTuruId = islemId });
        }

        _db.Hekimler.Add(hekim);
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"Dr. {hekim.Ad} {hekim.Soyad} eklendi. Çalışma takvimini aşağıdan tanımlayabilirsiniz.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Duzenle), new { id = hekim.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hekim = await _db.Hekimler
            .Include(h => h.Hesap)
            .Include(h => h.IslemBaglantilari)
            .Include(h => h.Takvimler)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hekim == null)
        {
            return NotFound();
        }

        await DuzenleYardimciVerileriniDoldurAsync(hekim);

        var form = new HekimDuzenleFormu
        {
            Id = hekim.Id,
            Ad = hekim.Ad,
            Soyad = hekim.Soyad,
            UzmanlikAlani = hekim.UzmanlikAlani,
            Eposta = hekim.Hesap?.Email ?? "",
            SeciliIslemIdleri = hekim.IslemBaglantilari.Select(x => x.IslemTuruId).ToList()
        };

        return View(form);
    }

    // Gereksinim 3: Hekim bilgileri ve yapabildigi islemleri guncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, HekimDuzenleFormu form)
    {
        var hekim = await _db.Hekimler
            .Include(h => h.Hesap)
            .Include(h => h.IslemBaglantilari)
            .Include(h => h.Takvimler)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hekim == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            form.Id = hekim.Id;
            form.Eposta = hekim.Hesap?.Email ?? "";
            await DuzenleYardimciVerileriniDoldurAsync(hekim);
            return View(form);
        }

        hekim.Ad = form.Ad.Trim();
        hekim.Soyad = form.Soyad.Trim();
        hekim.UzmanlikAlani = form.UzmanlikAlani.Trim();

        if (hekim.Hesap != null)
        {
            hekim.Hesap.TamAd = $"Dr. {hekim.Ad} {hekim.Soyad}";
        }

        var seciliSet = form.SeciliIslemIdleri.Distinct().ToHashSet();
        var silinecekler = hekim.IslemBaglantilari
            .Where(x => !seciliSet.Contains(x.IslemTuruId))
            .ToList();
        _db.HekimIslemleri.RemoveRange(silinecekler);

        var mevcutSet = hekim.IslemBaglantilari.Select(x => x.IslemTuruId).ToHashSet();
        foreach (var islemId in seciliSet.Where(x => !mevcutSet.Contains(x)))
        {
            hekim.IslemBaglantilari.Add(new HekimIslem { IslemTuruId = islemId });
        }

        await _db.SaveChangesAsync();

        TempData["Bildirim"] = $"Dr. {hekim.Ad} {hekim.Soyad} bilgileri güncellendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Duzenle), new { id = hekim.Id });
    }

    // Gereksinim 3: Hekim haftalik calisma takvimine saat araligi ekleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TakvimEkle(CalismaTakvimiFormu form)
    {
        var hekim = await _db.Hekimler
            .Include(h => h.Takvimler)
            .FirstOrDefaultAsync(h => h.Id == form.HekimId);

        if (hekim == null)
        {
            return NotFound();
        }

        if (form.BitisSaati <= form.BaslangicSaati)
        {
            TempData["Bildirim"] = "Bitiş saati, başlangıç saatinden sonra olmalıdır.";
            TempData["BildirimTipi"] = "danger";
            return RedirectToAction(nameof(Duzenle), new { id = form.HekimId });
        }

        var klinik = await _db.KlinikBilgileri.FirstOrDefaultAsync();
        if (klinik != null && (form.BaslangicSaati < klinik.MesaiBaslangic || form.BitisSaati > klinik.MesaiBitis))
        {
            TempData["Bildirim"] = $"Çalışma saatleri klinik mesaisi ({klinik.MesaiBaslangic:HH:mm} - {klinik.MesaiBitis:HH:mm}) içinde olmalıdır.";
            TempData["BildirimTipi"] = "danger";
            return RedirectToAction(nameof(Duzenle), new { id = form.HekimId });
        }

        // Ayni gunde cakisan calisma araligi eklenmesini engelle
        var cakismaVarMi = hekim.Takvimler.Any(t =>
            t.HaftaninGunu == form.HaftaninGunu &&
            t.BaslangicSaati < form.BitisSaati &&
            form.BaslangicSaati < t.BitisSaati);

        if (cakismaVarMi)
        {
            TempData["Bildirim"] = "Bu gün için girilen saat aralığı mevcut bir çalışma aralığıyla çakışıyor.";
            TempData["BildirimTipi"] = "danger";
            return RedirectToAction(nameof(Duzenle), new { id = form.HekimId });
        }

        _db.CalismaTakvimleri.Add(new CalismaTakvimi
        {
            HekimId = form.HekimId,
            HaftaninGunu = form.HaftaninGunu,
            BaslangicSaati = form.BaslangicSaati,
            BitisSaati = form.BitisSaati
        });
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = "Çalışma takvimi eklendi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Duzenle), new { id = form.HekimId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TakvimSil(int id)
    {
        var takvim = await _db.CalismaTakvimleri.FindAsync(id);
        if (takvim == null)
        {
            return NotFound();
        }

        var hekimId = takvim.HekimId;
        _db.CalismaTakvimleri.Remove(takvim);
        await _db.SaveChangesAsync();

        TempData["Bildirim"] = "Çalışma saati silindi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Duzenle), new { id = hekimId });
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var hekim = await _db.Hekimler
            .Include(h => h.Hesap)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hekim == null)
        {
            return NotFound();
        }

        return View(hekim);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var hekim = await _db.Hekimler
            .Include(h => h.Hesap)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hekim == null)
        {
            return NotFound();
        }

        // Randevusu bulunan hekimin silinmesini engelle
        var randevusuVarMi = await _db.RandevuKayitlari.AnyAsync(r => r.HekimId == id);
        if (randevusuVarMi)
        {
            TempData["Bildirim"] = "Bu hekime ait randevu kaydı bulunduğu için silinemez.";
            TempData["BildirimTipi"] = "danger";
            return RedirectToAction(nameof(Index));
        }

        var hesap = hekim.Hesap;
        var tamAd = $"Dr. {hekim.Ad} {hekim.Soyad}";

        _db.Hekimler.Remove(hekim);
        await _db.SaveChangesAsync();

        if (hesap != null)
        {
            await _kullaniciYoneticisi.DeleteAsync(hesap);
        }

        TempData["Bildirim"] = $"{tamAd} kaydı silindi.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Index));
    }

    private async Task DuzenleYardimciVerileriniDoldurAsync(Hekim hekim)
    {
        ViewBag.Islemler = await _db.IslemTurleri.OrderBy(i => i.Baslik).ToListAsync();
        // Pazartesi=1 .. Pazar=7 sirasinda listele
        ViewBag.Takvimler = hekim.Takvimler
            .OrderBy(t => t.HaftaninGunu == DayOfWeek.Sunday ? 7 : (int)t.HaftaninGunu)
            .ThenBy(t => t.BaslangicSaati)
            .ToList();
    }
}
