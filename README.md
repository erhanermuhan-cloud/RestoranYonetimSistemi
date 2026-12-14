# 🍽️ Restoran Yönetim Sistemi

**Nesne Tabanlı Programlama – 7A Grup Projesi**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge)

## 📌 Projenin Amacı

Bu proje, restoranların günlük operasyonlarını dijital ortamda yönetmek amacıyla geliştirilmiş bir masaüstü otomasyon sistemidir. Masa rezervasyonu, menü yönetimi, ürün içerikleri, alerjen bilgileri, sipariş takibi, mutfak yönetimi ve hesap bölme işlemlerini tek bir uygulamada birleştirmektedir.

## ✨ Proje Özellikleri

### 🪑 Masa Yönetimi
- 12 masanın dinamik olarak yönetilmesi
- Boş, dolu ve rezerve masa durumları
- Renklerle görsel durum takibi
- Otomatik masa durumu güncelleme

### 📅 Rezervasyon Yönetimi
- Rezervasyon oluşturma ve iptal etme
- Müşteri ve iletişim bilgilerinin kaydedilmesi
- Masa kapasitesi kontrolü
- Tarih ve saat doğrulaması
- İki saatlik rezervasyon çakışma kontrolü

### 📋 Menü ve Alerjen Yönetimi
- 17 farklı menü ürünü
- Ana yemek, çorba, salata, tatlı ve içecek kategorileri
- Ürün arama ve kategori filtreleme
- Ürün içeriklerinin görüntülenmesi
- Alerjen bilgilerinin gösterilmesi

### 👨‍🍳 Sipariş ve Mutfak Yönetimi
- Masaya özel sipariş oluşturma
- Ürün ve adet seçimi
- Otomatik fiyat hesaplama
- Siparişlerin mutfak ekranına aktarılması
- Sipariş durumlarının takip edilmesi

**Sipariş akışı:**

Bekliyor → Hazırlanıyor → Hazır → Teslim Edildi → Ödendi

### 💳 Hesap Bölme (Split Bill)
- Hesabın kişiler arasında eşit bölünmesi
- Ürün bazlı hesap bölme
- Kuruş farklarının hesaplanması
- Dağıtılmamış tutarın kontrol edilmesi
- Ödeme onayı ve masanın boşaltılması

Ödeme işlemleri eğitim amaçlı simülasyon olarak gerçekleştirilmektedir.

## 🧩 Nesne Tabanlı Programlama

Projede nesne tabanlı programlamanın dört temel prensibi uygulanmıştır.

| Prensip | Projedeki Kullanımı |
|---|---|
| Kapsülleme (Encapsulation) | Private set özellikleri ve kontrollü durum değiştirme metotları |
| Kalıtım (Inheritance) | MenuUrunu ve Alerjen sınıflarından türetilen alt sınıflar |
| Soyutlama (Abstraction) | Abstract sınıflar ve abstract metotlar |
| Çok Biçimlilik (Polymorphism) | Override edilen kategori ve alerjen metotları |

Ayrıca constructor, enum, List, Dictionary, LINQ, lambda ifadeleri, exception handling ve event yönetimi kullanılmıştır.

## 🛠️ Kullanılan Teknolojiler

- C#
- .NET 10
- Windows Forms
- Visual Studio 2026
- Microsoft SQL Server LocalDB
- Microsoft.Data.SqlClient
- SQL Server Management Studio (SSMS)

## 🗄️ Veritabanı Yapısı

Proje, RestoranDB isimli ilişkisel veritabanını kullanmaktadır.

| Tablo | Açıklama |
|---|---|
| Masalar | Masa bilgileri ve durumları |
| Rezervasyonlar | Müşteri rezervasyonları |
| MenuUrunleri | Menü ürünleri ve fiyatları |
| Icerikler | Ürün içerikleri |
| Alerjenler | Ürün alerjenleri |
| Siparisler | Sipariş bilgileri ve durumları |
| SiparisKalemleri | Sipariş ürünleri, adetleri ve fiyatları |

Veritabanı işlemlerinde Primary Key, Foreign Key, CRUD, parametreli SQL sorguları ve Transaction yapıları kullanılmaktadır.

## 📂 Proje Dosyaları

| Dosya | Görevi |
|---|---|
| Form1.cs | Ana kontrol paneli |
| Masa.cs | Masa nesnesi ve durum yönetimi |
| Rezervasyon.cs | Rezervasyon veri modeli |
| RezervasyonForm.cs | Rezervasyon oluşturma |
| RezervasyonListesiForm.cs | Rezervasyon listeleme ve iptal |
| MenuUrunu.cs | Soyut menü ürün sınıfı |
| MenuKategorileri.cs | Menü kategorileri ve kalıtım |
| Alerjen.cs | Alerjen sınıf hiyerarşisi |
| MenuForm.cs | Menü arayüzü |
| Siparis.cs | Sipariş yönetimi |
| SiparisKalemi.cs | Sipariş kalemleri |
| SiparisForm.cs | Sipariş oluşturma |
| MutfakForm.cs | Mutfak yönetimi |
| HesapBolme.cs | Hesap bölme algoritmaları |
| HesapForm.cs | Hesap ve ödeme yönetimi |
| Veritabani.cs | SQL Server bağlantısı ve veri işlemleri |
| RestoranDB.sql | Veritabanı kurulum betiği |

## 🚀 Kurulum ve Çalıştırma

### 1. Gerekli Programlar

- [Visual Studio](https://visualstudio.microsoft.com/tr/downloads/)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server Express](https://www.microsoft.com/tr-tr/sql-server/sql-server-downloads)
- [SQL Server Management Studio](https://learn.microsoft.com/tr-tr/ssms/install/install)

Visual Studio kurulumu sırasında .NET masaüstü geliştirme iş yükünü ve SQL Server LocalDB bileşenini yükleyiniz.

### 2. Projeyi İndirme

GitHub sayfasındaki Code → Download ZIP seçeneği ile projeyi indiriniz ve ZIP dosyasını bir klasöre çıkartınız.

### 3. Veritabanı Kurulumu

1. SQL Server Management Studio programını açınız.
2. Sunucu adı olarak `(localdb)\MSSQLLocalDB` yazınız.
3. Windows Authentication seçeneği ile bağlantı kurunuz.
4. Proje içerisindeki RestoranDB.sql dosyasını SSMS ile açınız.
5. F5 veya Execute butonu ile SQL betiğini çalıştırınız.
6. RestoranDB veritabanının ve tablolarının oluşturulduğunu kontrol ediniz.

Kurulum betiğini mevcut verilerinizi içeren bir veritabanında çalıştırmadan önce içeriğini inceleyiniz. Temiz bir kurulum ortamı kullanılması önerilir.

### 4. Uygulamayı Başlatma

1. RestoranYonetimSistemi.slnx dosyasını Visual Studio ile açınız.
2. NuGet paketlerini geri yükleyiniz.
3. Ctrl + Shift + B ile projeyi derleyiniz.
4. F5 tuşuna basarak uygulamayı başlatınız.

## 📸 Uygulama Ekran Görüntüleri

### Ana Kontrol Paneli
![Ana Sayfa](screenshots/anasayfa.png.png)

### Masa Rezervasyonu
![Rezervasyon](screenshots/rezervasyon.png.png)

### Rezervasyon Listesi
![Rezervasyon Listesi](screenshots/rezervasyonlistesi.png.png)

### Restoran Menüsü
![Menü](screenshots/menu.png.png)

### Sipariş Yönetimi
![Sipariş](screenshots/siparis.png.png)

### Mutfak Ekranı
![Mutfak](screenshots/mutfak.png.png)

### Hesap Bölme ve Ödeme
![Hesap Bölme](screenshots/hesap.png.png)

## 🎓 Akademik Proje

**Ders:** Nesne Tabanlı Programlama

**Grup:** 7A

**Proje:** Masa, Menü ve Masa Sipariş Yönetimi

Bu proje, nesne tabanlı programlama prensiplerinin ve ilişkisel veritabanı yönetiminin gerçek bir restoran senaryosu üzerinden uygulanması amacıyla geliştirilmiştir.
