using Microsoft.EntityFrameworkCore;
using VetKlinik.ApiModelleri;
using VetKlinik.Veri;

namespace VetKlinik.Business;

public class HastaTakipYoneticisi
{
    private readonly VetKlinikDbContext _db;

    public HastaTakipYoneticisi(VetKlinikDbContext db)
    {
        _db = db;
    }

    public async Task<int?> HayvanIdBul(string sahipId, string hayvanIsmi)
    {
        if (string.IsNullOrWhiteSpace(hayvanIsmi))
        {
            return null;
        }

        var aranan = hayvanIsmi.Trim().ToLower();
        return await _db.HastaHayvanlar
            .Where(h => h.SahipId == sahipId && h.Isim.ToLower() == aranan)
            .Select(h => (int?)h.Id)
            .FirstOrDefaultAsync();
    }

    // Gereksinim 6: Yalnizca oturum acan uyenin hayvanlari icin gecmis ve yaklasan asi takvimi
    public async Task<List<HastaAsiTakvimiDto>> AsiTakvimiGetir(
        string sahipId,
        string? hayvanIsmi = null,
        int? hayvanId = null)
    {
        var sorgu = _db.HastaHayvanlar
            .Include(h => h.Asilar)
            .Where(h => h.SahipId == sahipId);

        if (hayvanId.HasValue)
        {
            sorgu = sorgu.Where(h => h.Id == hayvanId.Value);
        }

        if (!string.IsNullOrWhiteSpace(hayvanIsmi))
        {
            var aranan = hayvanIsmi.Trim().ToLower();
            sorgu = sorgu.Where(h => h.Isim.ToLower() == aranan);
        }

        var hastalar = await sorgu.OrderBy(h => h.Isim).ToListAsync();
        var bugun = DateOnly.FromDateTime(DateTime.Today);

        return hastalar.Select(h => new HastaAsiTakvimiDto
        {
            HastaId = h.Id,
            HastaIsim = h.Isim,
            Tur = h.Tur,
            GecmisAsilar = h.Asilar
                .Where(a => !a.TekrarTarihi.HasValue || a.TekrarTarihi.Value < bugun)
                .OrderByDescending(a => a.UygulamaTarihi)
                .Select(a => new AsiDto
                {
                    Id = a.Id,
                    AsiIsmi = a.AsiIsmi,
                    UygulamaTarihi = a.UygulamaTarihi,
                    TekrarTarihi = a.TekrarTarihi
                })
                .ToList(),
            YaklasanAsilar = h.Asilar
                .Where(a => a.TekrarTarihi.HasValue && a.TekrarTarihi.Value >= bugun)
                .OrderBy(a => a.TekrarTarihi)
                .Select(a => new AsiDto
                {
                    Id = a.Id,
                    AsiIsmi = a.AsiIsmi,
                    UygulamaTarihi = a.UygulamaTarihi,
                    TekrarTarihi = a.TekrarTarihi
                })
                .ToList()
        }).ToList();
    }
}
