using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.ViewComponents;

// Gereksinim 5: Admin ve Veteriner yan menusunde bekleyen randevu sayaci
public class GunlukOzetViewComponent : ViewComponent
{
    private readonly VetKlinikDbContext _db;

    public GunlukOzetViewComponent(VetKlinikDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var sorgu = _db.RandevuKayitlari
            .Where(r => r.Durum == RandevuOnayDurumu.OnayBekliyor);

        if (!UserClaimsPrincipal.IsInRole("Admin"))
        {
            var kullaniciId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            sorgu = sorgu.Where(r => r.Hekim != null && r.Hekim.HesapId == kullaniciId);
        }

        var bekleyenSayisi = await sorgu.CountAsync();
        return View(bekleyenSayisi);
    }
}
