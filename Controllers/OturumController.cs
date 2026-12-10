using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models.Formlar;
using VetKlinik.Models.Varliklar;

namespace VetKlinik.Controllers;

public class OturumController : Controller
{
    private readonly UserManager<UyeKullanici> _kullaniciYoneticisi;
    private readonly SignInManager<UyeKullanici> _oturumYoneticisi;

    public OturumController(
        UserManager<UyeKullanici> kullaniciYoneticisi,
        SignInManager<UyeKullanici> oturumYoneticisi)
    {
        _kullaniciYoneticisi = kullaniciYoneticisi;
        _oturumYoneticisi = oturumYoneticisi;
    }

    [HttpGet]
    public IActionResult UyeOl()
    {
        return View(new UyeOlFormu());
    }

    // Gereksinim 2: Yeni uye kaydi ve Uye rolu atamasi
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UyeOl(UyeOlFormu form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var yeniKullanici = new UyeKullanici
        {
            UserName = form.Eposta,
            Email = form.Eposta,
            TamAd = form.TamAd
        };

        var sonuc = await _kullaniciYoneticisi.CreateAsync(yeniKullanici, form.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError("", hata.Description);
            }
            return View(form);
        }

        await _kullaniciYoneticisi.AddToRoleAsync(yeniKullanici, "Uye");
        await _oturumYoneticisi.SignInAsync(yeniKullanici, isPersistent: false);

        TempData["Bildirim"] = "Üyeliğiniz başarıyla oluşturuldu.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction("Index", "AnaSayfa");
    }

    [HttpGet]
    public IActionResult GirisYap(string? returnUrl = null)
    {
        return View(new GirisFormu { DonusAdresi = returnUrl });
    }

    // Gereksinim 2: Kullanici girisi
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GirisYap(GirisFormu form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var sonuc = await _oturumYoneticisi.PasswordSignInAsync(
            form.Eposta,
            form.Sifre,
            form.BeniHatirla,
            lockoutOnFailure: false);

        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError("", "E-posta adresi veya şifre hatalı.");
            return View(form);
        }

        TempData["Bildirim"] = "Oturum açıldı.";
        TempData["BildirimTipi"] = "success";

        if (!string.IsNullOrWhiteSpace(form.DonusAdresi) && Url.IsLocalUrl(form.DonusAdresi))
        {
            return Redirect(form.DonusAdresi);
        }

        return RedirectToAction("Index", "AnaSayfa");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CikisYap()
    {
        await _oturumYoneticisi.SignOutAsync();
        TempData["Bildirim"] = "Oturum kapatıldı.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction("Index", "AnaSayfa");
    }

    [HttpGet]
    public IActionResult Yetkisiz()
    {
        return View();
    }
}
