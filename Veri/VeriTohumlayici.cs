using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Varliklar;

namespace VetKlinik.Veri;

public static class VeriTohumlayici
{
    // Gereksinim 1: Klinik bilgisi ve temel hizmet turleri icin baslangic verileri
    public static async Task BaslangicVerileriniEkleAsync(IServiceProvider hizmetler)
    {
        using var kapsam = hizmetler.CreateScope();
        var db = kapsam.ServiceProvider.GetRequiredService<VetKlinikDbContext>();

        await db.Database.MigrateAsync();

        if (!await db.KlinikBilgileri.AnyAsync())
        {
            db.KlinikBilgileri.Add(new KlinikBilgisi
            {
                KlinikAdi = "VetKlinik Veteriner Polikliniği",
                Telefon = "0264 555 01 02",
                Adres = "Serdivan, Sakarya",
                MesaiBaslangic = new TimeOnly(8, 30),
                MesaiBitis = new TimeOnly(19, 0)
            });
            await db.SaveChangesAsync();
        }

        if (!await db.IslemTurleri.AnyAsync())
        {
            db.IslemTurleri.AddRange(
                new IslemTuru { Baslik = "Genel Kontrol", SureDk = 20, Fiyat = 450m },
                new IslemTuru { Baslik = "Karma Aşı", SureDk = 15, Fiyat = 350m },
                new IslemTuru { Baslik = "Kısırlaştırma", SureDk = 90, Fiyat = 3200m },
                new IslemTuru { Baslik = "Diş Taşı Temizliği", SureDk = 45, Fiyat = 1400m },
                new IslemTuru { Baslik = "Tırnak ve Tüy Bakımı", SureDk = 30, Fiyat = 500m }
            );
            await db.SaveChangesAsync();
        }
    }
}
