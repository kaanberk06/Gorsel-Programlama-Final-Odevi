# E-Spor Takım ve Turnuva Yönetim Sistemi

C# Windows Forms (.NET Framework 4.8) ile geliştirilmiş, SQL Server LocalDB
veritabanı kullanan kapsamlı bir e-spor yönetim uygulaması.

## Özellikler

- **Kullanıcı Sistemi**: Admin / Kullanıcı rolleri, SHA-256 şifreleme, kayıt ekranı
- **Takım Yönetimi**: CRUD işlemleri, logo yükleme, arama
- **Oyuncu Yönetimi**: Takıma atama, pozisyon, maaş, sözleşme bilgileri
- **Turnuva Yönetimi**: Çoklu oyun desteği (LoL, Valorant, CS2 vb.), katılan takım yönetimi
- **Maç Yönetimi**: Skor takibi, otomatik kazanan belirleme, aşama (Çeyrek/Yarı/Final)
- **Dashboard**: Canlı istatistikler, hızlı erişim, son maçlar
- **Modern Koyu Tema**: E-spor temalı profesyonel görünüm

## Gereksinimler

- Windows 10/11
- Visual Studio 2019 veya 2022 (Community sürümü yeterli)
- .NET Framework 4.8 (genelde pre-installed)
- SQL Server LocalDB (Visual Studio kurulurken otomatik gelir)

### LocalDB Kurulu mu Kontrol Et

PowerShell'de:
```powershell
sqllocaldb info
```

`MSSQLLocalDB` görünüyorsa hazırsın. Yoksa
[buradan](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) Express
LocalDB'yi indir.

## Kurulum

### 1. Projeyi Aç

`ESporYonetimSistemi.sln` dosyasına çift tıkla — Visual Studio açacaktır.

### 2. Çalıştır

`F5` veya yeşil "Başlat" butonuna bas. Uygulama ilk çalıştırıldığında:

- `ESporYonetimDb` veritabanını otomatik oluşturur
- Tüm tabloları oluşturur
- Varsayılan admin kullanıcıyı ekler
- Örnek 6 takım, 5 oyuncu ve 2 turnuva ekler

### 3. Giriş Yap

Varsayılan hesap:
- **Kullanıcı Adı**: `admin`
- **Şifre**: `admin123`

İstersen "Kayıt Ol" diyerek yeni kullanıcı oluşturup giriş yapabilirsin.

## Proje Yapısı

```
ESporYonetimSistemi/
├── Data/
│   ├── VeritabaniYardimcisi.cs   # SQL bağlantısı, sorgular, otomatik DB kurulumu
│   ├── SifreYardimcisi.cs        # SHA-256 hashleme
│   └── Oturum.cs                  # Aktif kullanıcı oturumu
├── Models/
│   ├── Kullanici.cs
│   ├── Takim.cs
│   ├── Oyuncu.cs
│   ├── Turnuva.cs
│   └── Mac.cs
├── Forms/
│   ├── Tema.cs                    # Koyu tema renkleri ve kontrol stilleri
│   ├── GirisForm.cs               # Login
│   ├── KayitForm.cs               # Register
│   ├── AnaForm.cs                 # Dashboard + menü
│   ├── TakimForm.cs               # Takım CRUD
│   ├── OyuncuForm.cs              # Oyuncu CRUD
│   ├── TurnuvaForm.cs             # Turnuva CRUD + katılım yönetimi
│   ├── MacForm.cs                 # Maç CRUD + skor + kazanan
│   └── KullaniciForm.cs           # Admin kullanıcı yönetimi
├── Database/
│   └── schema.sql                 # Manuel SQL şeması (yedek)
├── App.config                     # Bağlantı cümlesi
└── Program.cs                     # Giriş noktası
```

## Bağlantı Cümlesi

`App.config` dosyasında bulunur:

```xml
<add name="ESporDb"
     connectionString="Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ESporYonetimDb;Integrated Security=True;"
     providerName="System.Data.SqlClient" />
```

LocalDB yerine başka bir SQL Server kullanmak istersen sadece bu satırı düzenle.

## Veritabanı Tabloları

| Tablo | Açıklama |
|---|---|
| `Kullanicilar` | Sistem kullanıcıları (Admin/Kullanici) |
| `Takimlar` | E-spor takımları (logo dahil) |
| `Oyuncular` | Oyuncular, takıma bağlı (FK) |
| `Turnuvalar` | Turnuva bilgileri ve durumu |
| `TurnuvaKatilimlar` | Turnuva-takım N:N ilişki |
| `Maclar` | Maçlar, skorlar, kazanan |

## İleri Geliştirme Önerileri (Bonus Puan İçin)

- **Bracket Görselleştirme**: Eleme turunda görsel ağaç çizimi (Graphics ile)
- **Excel'e Aktar**: DataGridView verilerini Excel'e export (Microsoft.Office.Interop.Excel)
- **PDF Rapor**: iTextSharp ile turnuva raporu PDF
- **Grafik İstatistikler**: Chart kontrolü ile takım/oyuncu istatistikleri
- **Resim Önbellekleme**: Takım logolarını disk'te cache'le
- **Çoklu Dil**: Resource dosyaları ile EN/TR seçeneği

## Sorun Giderme

**LocalDB bağlanamıyor:**
```powershell
sqllocaldb start MSSQLLocalDB
```

**"Database already exists" hatası:**
SQL Server Object Explorer'dan `ESporYonetimDb`'yi sil ve programı tekrar başlat.

**Form kontrolleri kayıyor:**
Pencereyi maksimize edilmiş halde aç — tasarım 1280x720 minimum çözünürlüğe göre yapıldı.

## Geliştirici Notu

Bu proje hazırlanırken aşağıdaki güvenlik ve mimari prensipler uygulandı:

1. **SQL Injection Koruması**: Tüm sorgular `SqlParameter` ile parametreli
2. **Şifre Güvenliği**: Düz metin yerine SHA-256 hash kullanımı
3. **Yetkilendirme**: Rol bazlı menü görünürlüğü (Admin'e özel paneller)
4. **Tek Sorumluluk**: Her form kendi CRUD işlemini yönetir
5. **Tek Veri Erişim Katmanı**: `VeritabaniYardimcisi` üzerinden tüm DB iletişimi

---

Berk — başarılar! Sorun olursa Ekrem Hoca'ya göstermeden önce mutlaka tüm
fonksiyonları test et. Özellikle:
- Takım sil → ona bağlı oyuncular ne oluyor?
- Turnuva sil → maçlar ne oluyor?
- Aynı takımı iki kez aynı turnuvaya ekleyebiliyor musun?
