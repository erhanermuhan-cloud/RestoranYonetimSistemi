-- Restoran Yönetim Sistemi | 7A
-- Temiz kurulum: müşteri, rezervasyon ve sipariş geçmişi içermez.
-- Yedekteki tablo adları ve proje menü verileri temel alınmıştır.
-- Mevcut RestoranDB veritabanını silmez veya değiştirmez.
-- SQL Server / SSMS: betiğin tamamını çalıştırın.
USE master;
GO
DROP TABLE IF EXISTS #RestoranKurulum;
CREATE TABLE #RestoranKurulum (Yeni BIT NOT NULL);
IF DB_ID(N'RestoranDB') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE RestoranDB');
    INSERT INTO #RestoranKurulum VALUES (1);
END
ELSE
    INSERT INTO #RestoranKurulum VALUES (0);
GO
-- Aşağıdaki bölüm yalnızca boş ve yeni bir RestoranDB üzerinde çalışır.
USE RestoranDB;
GO
SET XACT_ABORT ON;
BEGIN TRY
    IF NOT EXISTS (SELECT 1 FROM #RestoranKurulum WHERE Yeni = 1)
        THROW 50001, N'RestoranDB zaten mevcut. Mevcut veritabanı değiştirilmedi.', 1;
    IF EXISTS (SELECT 1 FROM sys.tables)
        THROW 50002, N'Veritabanı boş değil. Kurulum durduruldu.', 1;
    BEGIN TRANSACTION;
    CREATE TABLE dbo.Masalar (
        MasaNo INT PRIMARY KEY,
        Kapasite INT NOT NULL CHECK (Kapasite > 0),
        Durum NVARCHAR(20) NOT NULL DEFAULT N'Bos'
    );
    CREATE TABLE dbo.Rezervasyonlar (
        RezervasyonId INT IDENTITY(1,1) PRIMARY KEY,
        MusteriAdi NVARCHAR(100) NOT NULL,
        Telefon NVARCHAR(11) NOT NULL,
        TarihSaat DATETIME2 NOT NULL,
        KisiSayisi INT NOT NULL CHECK (KisiSayisi > 0),
        MasaNo INT NOT NULL REFERENCES dbo.Masalar(MasaNo),
        Notlar NVARCHAR(500) NULL
    );
    CREATE TABLE dbo.MenuUrunleri (
        UrunId INT PRIMARY KEY,
        Ad NVARCHAR(100) NOT NULL,
        Fiyat DECIMAL(18,2) NOT NULL CHECK (Fiyat >= 0),
        Kategori NVARCHAR(50) NOT NULL
    );
    CREATE TABLE dbo.Icerikler (
        IcerikId INT IDENTITY(1,1) PRIMARY KEY,
        UrunId INT NOT NULL REFERENCES dbo.MenuUrunleri(UrunId),
        IcerikAdi NVARCHAR(100) NOT NULL
    );
    CREATE TABLE dbo.Alerjenler (
        AlerjenId INT IDENTITY(1,1) PRIMARY KEY,
        UrunId INT NOT NULL REFERENCES dbo.MenuUrunleri(UrunId),
        AlerjenAdi NVARCHAR(100) NOT NULL,
        AlerjenGrubu NVARCHAR(100) NOT NULL
    );
    CREATE TABLE dbo.Siparisler (
        SiparisId INT IDENTITY(1,1) PRIMARY KEY,
        MasaNo INT NOT NULL REFERENCES dbo.Masalar(MasaNo),
        TarihSaat DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        Durum NVARCHAR(20) NOT NULL DEFAULT N'Bekliyor'
    );
    CREATE TABLE dbo.SiparisKalemleri (
        KalemId INT IDENTITY(1,1) PRIMARY KEY,
        SiparisId INT NOT NULL REFERENCES dbo.Siparisler(SiparisId),
        UrunId INT NOT NULL REFERENCES dbo.MenuUrunleri(UrunId),
        Adet INT NOT NULL CHECK (Adet > 0),
        BirimFiyat DECIMAL(18,2) NOT NULL CHECK (BirimFiyat >= 0),
        ToplamFiyat AS (Adet * BirimFiyat) PERSISTED
    );

    INSERT INTO dbo.Masalar (MasaNo, Kapasite, Durum) VALUES
        (1, 4, N'Bos'),
        (2, 4, N'Bos'),
        (3, 4, N'Bos'),
        (4, 4, N'Bos'),
        (5, 4, N'Bos'),
        (6, 4, N'Bos'),
        (7, 4, N'Bos'),
        (8, 4, N'Bos'),
        (9, 4, N'Bos'),
        (10, 4, N'Bos'),
        (11, 4, N'Bos'),
        (12, 4, N'Bos');

    INSERT INTO dbo.MenuUrunleri (UrunId, Ad, Fiyat, Kategori) VALUES
        (1, N'Mercimek Çorbası', 90.00, N'Çorba'),
        (2, N'Ezogelin Çorbası', 100.00, N'Çorba'),
        (3, N'Adana Kebap', 320.00, N'Ana Yemek'),
        (4, N'İskender Kebap', 350.00, N'Ana Yemek'),
        (5, N'Izgara Tavuk', 250.00, N'Ana Yemek'),
        (6, N'Karışık Pizza', 280.00, N'Ana Yemek'),
        (7, N'Hamburger', 260.00, N'Ana Yemek'),
        (8, N'Çoban Salata', 110.00, N'Salata'),
        (9, N'Sezar Salata', 180.00, N'Salata'),
        (10, N'Baklava', 150.00, N'Tatlı'),
        (11, N'Sütlaç', 120.00, N'Tatlı'),
        (12, N'Künefe', 170.00, N'Tatlı'),
        (13, N'Çay', 30.00, N'İçecek'),
        (14, N'Türk Kahvesi', 65.00, N'İçecek'),
        (15, N'Ayran', 45.00, N'İçecek'),
        (16, N'Limonata', 75.00, N'İçecek'),
        (17, N'Su', 20.00, N'İçecek');

    INSERT INTO dbo.Icerikler (UrunId, IcerikAdi) VALUES
        (1, N'Mercimek'),
        (1, N'Soğan'),
        (1, N'Tereyağı'),
        (1, N'Un'),
        (2, N'Mercimek'),
        (2, N'Bulgur'),
        (2, N'Pirinç'),
        (3, N'Kıyma'),
        (3, N'Biber'),
        (3, N'Baharat'),
        (3, N'Lavaş'),
        (4, N'Döner'),
        (4, N'Yoğurt'),
        (4, N'Pide'),
        (4, N'Tereyağı'),
        (5, N'Tavuk'),
        (5, N'Zeytinyağı'),
        (5, N'Baharat'),
        (6, N'Un'),
        (6, N'Peynir'),
        (6, N'Sucuk'),
        (6, N'Domates'),
        (7, N'Ekmek'),
        (7, N'Köfte'),
        (7, N'Peynir'),
        (7, N'Susam'),
        (8, N'Domates'),
        (8, N'Salatalık'),
        (8, N'Soğan'),
        (9, N'Marul'),
        (9, N'Tavuk'),
        (9, N'Peynir'),
        (9, N'Kruton'),
        (10, N'Yufka'),
        (10, N'Fıstık'),
        (10, N'Tereyağı'),
        (10, N'Şeker'),
        (11, N'Süt'),
        (11, N'Pirinç'),
        (11, N'Şeker'),
        (12, N'Kadayıf'),
        (12, N'Peynir'),
        (12, N'Tereyağı'),
        (13, N'Çay'),
        (13, N'Su'),
        (14, N'Kahve'),
        (14, N'Su'),
        (15, N'Yoğurt'),
        (15, N'Su'),
        (15, N'Tuz'),
        (16, N'Limon'),
        (16, N'Su'),
        (16, N'Şeker'),
        (17, N'Su');

    INSERT INTO dbo.Alerjenler (UrunId, AlerjenAdi, AlerjenGrubu) VALUES
        (1, N'Süt', N'Süt ve Süt Ürünleri'),
        (1, N'Gluten', N'Tahıllar'),
        (2, N'Gluten', N'Tahıllar'),
        (3, N'Gluten', N'Tahıllar'),
        (4, N'Gluten', N'Tahıllar'),
        (4, N'Süt', N'Süt ve Süt Ürünleri'),
        (6, N'Gluten', N'Tahıllar'),
        (6, N'Süt', N'Süt ve Süt Ürünleri'),
        (7, N'Gluten', N'Tahıllar'),
        (7, N'Süt', N'Süt ve Süt Ürünleri'),
        (7, N'Susam', N'Tohumlar'),
        (9, N'Süt', N'Süt ve Süt Ürünleri'),
        (9, N'Gluten', N'Tahıllar'),
        (10, N'Gluten', N'Tahıllar'),
        (10, N'Antep Fıstığı', N'Sert Kabuklu Yemişler'),
        (10, N'Süt', N'Süt ve Süt Ürünleri'),
        (11, N'Süt', N'Süt ve Süt Ürünleri'),
        (12, N'Gluten', N'Tahıllar'),
        (12, N'Süt', N'Süt ve Süt Ürünleri'),
        (15, N'Süt', N'Süt ve Süt Ürünleri');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
DROP TABLE IF EXISTS #RestoranKurulum;
GO
-- Kurulum kontrolü
SELECT N'Masalar' AS TabloAdi, COUNT(*) AS KayitSayisi FROM dbo.Masalar
UNION ALL
SELECT N'MenuUrunleri' AS TabloAdi, COUNT(*) AS KayitSayisi FROM dbo.MenuUrunleri
UNION ALL
SELECT N'Icerikler' AS TabloAdi, COUNT(*) AS KayitSayisi FROM dbo.Icerikler
UNION ALL
SELECT N'Alerjenler' AS TabloAdi, COUNT(*) AS KayitSayisi FROM dbo.Alerjenler
UNION ALL
SELECT N'Rezervasyonlar' AS TabloAdi, COUNT(*) AS KayitSayisi FROM dbo.Rezervasyonlar
UNION ALL
SELECT N'Siparisler' AS TabloAdi, COUNT(*) AS KayitSayisi FROM dbo.Siparisler
UNION ALL
SELECT N'SiparisKalemleri' AS TabloAdi, COUNT(*) AS KayitSayisi FROM dbo.SiparisKalemleri;
GO
