using Microsoft.EntityFrameworkCore;
using VetKlinik.ApiModelleri;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Business;

public class IstatistikYoneticisi
{
    private readonly VetKlinikDbContext _db;

    public IstatistikYoneticisi(VetKlinikDbContext db)
    {
        _db = db;
    }

    // Gereksinim 6: Onayli ve tamamlanan randevularin islem turune gore LINQ GroupBy gelir ozeti
    public async Task<List<GelirOzetiDto>> GelirOzetiGetir(DateOnly? baslangic, DateOnly? bitis)
    {
        var sorgu = _db.RandevuKayitlari
            .Include(r => r.IslemTuru)
            .Where(r => r.Durum == RandevuOnayDurumu.Onayli || r.Durum == RandevuOnayDurumu.Tamamlandi);

        if (baslangic.HasValue)
        {
            sorgu = sorgu.Where(r => r.Tarih >= baslangic.Value);
        }

        if (bitis.HasValue)
        {
            sorgu = sorgu.Where(r => r.Tarih <= bitis.Value);
        }

        // SQLite decimal Sum kisiti nedeniyle filtrelenmis kayitlari bellege alip grupla
        var kayitlar = await sorgu.ToListAsync();

        return kayitlar
            .GroupBy(r => r.IslemTuru?.Baslik ?? "Diğer")
            .Select(g => new GelirOzetiDto
            {
                IslemBaslik = g.Key,
                RandevuSayisi = g.Count(),
                ToplamGelir = g.Sum(r => r.ToplamUcret)
            })
            .OrderByDescending(x => x.ToplamGelir)
            .ToList();
    }
}
