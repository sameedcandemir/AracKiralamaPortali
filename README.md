# Araç Kiralama Portalı

BLM4581 Ağ Tabanlı Teknolojiler ve Uygulamaları dersi (2026–2027 Güz) dönem projesi.

Müşterilerin şubelerdeki araçları inceleyip tarih aralığı seçerek rezervasyon yapabildiği, yöneticinin araç, şube, kategori, rezervasyon ve bakım kayıtlarını yönettiği bir web uygulaması.

![Araç listesi](docs/filo.jpg)

## Özellikler

**Müşteri**
- Kayıt, giriş ve çıkış (ASP.NET Core Identity); kayıt olan kullanıcı otomatik olarak `Musteri` rolünü alır
- Araç listesi: kategori, şube, fiyat aralığı ve **tarih aralığına göre müsaitlik** filtresi, sıralama
- Araç detay sayfası: özellikler, teslim şubesi, dolu tarihler, seçilen tarihler için müsaitlik ve toplam ücret
- Rezervasyon: tarih çakışma kontrolü, farklı şubeye iade, ücretin sunucuda hesaplanması
- "Rezervasyonlarım" sayfası; henüz başlamamış rezervasyonu iptal etme

**Yönetici (Admin)**
- Özet ekranı: onay bekleyen rezervasyonlar, bugün müşterideki araçlar, aylık gelir, yıllık bakım maliyeti
- Kategori, şube ve araç yönetimi (araç fotoğrafı yükleme dahil)
- Rezervasyon onaylama, iptal ve tamamlama (onaylarken tekrar çakışma kontrolü)
- Bakım kayıtları

**Teknik**
- Kendi Web API'miz: `/api/araclar` için tam CRUD, Swagger ile test
- Sunucu ve istemci tarafı form doğrulama, Türkçe hata mesajları
- Bootstrap 5 ile mobil uyumlu, animasyonlu arayüz ("hareketi azalt" ayarına uyar)
- Gizli bilgiler (veritabanı şifresi, admin şifresi) depoda değil, `user-secrets`'ta
- xUnit birim testleri

<p>
  <img src="docs/arac-detay.jpg" alt="Araç detay sayfası" width="64%">
  <img src="docs/telefon.jpg" alt="Telefonda araç detay sayfası" width="22%">
</p>

![Yönetim paneli özet ekranı](docs/yonetim-ozet.jpg)

## Ekip

| Ad Soyad | Lider olduğu haftalar |
|---|---|
| Samed Candemir | 1–3 |
| Muhammed Mete | 4–6 |
| Ahmet Taha Erol | 7–9 |

Haftalık videolar: [Google Drive klasörü](https://drive.google.com/drive/folders/14getoNzJrZwLKVoA4S7gkM4P9as_9mSX)

## Haftalık ilerleme

| Hafta | Lider | Yapılanlar |
|---|---|---|
| 1 | Samed Candemir | **Samed:** GitHub deposu ve README; ASP.NET Core MVC projesi; PostgreSQL + EF Core (Npgsql) bağlantısı, bağlantı dizesi user-secrets ile; Google Drive klasörü. **Muhammed Mete:** Bootstrap ile mobil uyumlu sayfa düzeni. **Ahmet Taha:** README kurulum adımlarının temiz klonda test edilmesi |
| 2 | Samed Candemir | **Samed:** Arac ve Rezervasyon varlıkları, ilişkiler (iki şube ilişkisi `Restrict`), ilk migration. **Muhammed Mete:** Kategori ve Sube varlıkları. **Ahmet Taha:** BakimKaydi varlığı ve seed verileri |
| 3 | Samed Candemir | **Samed:** ASP.NET Core Identity, `Kullanici` sınıfı, Admin ve Musteri rolleri. **Muhammed Mete:** Kayıt, giriş ve çıkış sayfaları. **Ahmet Taha:** Rol bazlı yetkilendirme, başlangıç admin hesabı |
| 4 | Muhammed Mete | **Samed:** Kategori yönetimi. **Muhammed Mete:** Yönetim paneli düzeni ve animasyonlar; araç yönetimi ve fotoğraf yükleme. **Ahmet Taha:** Şube yönetimi |
| 5 | Muhammed Mete | **Samed:** DTO sınıfları ve doğrulama. **Muhammed Mete:** API uç noktaları (GET, GET/{id}, POST, PUT, DELETE). **Ahmet Taha:** Swagger, ProblemDetails hata cevapları, `.http` test dosyası |
| 6 | Muhammed Mete | **Samed:** Tarih aralığına göre müsaitlik kuralları. **Muhammed Mete:** Araç listeleme ve filtreleme, ana sayfada öne çıkan araçlar. **Ahmet Taha:** Araç detay sayfası |
| 7 | Ahmet Taha Erol | **Samed:** Rezervasyon iptali. **Muhammed Mete:** "Rezervasyonlarım" sayfası. **Ahmet Taha:** Rezervasyon oluşturma, çakışma kontrolü, ücret hesabı |
| 8 | Ahmet Taha Erol | **Samed:** Bakım kayıtları. **Muhammed Mete:** Özet ekranı, mobil iyileştirmeler. **Ahmet Taha:** Rezervasyon onay, iptal ve tamamlama (yönetici) |
| 9 | Ahmet Taha Erol | **Samed:** README'nin tamamlanması. **Muhammed Mete:** Hata düzeltmeleri (mobil taşma, tablo düzenleri). **Ahmet Taha:** xUnit birim testleri |

## Kullanılan teknolojiler

- ASP.NET Core MVC (.NET 10)
- PostgreSQL
- Entity Framework Core (Npgsql sağlayıcısı, migration'lar)
- ASP.NET Core Identity (Admin ve Musteri rolleri)
- Bootstrap 5, Bootstrap Icons (mobil uyumlu arayüz)
- Swagger / Swashbuckle (Web API dokümantasyonu ve testi)
- xUnit (birim testleri)

## Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (15 veya üzeri) ve pgAdmin
- EF Core komut satırı aracı:

```powershell
dotnet tool install --global dotnet-ef
```

## Kurulum

### 1. Depoyu klonlayın

```powershell
git clone https://github.com/sameedcandemir/AracKiralamaPortali.git
cd AracKiralamaPortali/AracKiralamaPortali
```

### 2. Paketleri yükleyin

```powershell
dotnet restore
```

Bu adım atlanırsa sonraki `dotnet ef` komutu `project.assets.json` bulunamadı hatası verir.

### 3. Veritabanı bağlantı dizesini ekleyin

Şifre içerdiği için bağlantı dizesi `appsettings.json` dosyasında **tutulmaz**. Bunun yerine .NET'in user-secrets özelliği kullanılır; değer bilgisayarınızdaki kullanıcı klasöründe saklanır ve depoya girmez.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=AracKiralamaDb;Username=postgres;Password=SIFRENIZ"
```

`SIFRENIZ` yerine PostgreSQL kurulumunda belirlediğiniz şifreyi yazın.

### 4. Veritabanını oluşturun

```powershell
dotnet ef database update
```

Bu komut aşağıdaki migration'ları sırayla uygulayarak `AracKiralamaDb` veritabanını, tabloları ve örnek verileri oluşturur.

| Migration | Ne yapar? |
|---|---|
| `IlkMigration` | Kategoriler, Subeler, Araclar, Rezervasyonlar tabloları ve ilişkileri |
| `IdentityKurulumu` | Kullanıcı tabloları (`AspNetUsers`, `AspNetRoles` …), Rezervasyon → Kullanıcı ilişkisi |
| `RollerEklendi` | `Admin` ve `Musteri` rolleri |
| `BakimKayitlariEklendi` | BakimKayitlari tablosu |
| `SeedVerileriEklendi` | Örnek veriler: 3 kategori, 3 şube, 5 araç, 2 bakım kaydı |
| `KategoriAciklamaIstegeBagli` | Kategori açıklamasının isteğe bağlı olması |

### 5. Başlangıç admin hesabını tanımlayın

Admin bilgileri de depoya girmez, user-secrets ile verilir. Uygulama açılırken bu e-postayla bir kullanıcı yoksa `Admin` rolüyle oluşturur.

```powershell
dotnet user-secrets set "BaslangicAdmin:Email" "ADMIN_EPOSTANIZ"
dotnet user-secrets set "BaslangicAdmin:Sifre" "ADMIN_SIFRENIZ"
```

Şifre en az 6 karakter olmalı; büyük harf, küçük harf, rakam ve özel karakter içermelidir.

### 6. Uygulamayı çalıştırın

```powershell
dotnet run
```

Terminalde yazan adresi (ör. `http://localhost:5000`) tarayıcıda açın. Admin olarak giriş yapınca menüde **Yönetim** bağlantısı görünür.

## Roller

| Rol | Nasıl alınır | Yetki |
|---|---|---|
| `Musteri` | Kayıt formuyla otomatik | Araçları inceleme, rezervasyon yapma ve iptal etme |
| `Admin` | Yalnızca başlangıç admin hesabı | Yönetim paneli (`/Yonetim`) ve API'de yazma işlemleri |

## Veritabanı

| Tablo | Önemli alanlar | İlişki |
|---|---|---|
| Kategoriler | Ad, Aciklama | 1–N Araclar |
| Subeler | Ad, Sehir, Adres, Telefon | 1–N Araclar; rezervasyonlarda alış ve iade şubesi |
| Araclar | Marka, Model, Yil, Plaka (benzersiz), YakitTuru, Vites, GunlukUcret, Durum, FotografYolu | N–1 Kategori, Sube; 1–N Rezervasyonlar, BakimKayitlari |
| AspNetUsers (`Kullanici`) | Ad, Soyad, Email, Telefon, EhliyetTarihi | 1–N Rezervasyonlar |
| Rezervasyonlar | BaslangicTarihi, BitisTarihi, ToplamUcret, Durum | N–1 Kullanici, Arac, Sube (alış ve iade, iki ayrı ilişki) |
| BakimKayitlari | Tarih, BakimTuru, Aciklama, Maliyet | N–1 Arac |

Tüm ilişkilerde silme davranışı `Restrict`: kullanımdaki bir şube, kategori veya araç silinemez; böylece geçmiş kayıtlar kaybolmaz.

## Web API

Swagger arayüzü: **`/swagger`** (ör. `http://localhost:5000/swagger`)

| Yöntem | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/araclar` | Araçları listeler (`?kategoriId=` ve `?subeId=` ile süzülebilir) | Herkes |
| GET | `/api/araclar/{id}` | Tek aracı getirir | Herkes |
| POST | `/api/araclar` | Yeni araç ekler → `201 Created` | Admin |
| PUT | `/api/araclar/{id}` | Aracı günceller → `204 No Content` | Admin |
| DELETE | `/api/araclar/{id}` | Aracı siler → `204 No Content` | Admin |

- Hata cevapları standart **ProblemDetails** (`application/problem+json`) biçimindedir: `400` geçersiz veri, `401` giriş yapılmamış, `403` yetki yok, `404` bulunamadı, `409` plaka çakışması veya geçmişi olan aracı silme.
- Yazma işlemlerini denemek için önce sitede admin olarak giriş yapın, sonra aynı tarayıcıda Swagger'ı açın.
- `AracKiralamaPortali/AracKiralamaPortali.http` dosyasındaki hazır istekler VS Code'daki **REST Client** eklentisiyle çalıştırılabilir.

## Testler

Müsaitlik, tarih çakışması, ücret hesabı, iptal kuralları ve biçimlendirme için 30 xUnit birim testi vardır (veritabanı gerektirmez). Depo kökünde:

```powershell
dotnet test
```

## Ekip çalışma düzeni

`main` dalına doğrudan push yapılmaz. Her iş ayrı bir dalda yapılır ve pull request ile birleştirilir:

```powershell
git checkout main
git pull
git checkout -b ozellik/kategori-yonetimi   # işe uygun bir dal adı
# ... değişiklikler ...
git add .
git commit -m "Kategori listeleme sayfası eklendi"
git push -u origin ozellik/kategori-yonetimi
```

Ardından GitHub'da **Compare & pull request** ile PR açılır; başka bir üye kontrol edip birleştirir. Migration ekleyecek kişi önce güncel `main`'i çekmelidir; aynı anda iki kişi migration eklememelidir.

## Proje yapısı

| Klasör / dosya | İçerik |
|---|---|
| `AracKiralamaPortali/Controllers/` | MVC denetleyicileri (müşteri ve yönetim sayfaları) |
| `AracKiralamaPortali/Controllers/Api/` | Web API (`AraclarApiController`) |
| `AracKiralamaPortali/Models/` | Varlık sınıfları ve form modelleri (ViewModel) |
| `AracKiralamaPortali/Dto/` | API'nin kullandığı DTO sınıfları |
| `AracKiralamaPortali/Data/` | `AppDbContext`, başlangıç admin hesabı, Türkçe Identity mesajları |
| `AracKiralamaPortali/Yardimcilar/` | Müsaitlik, ücret ve iptal kuralları; para/tarih biçimlendirme |
| `AracKiralamaPortali/Migrations/` | EF Core migration'ları |
| `AracKiralamaPortali/Views/` | Razor görünümleri |
| `AracKiralamaPortali/wwwroot/` | CSS, JavaScript, Bootstrap; yüklenen fotoğraflar `uploads/` (depoya girmez) |
| `AracKiralamaPortali.Tests/` | xUnit birim testleri |
| `docs/` | README'deki ekran görüntüleri |
