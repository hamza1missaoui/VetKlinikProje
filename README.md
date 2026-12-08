# VetKlinik - Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci Numarası:G231210579
- **Ad Soyad:HAMZA NISSAOUI
- **Ders / Grup:2. Öğretim A

- **GitHub Deposu:(https://github.com/hamza1missaoui/VetKlinikProje.git)

## 1. Proje Tanıtımı

VetKlinik, tek bir veteriner polikliniğinin günlük randevu planlama, hekim çalışma takvimi, hizmet yönetimi ve evcil hayvan aşı takibi süreçlerini yönetmek için ASP.NET Core MVC (.NET 10 LTS) ile geliştirilen bir web uygulamasıdır.

Sistem üç kullanıcı rolü etrafında çalışır:

- **Admin:** Klinik bilgilerini günceller, işlem türlerini ve veteriner hekimleri yönetir, tüm randevuları görüntüler, gelir raporlarını inceler.
- **Veteriner:** Kendisine gelen randevu taleplerini onaylar veya reddeder, muayenesi biten randevuları tamamlar ve hekim notu ekler.
- **Üye (Hayvan Sahibi):** Evcil hayvanlarını ve aşı geçmişlerini kaydeder, müsait saatlere göre randevu alır, onay bekleyen randevularını düzenler veya iptal eder, tamamlanan muayenelerin hekim notlarını görüntüler.

## 2. Veritabanı Tasarımı

```mermaid
erDiagram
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

- Her üye (`UyeKullanici`) birden fazla evcil hayvana (`HastaHayvan`) sahip olabilir ve her hayvanın kendi aşı geçmişi (`AsiGecmisi`) tutulur.
- Hekimler (`Hekim`), `HekimIslem` ara tablosu ile yapabildikleri işlemlere (`IslemTuru`) ve `CalismaTakvimi` tablosu ile haftalık mesai saatlerine bağlanır.
- `RandevuKaydi` tablosu hasta, hekim ve işlem kaydını birleştirerek tarih, başlangıç-bitiş saati, süre, toplam ücret ve onay durumunu saklar.
- `KlinikBilgisi` tablosu polikliniğin adı, iletişim bilgileri ve günlük mesai saatlerini tek satır olarak tutar.

## 3. Ekran Görüntüleri

- Ana Sayfa: `[Ekran görüntüsü eklenecek]`
- Kayıt Ol / Giriş Yap: `[Ekran görüntüsü eklenecek]`
- Admin Paneli: `[Ekran görüntüsü eklenecek]`
- İşlem Türü Yönetimi: `[Ekran görüntüsü eklenecek]`
- Hekim ve Çalışma Takvimi Yönetimi: `[Ekran görüntüsü eklenecek]`
- Evcil Hayvan ve Aşı Listesi: `[Ekran görüntüsü eklenecek]`
- Randevu Alma ve Çakışma Uyarısı: `[Ekran görüntüsü eklenecek]`
- Randevu Onaylama ve Hekim Notu: `[Ekran görüntüsü eklenecek]`
- Gelir Raporu: `[Ekran görüntüsü eklenecek]`

## 4. REST API

| Metot ve Yol | Yetki | Açıklama |
| --- | --- | --- |
| `GET /api/islemler` | Herkese Açık | Tüm işlem türlerini listeler |
| `GET /api/hekimler/musaitlik?islemId=&tarih=` | Herkese Açık | Seçilen işlem ve tarih için müsait hekim saatlerini döner |
| `GET /api/hastalar/{id}/asilar` | Giriş Gerekli | Üyenin kendi hayvanına ait aşı takvimini döner |
| `POST /api/randevular` | Üye | Yeni randevu kaydı oluşturur |
| `GET /api/istatistik/gelir?baslangic=&bitis=` | Admin | İşlem türüne göre gelir özetini döner |

Örnek İstek (`GET /api/hekimler/musaitlik?islemId=1&tarih=2026-12-15`):

```json
[
  {
    "hekimId": 1,
    "hekimTamAd": "Dr. ...",
    "uzmanlikAlani": "Küçük hayvan, Cerrahi",
    "uygunSaatler": ["09:00", "09:15", "09:30"]
  }
]
```

## 5. MCP Sunucusu

MCP sunucusu `/mcp` uç noktasında `X-Mcp-Key` başlığı ile kimlik doğrulaması yaparak çalışacaktır (Faz 10'da eklenecektir).

- `musait_hekimleri_getir`
- `yaklasan_asilari_listele`
- `randevu_gecmisim`
- `yeni_randevu_kaydet`

Bağlantı adımları:

```bash
dotnet run --launch-profile http
npx @modelcontextprotocol/inspector
```

- MCP Inspector Ekran Görüntüsü: `[Ekran görüntüsü eklenecek]`

## 6. Gereksinim Eşleştirme Tablosu

| Gereksinim | Dosya -> Metot | Doğrulama |
| --- | --- | --- |
| Proje kurulumu ve klasör yapısı | `VetKlinik.csproj`, `Program.cs` | `dotnet build` |

*(Diğer gereksinimler ilgili fazlar tamamlandıkça eklenecektir.)*

## 7. Kurulum ve Çalıştırma

```bash
cd VetKlinik
dotnet ef database update
dotnet run
```

Örnek hesaplar (Faz 3'te veritabanı tohumlama ile oluşturulacaktır):

- **Admin:** `OGRENCINUMARASI@sakarya.edu.tr` / `sau`
- **Veteriner 1:** `hekim1@vetklinik.local` / `sau`
- **Veteriner 2:** `hekim2@vetklinik.local` / `sau`
- **Üye:** `uye@vetklinik.local` / `sau`
