using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol.Server;
using VetKlinik.Business;

namespace VetKlinik.McpServer;

[McpServerToolType]
public class VetKlinikAraclari
{
    private readonly RandevuYoneticisi _randevuYoneticisi;
    private readonly HastaTakipYoneticisi _hastaTakipYoneticisi;

    public VetKlinikAraclari(
        RandevuYoneticisi randevuYoneticisi,
        HastaTakipYoneticisi hastaTakipYoneticisi)
    {
        _randevuYoneticisi = randevuYoneticisi;
        _hastaTakipYoneticisi = hastaTakipYoneticisi;
    }

    // Gereksinim 7: MCP araci - secilen islem ve tarih icin musait hekim saatlerini getirir
    [McpServerTool(Name = "musait_hekimleri_getir")]
    [Description("Belirtilen işlem türü ve tarih için müsait veteriner hekimleri ve uygun randevu saatlerini listeler.")]
    public async Task<object> MusaitHekimleriGetir(
        ClaimsPrincipal user,
        [Description("İşlem türü kimlik numarası (Id).")] int islemId,
        [Description("Randevu tarihi (YYYY-AA-GG formatında, örn. 2026-12-20).")] string tarih)
    {
        if (!DateOnly.TryParse(tarih, out var seciliTarih))
        {
            return new { hata = "Geçersiz tarih formatı. YYYY-AA-GG formatını kullanınız." };
        }

        var slotlar = await _randevuYoneticisi.MusaitSlotlariBul(islemId, seciliTarih);
        return slotlar;
    }

    // Gereksinim 7: MCP araci - yalnizca kimligi dogrulanan uyenin hayvanlarina ait yaklasan asilari listeler
    [McpServerTool(Name = "yaklasan_asilari_listele")]
    [Description("Oturum açmış üyenin evcil hayvanlarına ait geçmiş ve yaklaşan aşı takvimini listeler.")]
    public async Task<object> YaklasanAsilariListele(
        ClaimsPrincipal user,
        [Description("İsteğe bağlı olarak tek bir evcil hayvanın ismi (örn. Zeytin).")] string? hayvanIsmi = null)
    {
        var sahipId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sahipId))
        {
            return new { hata = "Kullanıcı kimliği doğrulanamadı." };
        }

        var takvim = await _hastaTakipYoneticisi.AsiTakvimiGetir(sahipId, hayvanIsmi: hayvanIsmi);
        return takvim;
    }

    // Gereksinim 7: MCP araci - kimligi dogrulanan uyenin randevu gecmisini listeler
    [McpServerTool(Name = "randevu_gecmisim")]
    [Description("Oturum açmış üyenin randevu geçmişini isteğe bağlı durum filtresiyle listeler.")]
    public async Task<object> RandevuGecmisim(
        ClaimsPrincipal user,
        [Description("İsteğe bağlı durum filtresi: OnayBekliyor, Onayli, Reddedildi veya Tamamlandi.")] string? durum = null)
    {
        var sahipId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sahipId))
        {
            return new { hata = "Kullanıcı kimliği doğrulanamadı." };
        }

        var randevular = await _randevuYoneticisi.KullaniciRandevulariniGetir(sahipId, durum);
        return randevular;
    }

    // Gereksinim 7: MCP yazma araci - uyenin hayvani icin cakisma kontrollu yeni randevu kaydeder
    [McpServerTool(Name = "yeni_randevu_kaydet")]
    [Description("Oturum açmış üyenin belirtilen evcil hayvanı için çakışma kontrollü yeni bir randevu kaydı oluşturur.")]
    public async Task<object> YeniRandevuKaydet(
        ClaimsPrincipal user,
        [Description("Üyeye ait evcil hayvanın ismi (örn. Zeytin).")] string hayvanIsmi,
        [Description("İşlem türü kimlik numarası (Id).")] int islemId,
        [Description("Veteriner hekim kimlik numarası (Id).")] int hekimId,
        [Description("Randevu tarihi (YYYY-AA-GG formatında).")] string tarih,
        [Description("Başlangıç saati (SS:dd formatında, örn. 10:00).")] string saat)
    {
        var sahipId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sahipId))
        {
            return new { basarili = false, mesaj = "Kullanıcı kimliği doğrulanamadı." };
        }

        if (!DateOnly.TryParse(tarih, out var seciliTarih))
        {
            return new { basarili = false, mesaj = "Geçersiz tarih formatı. YYYY-AA-GG kullanınız." };
        }

        if (!TimeOnly.TryParse(saat, out var seciliSaat))
        {
            return new { basarili = false, mesaj = "Geçersiz saat formatı. SS:dd kullanınız." };
        }

        var hastaId = await _hastaTakipYoneticisi.HayvanIdBul(sahipId, hayvanIsmi);
        if (!hastaId.HasValue)
        {
            return new { basarili = false, mesaj = $"'{hayvanIsmi}' isminde size ait bir evcil hayvan bulunamadı." };
        }

        var sonuc = await _randevuYoneticisi.RandevuOlustur(
            sahipId,
            hastaId.Value,
            hekimId,
            islemId,
            seciliTarih,
            seciliSaat);

        return new
        {
            basarili = sonuc.Basarili,
            kayitId = sonuc.KayitId,
            mesaj = sonuc.Mesaj
        };
    }
}
