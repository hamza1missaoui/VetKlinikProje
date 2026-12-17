using Microsoft.EntityFrameworkCore;
using VetKlinik.ApiModelleri;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.Business;

public class RandevuYoneticisi
{
    private readonly VetKlinikDbContext _db;

    public RandevuYoneticisi(VetKlinikDbContext db)
    {
        _db = db;
    }

    // Gereksinim 4: Islem suresi, klinik mesaisi ve cakismalara gore 15 dakikalik musait slot hesabi
    public async Task<List<HekimMusaitlikDto>> MusaitSlotlariBul(int islemTuruId, DateOnly tarih)
    {
        var sonuc = new List<HekimMusaitlikDto>();
        var islem = await _db.IslemTurleri.FindAsync(islemTuruId);
        var klinik = await _db.KlinikBilgileri.FirstOrDefaultAsync();
        if (islem == null || klinik == null)
        {
            return sonuc;
        }

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        if (tarih < bugun)
        {
            return sonuc;
        }

        var simdi = TimeOnly.FromDateTime(DateTime.Now);
        var gun = tarih.DayOfWeek;

        var hekimler = await _db.Hekimler
            .Include(h => h.Takvimler)
            .Where(h => h.IslemBaglantilari.Any(hi => hi.IslemTuruId == islemTuruId))
            .OrderBy(h => h.Ad)
            .ThenBy(h => h.Soyad)
            .ToListAsync();

        var hekimIdleri = hekimler.Select(h => h.Id).ToList();
        var mevcutRandevular = await _db.RandevuKayitlari
            .Where(r => hekimIdleri.Contains(r.HekimId)
                && r.Tarih == tarih
                && r.Durum != RandevuOnayDurumu.Reddedildi)
            .ToListAsync();

        var islemSuresi = TimeSpan.FromMinutes(islem.SureDk);
        var klinikBaslangic = klinik.MesaiBaslangic.ToTimeSpan();
        var klinikBitis = klinik.MesaiBitis.ToTimeSpan();

        foreach (var hekim in hekimler)
        {
            var gunTakvimleri = hekim.Takvimler
                .Where(t => t.HaftaninGunu == gun)
                .OrderBy(t => t.BaslangicSaati)
                .ToList();

            if (!gunTakvimleri.Any())
            {
                continue;
            }

            var hekimRandevulari = mevcutRandevular
                .Where(r => r.HekimId == hekim.Id)
                .ToList();

            var uygunSaatler = new List<string>();

            foreach (var takvim in gunTakvimleri)
            {
                var aralikBaslangic = takvim.BaslangicSaati.ToTimeSpan();
                var aralikBitis = takvim.BitisSaati.ToTimeSpan();

                for (var t = aralikBaslangic; t + islemSuresi <= aralikBitis; t = t.Add(TimeSpan.FromMinutes(15)))
                {
                    var bitisSpan = t + islemSuresi;
                    if (t < klinikBaslangic || bitisSpan > klinikBitis)
                    {
                        continue;
                    }

                    var slotBaslangic = TimeOnly.FromTimeSpan(t);
                    var slotBitis = TimeOnly.FromTimeSpan(bitisSpan);

                    if (tarih == bugun && slotBaslangic <= simdi)
                    {
                        continue;
                    }

                    var cakismaVarMi = hekimRandevulari.Any(m =>
                        m.BaslangicSaati < slotBitis && slotBaslangic < m.BitisSaati);

                    if (!cakismaVarMi)
                    {
                        uygunSaatler.Add(slotBaslangic.ToString("HH:mm"));
                    }
                }
            }

            if (uygunSaatler.Any())
            {
                sonuc.Add(new HekimMusaitlikDto
                {
                    HekimId = hekim.Id,
                    HekimTamAd = $"Dr. {hekim.Ad} {hekim.Soyad}",
                    UzmanlikAlani = hekim.UzmanlikAlani,
                    UygunSaatler = uygunSaatler
                });
            }
        }

        return sonuc;
    }

    public async Task<List<RandevuOzetDto>> KullaniciRandevulariniGetir(string sahipId, string? durum = null)
    {
        var sorgu = _db.RandevuKayitlari
            .Include(r => r.HastaHayvan)
            .Include(r => r.Hekim)
            .Include(r => r.IslemTuru)
            .Where(r => r.HastaHayvan != null && r.HastaHayvan.SahipId == sahipId);

        if (!string.IsNullOrWhiteSpace(durum) &&
            Enum.TryParse<RandevuOnayDurumu>(durum.Trim(), ignoreCase: true, out var seciliDurum))
        {
            sorgu = sorgu.Where(r => r.Durum == seciliDurum);
        }

        var kayitlar = await sorgu
            .OrderByDescending(r => r.Tarih)
            .ThenByDescending(r => r.BaslangicSaati)
            .ToListAsync();

        return kayitlar.Select(r => new RandevuOzetDto
        {
            Id = r.Id,
            Tarih = r.Tarih.ToString("yyyy-MM-dd"),
            BaslangicSaati = r.BaslangicSaati.ToString("HH:mm"),
            BitisSaati = r.BitisSaati.ToString("HH:mm"),
            HastaIsim = r.HastaHayvan?.Isim ?? "",
            HekimTamAd = r.Hekim != null ? $"Dr. {r.Hekim.Ad} {r.Hekim.Soyad}" : "",
            IslemBaslik = r.IslemTuru?.Baslik ?? "",
            ToplamUcret = r.ToplamUcret,
            Durum = r.Durum.ToString(),
            HekimNotu = r.HekimNotu
        }).ToList();
    }

    // Gereksinim 4: Hizmet suresi dahil cakisma kontrolu ile yeni randevu olusturma
    public async Task<KayitSonucu> RandevuOlustur(
        string sahipId,
        int hastaId,
        int hekimId,
        int islemId,
        DateOnly tarih,
        TimeOnly baslangic)
    {
        var dogrulama = await RandevuKurallariniKontrolEtAsync(
            sahipId, hastaId, hekimId, islemId, tarih, baslangic, haricRandevuId: null);

        if (!dogrulama.Basarili)
        {
            return new KayitSonucu { Basarili = false, Mesaj = dogrulama.Mesaj };
        }

        var islem = dogrulama.Islem!;
        var randevu = new RandevuKaydi
        {
            HastaHayvanId = hastaId,
            HekimId = hekimId,
            IslemTuruId = islemId,
            Tarih = tarih,
            BaslangicSaati = baslangic,
            BitisSaati = baslangic.AddMinutes(islem.SureDk),
            SureDk = islem.SureDk,
            ToplamUcret = islem.Fiyat,
            Durum = RandevuOnayDurumu.OnayBekliyor
        };

        _db.RandevuKayitlari.Add(randevu);
        await _db.SaveChangesAsync();

        return new KayitSonucu
        {
            Basarili = true,
            Mesaj = "Randevunuz oluşturuldu ve onay bekliyor.",
            KayitId = randevu.Id
        };
    }

    // Gereksinim 4: Onay bekleyen randevunun cakisma kontrolu ile guncellenmesi
    public async Task<KayitSonucu> RandevuGuncelle(
        int randevuId,
        string sahipId,
        int hastaId,
        int hekimId,
        int islemId,
        DateOnly tarih,
        TimeOnly baslangic)
    {
        var randevu = await _db.RandevuKayitlari
            .Include(r => r.HastaHayvan)
            .FirstOrDefaultAsync(r => r.Id == randevuId && r.HastaHayvan!.SahipId == sahipId);

        if (randevu == null)
        {
            return new KayitSonucu { Basarili = false, Mesaj = "Randevu kaydı bulunamadı." };
        }

        if (randevu.Durum != RandevuOnayDurumu.OnayBekliyor)
        {
            return new KayitSonucu { Basarili = false, Mesaj = "Yalnızca onay bekleyen randevular düzenlenebilir." };
        }

        var dogrulama = await RandevuKurallariniKontrolEtAsync(
            sahipId, hastaId, hekimId, islemId, tarih, baslangic, haricRandevuId: randevuId);

        if (!dogrulama.Basarili)
        {
            return new KayitSonucu { Basarili = false, Mesaj = dogrulama.Mesaj };
        }

        var islem = dogrulama.Islem!;
        randevu.HastaHayvanId = hastaId;
        randevu.HekimId = hekimId;
        randevu.IslemTuruId = islemId;
        randevu.Tarih = tarih;
        randevu.BaslangicSaati = baslangic;
        randevu.BitisSaati = baslangic.AddMinutes(islem.SureDk);
        randevu.SureDk = islem.SureDk;
        randevu.ToplamUcret = islem.Fiyat;

        await _db.SaveChangesAsync();

        return new KayitSonucu
        {
            Basarili = true,
            Mesaj = "Randevu bilgileri güncellendi.",
            KayitId = randevu.Id
        };
    }

    public async Task<KayitSonucu> RandevuIptalEt(int randevuId, string sahipId)
    {
        var randevu = await _db.RandevuKayitlari
            .Include(r => r.HastaHayvan)
            .FirstOrDefaultAsync(r => r.Id == randevuId && r.HastaHayvan!.SahipId == sahipId);

        if (randevu == null)
        {
            return new KayitSonucu { Basarili = false, Mesaj = "Randevu kaydı bulunamadı." };
        }

        if (randevu.Durum != RandevuOnayDurumu.OnayBekliyor)
        {
            return new KayitSonucu { Basarili = false, Mesaj = "Yalnızca onay bekleyen randevular iptal edilebilir." };
        }

        _db.RandevuKayitlari.Remove(randevu);
        await _db.SaveChangesAsync();

        return new KayitSonucu { Basarili = true, Mesaj = "Randevu iptal edildi." };
    }

    // Gereksinim 5: Admin ve Veteriner icin randevu durum gecis kurallari
    public async Task<KayitSonucu> DurumDegistir(
        int randevuId,
        RandevuOnayDurumu yeniDurum,
        string kullaniciId,
        bool adminMi)
    {
        var randevu = await _db.RandevuKayitlari
            .Include(r => r.Hekim)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu == null)
        {
            return new KayitSonucu { Basarili = false, Mesaj = "Randevu kaydı bulunamadı." };
        }

        if (!adminMi)
        {
            if (randevu.Hekim == null || randevu.Hekim.HesapId != kullaniciId)
            {
                return new KayitSonucu { Basarili = false, Mesaj = "Bu randevuyu güncelleme yetkiniz yok." };
            }

            var gecerliGecis =
                (randevu.Durum == RandevuOnayDurumu.OnayBekliyor &&
                 (yeniDurum == RandevuOnayDurumu.Onayli || yeniDurum == RandevuOnayDurumu.Reddedildi)) ||
                (randevu.Durum == RandevuOnayDurumu.Onayli &&
                 yeniDurum == RandevuOnayDurumu.Tamamlandi);

            if (!gecerliGecis)
            {
                return new KayitSonucu { Basarili = false, Mesaj = "Geçersiz randevu durum geçişi." };
            }
        }

        randevu.Durum = yeniDurum;
        await _db.SaveChangesAsync();

        return new KayitSonucu
        {
            Basarili = true,
            Mesaj = "Randevu durumu güncellendi.",
            KayitId = randevu.Id
        };
    }

    // Gereksinim 5: Tamamlanan randevuya hekim muayene notu ekleme
    public async Task<KayitSonucu> HekimNotuEkle(int randevuId, string notMetni, string kullaniciId)
    {
        var randevu = await _db.RandevuKayitlari
            .Include(r => r.Hekim)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu == null)
        {
            return new KayitSonucu { Basarili = false, Mesaj = "Randevu kaydı bulunamadı." };
        }

        if (randevu.Hekim == null || randevu.Hekim.HesapId != kullaniciId)
        {
            return new KayitSonucu { Basarili = false, Mesaj = "Yalnızca kendi randevularınıza not ekleyebilirsiniz." };
        }

        if (randevu.Durum != RandevuOnayDurumu.Tamamlandi)
        {
            return new KayitSonucu { Basarili = false, Mesaj = "Hekim notu yalnızca tamamlanan randevulara eklenebilir." };
        }

        randevu.HekimNotu = notMetni.Trim();
        await _db.SaveChangesAsync();

        return new KayitSonucu
        {
            Basarili = true,
            Mesaj = "Hekim notu kaydedildi.",
            KayitId = randevu.Id
        };
    }

    private async Task<(bool Basarili, string? Mesaj, IslemTuru? Islem)> RandevuKurallariniKontrolEtAsync(
        string sahipId,
        int hastaId,
        int hekimId,
        int islemId,
        DateOnly tarih,
        TimeOnly baslangic,
        int? haricRandevuId)
    {
        var hastaVarMi = await _db.HastaHayvanlar
            .AnyAsync(h => h.Id == hastaId && h.SahipId == sahipId);
        if (!hastaVarMi)
        {
            return (false, "Seçilen evcil hayvan bulunamadı veya size ait değil.", null);
        }

        var islem = await _db.IslemTurleri.FindAsync(islemId);
        if (islem == null)
        {
            return (false, "Seçilen işlem türü bulunamadı.", null);
        }

        var hekimIslemiVarMi = await _db.HekimIslemleri
            .AnyAsync(hi => hi.HekimId == hekimId && hi.IslemTuruId == islemId);
        if (!hekimIslemiVarMi)
        {
            return (false, "Seçilen hekim bu işlemi yapmamaktadır.", null);
        }

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var simdi = TimeOnly.FromDateTime(DateTime.Now);
        if (tarih < bugun || (tarih == bugun && baslangic <= simdi))
        {
            return (false, "Geçmiş bir tarih veya saate randevu alınamaz.", null);
        }

        var baslangicSpan = baslangic.ToTimeSpan();
        var bitisSpan = baslangicSpan + TimeSpan.FromMinutes(islem.SureDk);
        if (bitisSpan >= TimeSpan.FromDays(1))
        {
            return (false, "Randevu bitiş saati gün sonunu aşamaz.", null);
        }

        var bitis = TimeOnly.FromTimeSpan(bitisSpan);

        var klinik = await _db.KlinikBilgileri.FirstOrDefaultAsync();
        if (klinik == null || baslangic < klinik.MesaiBaslangic || bitis > klinik.MesaiBitis)
        {
            return (false, "Seçilen saat klinik mesai saatleri dışında kalıyor.", null);
        }

        var hekimMusaitMi = await _db.CalismaTakvimleri.AnyAsync(t =>
            t.HekimId == hekimId &&
            t.HaftaninGunu == tarih.DayOfWeek &&
            t.BaslangicSaati <= baslangic &&
            t.BitisSaati >= bitis);

        if (!hekimMusaitMi)
        {
            return (false, "Seçilen hekim bu gün ve saat aralığında çalışmamaktadır.", null);
        }

        var cakismaVarMi = await _db.RandevuKayitlari.AnyAsync(r =>
            r.HekimId == hekimId &&
            r.Tarih == tarih &&
            r.Durum != RandevuOnayDurumu.Reddedildi &&
            (!haricRandevuId.HasValue || r.Id != haricRandevuId.Value) &&
            r.BaslangicSaati < bitis &&
            baslangic < r.BitisSaati);

        if (cakismaVarMi)
        {
            return (false, "Seçilen hekimin bu saat aralığında başka bir randevusu bulunmaktadır.", null);
        }

        return (true, null, islem);
    }
}
