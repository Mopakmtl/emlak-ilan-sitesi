# 🏠 Emlak İlan Sitesi

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core%20MVC-9.0-512BD4?logo=dotnet)
![EF Core](https://img.shields.io/badge/EF%20Core-9.0.15-512BD4?logo=entity-framework)
![MySQL](https://img.shields.io/badge/MySQL-9.0.15-4479A1?logo=mysql)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap)
![jQuery](https://img.shields.io/badge/jQuery-3.7-0769AD?logo=jquery)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 📋 Proje Adı ve Açıklaması

**Emlak İlan Sitesi**, kullanıcıların gayrimenkul ilanlarını yayınlayabildiği, düzenleyebildiği ve görüntüleyebildiği bir web platformudur. Kullanıcılar; konut, daire, villa, arsa gibi çeşitli gayrimenkul türlerinde ilanlar oluşturabilir, ilanlara resim ekleyebilir, şehir, oda sayısı ve tipe göre filtreleme yapabilir.

**Hedef Kitle:** Ev sahipleri, emlak danışmanları, kiracılar ve gayrimenkul yatırımcıları.

---

## ✨ Özellikler

- **Kullanıcı Yönetimi**: Kayıt, giriş, oturum yönetimi (Session)
- **İlan Yönetimi**: İlan ekleme, düzenleme, silme
- **Resim Yükleme**: İlanlara birden çok resim ekleme
- **Resim Silme**: İlanlardan resim kaldırma
- **Filtreleme ve Arama**: Şehir, oda sayısı, gayrimenkul tipine göre filtreleme
- **İlan Detayları**: Fiyat, metrekare, oda sayısı, şehir, tip, açıklama
- **Kullanıcıya Özel İlan Yönetimi**: Kullanıcılar yalnızca kendi ilanlarını yönetebilir
- **Responsive Tasarım**: Bootstrap 5 ile mobil uyumlu arayüz

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Sürüm | Amaç |
|-----------|-------|------|
| ASP.NET Core MVC | 9.0 | Web uygulama framework'ü |
| C# | 12.0 | Backend programlama dili |
| .NET | 9.0 | Geliştirme platformu |
| Entity Framework Core | 9.0.15 | ORM (Nesne-İlişkisel Eşleme) |
| MySQL | 8.0+ | Veritabanı yönetim sistemi |
| MySql.EntityFrameworkCore | 9.0.15 | MySQL - EF Core sağlayıcısı |
| Bootstrap | 5.3 | Frontend UI framework'ü |
| jQuery | 3.7 | JavaScript kütüphanesi |
| HTML5 / CSS3 | - | İşaretleme ve stil dili |

---

## 🗄️ Veritabanı Şeması (ERD)

### Tablolar ve Sütunlar

| Tablo | Sütun | Tip | Açıklama |
|-------|-------|-----|----------|
| **Kullanicilar** | Id | int (PK) | Kullanıcı ID |
| | AdSoyad | string | Ad soyad |
| | Email | string | E-posta adresi |
| | Sifre | string | Şifre |
| | Telefon | string? | Telefon numarası |
| | KayitTarihi | DateTime | Kayıt tarihi |
| **Ilanlar** | Id | int (PK) | İlan ID |
| | Baslik | string | İlan başlığı |
| | Fiyat | decimal | İlan fiyatı |
| | Metrekare | int | Gayrimenkul büyüklüğü |
| | OdaSayisi | int | Oda sayısı |
| | Sehir | string | Şehir |
| | Tip | string | Gayrimenkul tipi (Daire/Villa/Arsa vb.) |
| | Aciklama | string? | İlan açıklaması |
| | KullaniciId | int (FK) | İlan sahibi |
| | YayinTarihi | DateTime | Yayın tarihi |
| **IlanResimler** | Id | int (PK) | Resim ID |
| | Yol | string | Resim dosya yolu |
| | IlanId | int (FK) | Bağlı olduğu ilan |

### İlişkiler

| İlişki | Kaynak | Hedef | Tip |
|--------|--------|-------|-----|
| Bire-Çok | Ilanlar (KullaniciId) | Kullanicilar (Id) | Her kullanıcı birden çok ilan yayınlayabilir |
| Bire-Çok | IlanResimler (IlanId) | Ilanlar (Id) | Her ilana birden çok resim eklenebilir |

---

## 🚀 Kurulum Adımları

### 1. Projeyi Clone'la

```bash
git clone https://github.com/Mopakmtl/emlak-ilan-sitesi.git
cd emlak-ilan-sitesi
```

### 2. MySQL'de Veritabanı Oluştur

```sql
CREATE DATABASE EmlakIlanSitesiDb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

### 3. Connection String'i Güncelle

`appsettings.json` dosyasındaki bağlantı dizesini kendi MySQL bilgilerinize göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EmlakIlanSitesiDb;User=root;Password=SIFRENIZ;"
  }
}
```

### 4. Migration İşlemleri

```bash
Add-Migration InitialCreate
Update-Database
```

Veya .NET CLI ile:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Projeyi Çalıştır

```bash
dotnet run
```

Tarayıcınızda `https://localhost:5001` adresine giderek uygulamayı kullanabilirsiniz.

---

## 📁 Proje Yapısı

```
EmlakIlanSitesi/
├── Controllers/
│   ├── HomeController.cs           # Ana sayfa ve filtreleme işlemleri
│   ├── IlanController.cs           # İlan CRUD ve detay işlemleri
│   ├── IlanResimController.cs      # Resim yükleme ve silme işlemleri
│   └── KullaniciController.cs      # Kullanıcı kayıt/giriş/çıkış
├── Data/
│   └── AppDbContext.cs             # EF Core veritabanı bağlam sınıfı
├── Models/
│   ├── ErrorViewModel.cs           # Hata görüntüleme modeli
│   ├── Ilan.cs                     # İlan modeli
│   ├── IlanResim.cs                # İlan resmi modeli
│   └── Kullanici.cs                # Kullanıcı modeli
├── Views/
│   ├── Home/                       # Ana sayfa görünümleri
│   ├── Ilan/                       # İlan görünümleri
│   ├── IlanResim/                  # Resim yönetimi görünümleri
│   ├── Kullanici/                  # Kullanıcı görünümleri
│   └── Shared/                     # Paylaşılan görünümler (_Layout.cshtml vb.)
├── wwwroot/                        # Statik dosyalar ve yüklenen resimler
│   └── uploads/                    # Kullanıcı yüklemeleri (resimler)
├── Program.cs                      # Uygulama giriş noktası ve servis yapılandırması
├── appsettings.json                # Uygulama yapılandırma dosyası
└── EmlakIlanSitesi.csproj          # Proje dosyası (bağımlılıklar)
```

---

## 🌐 API / Controller Endpoint'leri

| HTTP Metodu | Route | Controller | Action | Açıklama |
|-------------|-------|------------|--------|----------|
| GET | / | Home | Index | Ana sayfa - tüm ilanlar (filtreleme ile) |
| GET | /?sehir=&odaSayisi=&tip= | Home | Index | Şehir, oda sayısı, tipe göre filtreleme |
| GET | /Home/About | Home | About | Hakkımızda sayfası |
| GET | /Kullanici/Register | Kullanici | Register | Kayıt sayfası |
| POST | /Kullanici/Register | Kullanici | Register | Yeni kullanıcı kaydı |
| GET | /Kullanici/Login | Kullanici | Login | Giriş sayfası |
| POST | /Kullanici/Login | Kullanici | Login | Kullanıcı girişi |
| GET | /Kullanici/Logout | Kullanici | Logout | Oturumu kapat |
| GET | /Ilan | Ilan | Index | Kullanıcının kendi ilanları |
| GET | /Ilan/Create | Ilan | Create | Yeni ilan ekleme sayfası |
| POST | /Ilan/Create | Ilan | Create | Yeni ilan kaydetme |
| GET | /Ilan/Edit/{id} | Ilan | Edit | İlan düzenleme sayfası |
| POST | /Ilan/Edit | Ilan | Edit | İlan güncelleme |
| GET | /Ilan/Delete/{id} | Ilan | Delete | İlan silme |
| GET | /Ilan/Details/{id} | Ilan | Details | İlan detay sayfası |
| POST | /IlanResim/AddImage | IlanResim | AddImage | İlana resim yükleme |
| GET | /IlanResim/DeleteImage/{id} | IlanResim | DeleteImage | İlandan resim silme |

---

## ⚙️ İş Mantığı

### İlan Yönetimi
- İlan oluşturmak için kullanıcının giriş yapmış olması gerekir.
- Her ilan bir kullanıcıya aittir (KullaniciId foreign key ile bağlanır).
- Kullanıcılar yalnızca kendi ilanlarını görüntüleyebilir, düzenleyebilir ve silebilir.
- İlan oluşturulurken başlık, fiyat, metrekare, oda sayısı, şehir, tip ve açıklama bilgileri girilir.

### Resim Yönetimi
- Kullanıcılar ilanlarına birden çok resim ekleyebilir.
- Resimler `wwwroot/uploads/` klasörüne GUID tabanlı benzersiz dosya adlarıyla kaydedilir.
- Resim silindiğinde, hem veritabanı kaydı hem de fiziksel dosya silinir.
- Yalnızca ilan sahibi resim ekleyebilir ve silebilir.

### Filtreleme
- Ana sayfada tüm kullanıcılar, ilanları şehir, oda sayısı ve gayrimenkul tipine göre filtreleyebilir.
- Filtreleme parametreleri URL query string üzerinden iletilir.
- İlanlar yayın tarihine göre (en yeni en üstte) sıralanır.

### Dosya Yükleme Güvenliği
- Yüklenen dosyalar GUID ile yeniden adlandırılarak çakışma ve tahmin edilebilirlik riski önlenir.
- Dosya türü kontrolü yapılır (resim formatı).

---

## 📸 Ekran Görüntüleri

> *Ekran görüntüleri yakında eklenecektir.*

| Sayfa | Görüntü |
|-------|---------|
| Ana Sayfa | ![]() |
| İlan Listesi | ![]() |
| İlan Detay | ![]() |
| İlan Ekleme | ![]() |
| İlan Düzenleme | ![]() |
| Kullanıcı Giriş | ![]() |

---

## 📄 Lisans

Bu proje **MIT** lisansı ile lisanslanmıştır. Daha fazla bilgi için `LICENSE` dosyasına bakınız.

---

<p align="center">⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!</p>
