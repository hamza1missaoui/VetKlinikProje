using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models.Varliklar;

namespace VetKlinik.Controllers;

[Authorize]
public class HesabimController : Controller
{
    private readonly UserManager<UyeKullanici> _kullaniciYoneticisi;

    public HesabimController(UserManager<UyeKullanici> kullaniciYoneticisi)
    {
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    // Gereksinim 7: Kullanicinin kisisel MCP anahtarini goruntulemesi
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var kullanici = await _kullaniciYoneticisi.GetUserAsync(User);
        if (kullanici == null)
        {
            return NotFound();
        }

        return View(kullanici);
    }

    // Gereksinim 7: 64 karakterlik rastgele hex MCP anahtari uretme/yenileme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AnahtarYenile()
    {
        var kullanici = await _kullaniciYoneticisi.GetUserAsync(User);
        if (kullanici == null)
        {
            return NotFound();
        }

        kullanici.McpAnahtari = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        await _kullaniciYoneticisi.UpdateAsync(kullanici);

        TempData["Bildirim"] = "Yeni MCP anahtarınız oluşturuldu.";
        TempData["BildirimTipi"] = "success";
        return RedirectToAction(nameof(Index));
    }
}
