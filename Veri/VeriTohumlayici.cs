using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Varliklar;

namespace VetKlinik.Veri;

public static class VeriTohumlayici
{
    private const string AdminEmail = "OGRENCINUMARASI@sakarya.edu.tr";

    // Gereksinim 2: Rol, admin, veteriner, uye, klinik ve ornek kayitlarin baslangic tohumlamasi
    public static async Task BaslangicVerileriniEkleAsync(IServiceProvider hizmetler)
    {
        using var kapsam = hizmetler.CreateScope();
        var db = kapsam.ServiceProvider.GetRequiredService<VetKlinikDbContext>();
        var rolYoneticisi = kapsam.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var kullaniciYoneticisi = kapsam.ServiceProvider.GetRequiredService<UserManager<UyeKullanici>>();

        await db.Database.MigrateAsync();

        string[] roller = { "Admin", "Veteriner", "Uye" };
        foreach (var rol in roller)
        {
            if (!await rolYoneticisi.RoleExistsAsync(rol))
            {
                await rolYoneticisi.CreateAsync(new IdentityRole(rol));
            }
        }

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

        await KullaniciOlusturVeyaGetirAsync(kullaniciYoneticisi, AdminEmail, "Sistem Yöneticisi", "sau", "Admin");

        var hekim1Hesap = await KullaniciOlusturVeyaGetirAsync(
            kullaniciYoneticisi, "hekim1@vetklinik.local", "Dr. Ahmet Yılmaz", "sau", "Veteriner");
        var hekim2Hesap = await KullaniciOlusturVeyaGetirAsync(
            kullaniciYoneticisi, "hekim2@vetklinik.local", "Dr. Zeynep Kaya", "sau", "Veteriner");
        var uyeHesap = await KullaniciOlusturVeyaGetirAsync(
            kullaniciYoneticisi, "uye@vetklinik.local", "Demo Üye", "sau", "Uye");

        var tumIslemler = await db.IslemTurleri.ToListAsync();
        DayOfWeek[] haftaIci =
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday
        };

        if (hekim1Hesap != null && !await db.Hekimler.AnyAsync(h => h.HesapId == hekim1Hesap.Id))
        {
            var hekim1 = new Hekim
            {
                Ad = "Ahmet",
                Soyad = "Yılmaz",
                UzmanlikAlani = "Küçük hayvan, Cerrahi",
                HesapId = hekim1Hesap.Id
            };
            foreach (var islem in tumIslemler)
            {
                hekim1.IslemBaglantilari.Add(new HekimIslem { IslemTuruId = islem.Id });
            }
            foreach (var gun in haftaIci)
            {
                hekim1.Takvimler.Add(new CalismaTakvimi
                {
                    HaftaninGunu = gun,
                    BaslangicSaati = new TimeOnly(9, 0),
                    BitisSaati = new TimeOnly(17, 0)
                });
            }
            db.Hekimler.Add(hekim1);
            await db.SaveChangesAsync();
        }

        if (hekim2Hesap != null && !await db.Hekimler.AnyAsync(h => h.HesapId == hekim2Hesap.Id))
        {
            var hekim2 = new Hekim
            {
                Ad = "Zeynep",
                Soyad = "Kaya",
                UzmanlikAlani = "Egzotik hayvan, Dermatoloji",
                HesapId = hekim2Hesap.Id
            };
            string[] hekim2IslemAdlari = { "Genel Kontrol", "Karma Aşı", "Tırnak ve Tüy Bakımı" };
            foreach (var islem in tumIslemler.Where(i => hekim2IslemAdlari.Contains(i.Baslik)))
            {
                hekim2.IslemBaglantilari.Add(new HekimIslem { IslemTuruId = islem.Id });
            }
            foreach (var gun in haftaIci)
            {
                hekim2.Takvimler.Add(new CalismaTakvimi
                {
                    HaftaninGunu = gun,
                    BaslangicSaati = new TimeOnly(10, 0),
                    BitisSaati = new TimeOnly(18, 0)
                });
            }
            db.Hekimler.Add(hekim2);
            await db.SaveChangesAsync();
        }

        if (uyeHesap != null && !await db.HastaHayvanlar.AnyAsync(h => h.SahipId == uyeHesap.Id))
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);

            var zeytin = new HastaHayvan
            {
                Isim = "Zeytin",
                Tur = "Kedi",
                Cins = "Tekir",
                DogumTarihi = bugun.AddYears(-2),
                AgirlikKg = 4.2m,
                SahipId = uyeHesap.Id,
                Asilar = new List<AsiGecmisi>
                {
                    new AsiGecmisi
                    {
                        AsiIsmi = "Kuduz Aşısı",
                        UygulamaTarihi = bugun.AddMonths(-8),
                        TekrarTarihi = null
                    },
                    new AsiGecmisi
                    {
                        AsiIsmi = "Karma Aşı",
                        UygulamaTarihi = bugun.AddMonths(-11),
                        TekrarTarihi = bugun.AddDays(20)
                    }
                }
            };

            var karabas = new HastaHayvan
            {
                Isim = "Karabaş",
                Tur = "Köpek",
                Cins = "Golden Retriever",
                DogumTarihi = bugun.AddYears(-3),
                AgirlikKg = 26.5m,
                SahipId = uyeHesap.Id,
                Asilar = new List<AsiGecmisi>
                {
                    new AsiGecmisi
                    {
                        AsiIsmi = "İç-Dış Parazit",
                        UygulamaTarihi = bugun.AddMonths(-2),
                        TekrarTarihi = bugun.AddDays(30)
                    }
                }
            };

            db.HastaHayvanlar.AddRange(zeytin, karabas);
            await db.SaveChangesAsync();
        }
    }

    private static async Task<UyeKullanici?> KullaniciOlusturVeyaGetirAsync(
        UserManager<UyeKullanici> kullaniciYoneticisi,
        string eposta,
        string tamAd,
        string sifre,
        string rol)
    {
        var kullanici = await kullaniciYoneticisi.FindByEmailAsync(eposta);
        if (kullanici == null)
        {
            kullanici = new UyeKullanici
            {
                UserName = eposta,
                Email = eposta,
                TamAd = tamAd,
                EmailConfirmed = true
            };
            var sonuc = await kullaniciYoneticisi.CreateAsync(kullanici, sifre);
            if (!sonuc.Succeeded)
            {
                return null;
            }
        }

        if (!await kullaniciYoneticisi.IsInRoleAsync(kullanici, rol))
        {
            await kullaniciYoneticisi.AddToRoleAsync(kullanici, rol);
        }

        return kullanici;
    }
}
