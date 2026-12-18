# VetKlinik - Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci Numarası: G231210579
- **Ad Soyad: HAMZA MISSAOUI
- **Ders / Grup: Web Programlama - 2. Öğretim A
- **GitHub Deposu:https://github.com/hamza1missaoui/VetKlinikProje

## 1. Proje Tanıtımı

VetKlinik, tek bir veteriner polikliniğinin randevu planlama, hekim çalışma takvimi, hizmet yönetimi, evcil hayvan aşı takibi ve gelir raporlama süreçlerini yönetmek için **ASP.NET Core MVC (.NET 10 LTS)**, **Entity Framework Core (SQLite)**, **ASP.NET Core Identity** ve **Model Context Protocol (MCP)** kullanılarak geliştirilmiş bir web uygulamasıdır.

Sistem üç rol etrafında çalışır:

- **Admin:** Klinik bilgilerini ve mesai saatlerini günceller, işlem türlerini (CRUD) ve veteriner hekimleri (hesap, hizmet eşleştirme ve haftalık çalışma takvimi) yönetir, tüm randevuları denetler ve tarih aralığına göre gelir raporu alır.
- **Veteriner:** Yalnızca kendisine ait randevu taleplerini görüntüler, onaylar veya reddeder, muayenesi biten randevuları tamamlar ve tamamlanan randevulara hekim muayene notu yazar.
- **Üye (Hayvan Sahibi):** Kendi evcil hayvanlarını ve aşı geçmişlerini kaydeder, yaklaşan aşı tekrarlarını takip eder, müsait hekim saatlerini sorgulayarak çakışma kontrollü randevu alır, onay bekleyen randevularını düzenler veya iptal eder, tamamlanan muayenelerin hekim notlarını okur ve kişisel MCP anahtarı üretir.

## 2. Veritabanı Tasarımı

```mermaid
erDiagram
    UyeKullanici {
        string Id PK
        string TamAd
        string Email
        string McpAnahtari
    }
    KlinikBilgisi {
        int Id PK
        string KlinikAdi
        string Telefon
        string Adres
        TimeOnly MesaiBaslangic
        TimeOnly MesaiBitis
    }
    IslemTuru {
        int Id PK
        string Baslik
        int SureDk
        decimal Fiyat
    }
    Hekim {
        int Id PK
        string Ad
        string Soyad
        string UzmanlikAlani
        string HesapId FK
    }
    HekimIslem {
        int Id PK
        int HekimId FK
        int IslemTuruId FK
    }
    CalismaTakvimi {
        int Id PK
        int HekimId FK
        DayOfWeek HaftaninGunu
        TimeOnly BaslangicSaati
        TimeOnly BitisSaati
    }
    HastaHayvan {
        int Id PK
        string Isim
        string Tur
        string Cins
        DateOnly DogumTarihi
        decimal AgirlikKg
        string SahipId FK
    }
    AsiGecmisi {
        int Id PK
        int HastaHayvanId FK
        string AsiIsmi
        DateOnly UygulamaTarihi
        DateOnly TekrarTarihi
    }
    RandevuKaydi {
        int Id PK
        int HastaHayvanId FK
        int HekimId FK
        int IslemTuruId FK
        DateOnly Tarih
        TimeOnly BaslangicSaati
        TimeOnly BitisSaati
        int SureDk
        decimal ToplamUcret
        RandevuOnayDurumu Durum
        string HekimNotu
    }

    UyeKullanici ||--o{ HastaHayvan : "sahip olur"
    UyeKullanici ||--o| Hekim : "hesap"
    HastaHayvan ||--o{ AsiGecmisi : "asilar"
    HastaHayvan ||--o{ RandevuKaydi : "randevular"
    Hekim ||--o{ HekimIslem : "verir"
    IslemTuru ||--o{ HekimIslem : "atanir"
    Hekim ||--o{ CalismaTakvimi : "takvim"
    Hekim ||--o{ RandevuKaydi : "bakar"
    IslemTuru ||--o{ RandevuKaydi : "islem"
```

- `UyeKullanici`, ASP.NET Core Identity'nin `IdentityUser` sınıfından türer; hem hayvan sahiplerini (`HastaHayvan.SahipId`) hem de veteriner hesaplarını (`Hekim.HesapId`) temsil eder ve kullanıcıya özel `McpAnahtari` alanını tutar.
- `Hekim` ile `IslemTuru` arasındaki çoka-çok ilişki `HekimIslem` ara tablosu (benzersiz `HekimId + IslemTuruId` indeksi ile) üzerinden kurulur; her hekimin haftalık çalışma aralıkları `CalismaTakvimi` tablosunda saklanır.
- `RandevuKaydi` tablosu hasta, hekim ve işlem kaydını birleştirir; oluşturma anındaki işlem süresini (`SureDk`), hesaplanan bitiş saatini (`BitisSaati`), toplam ücreti (`ToplamUcret`), onay durumunu (`RandevuOnayDurumu`) ve tamamlanan muayene notunu (`HekimNotu`) saklar.
- `KlinikBilgisi` tablosu polikliniğin adı, telefon, adres ve günlük mesai saatlerini tek kayıt olarak barındırır.

## 3. Ekran Görüntüleri

### Ana Sayfa (Klinik Durumu, Hizmetler ve Hekimler)
![Ana Sayfa](screenshots/01-ana-sayfa.png)

### Üye Ol / Giriş Yap
![Kayit ve Giris](screenshots/02-oturum.png)

### Admin Paneli (KPI Kartları)
![Admin Paneli](screenshots/03-admin-panel.png)

### İşlem Türleri Yönetimi (CRUD)
![Islem Turleri](screenshots/04-islem-turleri.png)

### Hekim ve Çalışma Takvimi Yönetimi
![Hekim ve Takvim](screenshots/05-hekim-takvim.png)

### Evcil Hayvan ve Aşı Listesi
![Hasta ve Asi](screenshots/06-hasta-asi.png)

### Randevu Alma, Müsait Saatler ve Çakışma Uyarısı
![Randevu ve Cakisma](screenshots/07-randevu-cakisma.png)

### Randevu Onaylama ve Hekim Notu
![Onay ve Hekim Notu](screenshots/08-onay-hekim-notu.png)

### Gelir Raporu (jQuery + REST API)
![Gelir Raporu](screenshots/09-gelir-raporu.png)

## 4. REST API

Tüm API uç noktaları `[ApiController]` özniteliği ile tanımlanmıştır ve EF Core varlıkları yerine `ApiModelleri/` altındaki DTO sınıflarını döndürür. Yetkisiz `/api` isteklerinde giriş sayfasına yönlendirme yerine `401` / `403` durum kodları döner.

| Metot ve Yol | Yetki | Açıklama | Durum Kodları |
| --- | --- | --- | --- |
| `GET /api/islemler` | Herkese Açık | Tüm işlem türlerini `IslemDto` listesi olarak döner | `200` |
| `GET /api/hekimler/musaitlik?islemId=&tarih=` | Herkese Açık | Seçilen işlem ve tarih için 15 dakikalık müsait hekim saatlerini döner | `200`, `400`, `404` |
| `GET /api/hastalar/{id}/asilar` | Giriş Gerekli | Yalnızca hayvan sahibine ait geçmiş ve yaklaşan aşı takvimini döner | `200`, `401`, `404` |
| `POST /api/randevular` | `Uye` | `RandevuIstekDto` ile çakışma kontrollü yeni randevu oluşturur | `201`, `400`, `401` |
| `GET /api/istatistik/gelir?baslangic=&bitis=` | `Admin` | İşlem türüne göre `LINQ GroupBy` gelir özetini döner | `200`, `401`, `403` |

Örnek İstek (`GET /api/hekimler/musaitlik?islemId=1&tarih=2026-12-15`):

```json
[
  {
    "hekimId": 1,
    "hekimTamAd": "Dr. Ahmet Yılmaz",
    "uzmanlikAlani": "Küçük hayvan, Cerrahi",
    "uygunSaatler": ["09:00", "09:15", "09:30", "09:45", "10:00"]
  },
  {
    "hekimId": 2,
    "hekimTamAd": "Dr. Zeynep Kaya",
    "uzmanlikAlani": "Egzotik hayvan, Dermatoloji",
    "uygunSaatler": ["10:00", "10:15", "10:30", "10:45"]
  }
]
```

## 5. MCP Sunucusu

Uygulama `ModelContextProtocol.AspNetCore` paketi ile `/mcp` uç noktasında Streamable HTTP MCP sunucusu barındırır. Tüm istekler `McpAnahtarHandler` üzerinden `X-Mcp-Key` başlığıyla doğrulanır ve her araç `ClaimsPrincipal` parametresi alarak kullanıcı bazlı veri izolasyonu uygular.

### Tanımlı Araçlar (`McpServer/VetKlinikAraclari.cs`)
- `musait_hekimleri_getir(islemId, tarih)` — Salt okunur; seçilen işlem ve tarih için müsait hekim saatlerini listeler.
- `yaklasan_asilari_listele(hayvanIsmi?)` — Salt okunur; kimliği doğrulanan üyenin hayvanlarına ait geçmiş ve yaklaşan aşıları listeler.
- `randevu_gecmisim(durum?)` — Salt okunur; üyenin randevu geçmişini isteğe bağlı durum filtresiyle döner.
- `yeni_randevu_kaydet(hayvanIsmi, islemId, hekimId, tarih, saat)` — Yazma aracı; üyenin hayvanını isme göre doğrular, `RandevuYoneticisi.RandevuOlustur` üzerinden çakışma kontrollü randevu oluşturur.

### MCP Inspector ile Bağlantı Adımları
1. Uygulamayı HTTP profiliyle başlatın:
   ```bash
   dotnet run --launch-profile http
   ```
2. Tarayıcıda `http://localhost:5150` adresinden üye hesabıyla giriş yapın, üst menüden **Hesabım** sayfasına girin ve **MCP Anahtarı Oluştur** düğmesine tıklayıp 64 karakterlik anahtarı kopyalayın.
3. İkinci bir terminalde MCP Inspector'ı başlatın:
   ```bash
   npx @modelcontextprotocol/inspector
   ```
4. Transport olarak **Streamable HTTP**, URL olarak `http://localhost:5150/mcp` girin; Custom Headers alanına `X-Mcp-Key` başlığını kopyaladığınız anahtarla ekleyip bağlanın ve araçları test edin.

### MCP Erişim Anahtarı / Inspector Ekran Görüntüsü
![MCP Inspector](screenshots/10-mcp-inspector.png)

## 6. Gereksinim Eşleştirme Tablosu

| Gereksinim | Dosya -> Metot | Uygulamada Doğrulama |
| --- | --- | --- |
| 1. EF Core SQLite veri modeli ve ilişkiler | `Veri/VetKlinikDbContext.cs -> OnModelCreating` | `dotnet ef database update` sonrası tabloların oluşması |
| 2. Identity, roller, seed verileri ve oturum yönetimi | `Program.cs`, `Veri/VeriTohumlayici.cs -> BaslangicVerileriniEkleAsync`, `Controllers/OturumController.cs -> UyeOl / GirisYap / CikisYap` | `/Oturum/UyeOl` kaydı, 3 rol ile giriş ve `/Yonetim` için yetkisiz erişim yönlendirmesi |
| 3. Klinik bilgisi ve işlem türü yönetimi (Admin CRUD) | `Controllers/YonetimController.cs -> Index / KlinikBilgileri`, `Controllers/IslemTuruController.cs -> Index / Yeni / Duzenle / Sil` | Admin girişi sonrası klinik mesaisi ve işlem türü ekleme/düzenleme/silme |
| 3. Türkçe ondalık virgül doğrulama desteği | `Program.cs`, `wwwroot/js/tr-validasyon.js` | Ağırlık (`4,5`) ve ücret (`450,50`) alanlarının virgülle hatasız kaydedilmesi |
| 3. Hekim, hizmet eşleştirme ve çalışma takvimi CRUD | `Controllers/HekimController.cs -> Index / Yeni / Duzenle / TakvimEkle / TakvimSil / Sil` | Yeni hekim ekleme, hizmet seçimi ve haftalık çalışma saati ekleme/çakışma kontrolü |
| 3. Üye evcil hayvan ve aşı takibi (IDOR korumalı CRUD) | `Controllers/HastaController.cs -> Index / Yeni / Duzenle / Sil`, `Controllers/AsiController.cs -> Liste / Yeni / Duzenle / Sil` | Üye girişi ile kendi hayvanlarını yönetme, başka üyenin kaydında `404` alınması |
| 4. İşlem süresi dahil çakışma kontrollü randevu alma | `Business/RandevuYoneticisi.cs -> MusaitSlotlariBul / RandevuOlustur / RandevuGuncelle`, `Models/Formlar/GelecekTarihOlmaliAttribute.cs -> IsValid`, `Controllers/RandevularimController.cs -> Yeni / Duzenle / Iptal` | Çakışan saatte randevu denemesinde hata mesajı, geçmiş tarih engeli |
| 5. Randevu onay akışı, hekim notu, ViewComponent ve Partial | `Business/RandevuYoneticisi.cs -> DurumDegistir / HekimNotuEkle`, `Controllers/RandevuYonetimController.cs -> Index / DurumGuncelle / NotYaz`, `ViewComponents/GunlukOzetViewComponent.cs -> InvokeAsync`, `Views/Shared/_RandevuDurumEtiketi.cshtml` | Veterinerin randevuyu onaylayıp tamamlaması, not yazması ve yan menü sayacının güncellenmesi |
| 6. REST API, LINQ GroupBy gelir raporu ve jQuery entegrasyonu | `ApiControllers/*ApiController.cs`, `Business/IstatistikYoneticisi.cs -> GelirOzetiGetir`, `Business/HastaTakipYoneticisi.cs -> AsiTakvimiGetir`, `Controllers/YonetimController.cs -> GelirRaporu` | Randevu formunda "Müsait Saatleri Getir", Admin Gelir Raporu ve `/api/*` uçlarının testi |
| 7. MCP sunucusu, X-Mcp-Key doğrulama ve 4 araç | `McpServer/McpAnahtarHandler.cs -> HandleAuthenticateAsync`, `McpServer/VetKlinikAraclari.cs -> MusaitHekimleriGetir / YaklasanAsilariListele / RandevuGecmisim / YeniRandevuKaydet`, `Controllers/HesabimController.cs -> Index / AnahtarYenile` | `Hesabim` sayfasından anahtar üretip MCP Inspector ile 4 aracın çalıştırılması |

## 7. Kurulum ve Çalıştırma

### Gereksinimler
- .NET 10 SDK
- EF Core CLI (`dotnet tool install --global dotnet-ef`)

### Adımlar

```bash
cd VetKlinik
dotnet restore
dotnet ef database update
dotnet run --launch-profile http
```

Tarayıcıda `http://localhost:5150` adresini açın. Uygulama ilk çalıştırmada roller, klinik bilgisi, 5 hizmet, 2 veteriner hekim ve demo üye kayıtlarını otomatik olarak oluşturur.

### Hazır Test Hesapları

| Rol | E-posta | Şifre |
| --- | --- | --- |
| **Admin** | `g231210579@sakarya.edu.tr` | `sau` |
| **Veteriner 1** | `hekim1@vetklinik.local` | `sau` |
| **Veteriner 2** | `hekim2@vetklinik.local` | `sau` |
| **Üye** | `uye@vetklinik.local` | `sau` |
