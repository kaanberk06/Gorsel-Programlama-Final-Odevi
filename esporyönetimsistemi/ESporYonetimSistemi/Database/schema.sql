-- ===============================================================
-- E-Spor Takım ve Turnuva Yönetim Sistemi - Veritabanı Şeması
-- LocalDB / SQL Server uyumlu
-- ===============================================================

-- Veritabanını oluştur (yoksa)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ESporYonetimDb')
BEGIN
    CREATE DATABASE ESporYonetimDb;
END
GO

USE ESporYonetimDb;
GO

-- ---------------------------------------------------------------
-- Kullanicilar
-- ---------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Kullanicilar' AND xtype='U')
BEGIN
    CREATE TABLE Kullanicilar (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        KullaniciAdi    NVARCHAR(50)  NOT NULL UNIQUE,
        SifreHash       NVARCHAR(128) NOT NULL,
        AdSoyad         NVARCHAR(100) NOT NULL,
        Email           NVARCHAR(100) NULL,
        Rol             NVARCHAR(20)  NOT NULL DEFAULT 'Kullanici', -- 'Admin' veya 'Kullanici'
        KayitTarihi     DATETIME      NOT NULL DEFAULT GETDATE(),
        Aktif           BIT           NOT NULL DEFAULT 1
    );
END
GO

-- ---------------------------------------------------------------
-- Takimlar
-- ---------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Takimlar' AND xtype='U')
BEGIN
    CREATE TABLE Takimlar (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        TakimAdi        NVARCHAR(100) NOT NULL UNIQUE,
        KisaAd          NVARCHAR(20)  NULL,
        Ulke            NVARCHAR(50)  NULL,
        KurulusTarihi   DATE          NULL,
        Aciklama        NVARCHAR(500) NULL,
        Logo            VARBINARY(MAX) NULL,
        OlusturmaTarihi DATETIME      NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ---------------------------------------------------------------
-- Oyuncular
-- ---------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Oyuncular' AND xtype='U')
BEGIN
    CREATE TABLE Oyuncular (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        AdSoyad         NVARCHAR(100) NOT NULL,
        Nickname        NVARCHAR(50)  NOT NULL,
        TakimId         INT           NULL,
        Pozisyon        NVARCHAR(50)  NULL, -- Top, Jungle, Mid, ADC, Support vb.
        DogumTarihi     DATE          NULL,
        Ulke            NVARCHAR(50)  NULL,
        Maas            DECIMAL(18,2) NULL,
        SozlesmeBitis   DATE          NULL,
        Aktif           BIT           NOT NULL DEFAULT 1,
        OlusturmaTarihi DATETIME      NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Oyuncu_Takim FOREIGN KEY (TakimId)
            REFERENCES Takimlar(Id) ON DELETE SET NULL
    );
END
GO

-- ---------------------------------------------------------------
-- Turnuvalar
-- ---------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Turnuvalar' AND xtype='U')
BEGIN
    CREATE TABLE Turnuvalar (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        TurnuvaAdi      NVARCHAR(150) NOT NULL,
        Oyun            NVARCHAR(50)  NOT NULL, -- LoL, CS2, Valorant vb.
        Format          NVARCHAR(50)  NULL,     -- Single Elimination, Round Robin vb.
        BaslangicTarihi DATE          NOT NULL,
        BitisTarihi     DATE          NULL,
        OdulHavuzu      DECIMAL(18,2) NULL,
        MaxTakimSayisi  INT           NULL,
        Sehir           NVARCHAR(50)  NULL,
        Durum           NVARCHAR(20)  NOT NULL DEFAULT 'Planlandi', -- Planlandi, Devam, Tamamlandi, Iptal
        Aciklama        NVARCHAR(500) NULL,
        OlusturmaTarihi DATETIME      NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ---------------------------------------------------------------
-- TurnuvaKatilimlar (Turnuvaya katılan takımlar - N:N)
-- ---------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TurnuvaKatilimlar' AND xtype='U')
BEGIN
    CREATE TABLE TurnuvaKatilimlar (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        TurnuvaId       INT NOT NULL,
        TakimId         INT NOT NULL,
        KatilimTarihi   DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Katilim_Turnuva FOREIGN KEY (TurnuvaId)
            REFERENCES Turnuvalar(Id) ON DELETE CASCADE,
        CONSTRAINT FK_Katilim_Takim FOREIGN KEY (TakimId)
            REFERENCES Takimlar(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_TurnuvaTakim UNIQUE (TurnuvaId, TakimId)
    );
END
GO

-- ---------------------------------------------------------------
-- Maclar
-- ---------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Maclar' AND xtype='U')
BEGIN
    CREATE TABLE Maclar (
        Id                  INT IDENTITY(1,1) PRIMARY KEY,
        TurnuvaId           INT NOT NULL,
        EvSahibiTakimId     INT NOT NULL,
        DeplasmanTakimId    INT NOT NULL,
        MacTarihi           DATETIME NOT NULL,
        EvSahibiSkor        INT NULL,
        DeplasmanSkor       INT NULL,
        KazananTakimId      INT NULL,
        Asama               NVARCHAR(50) NULL, -- Grup, Çeyrek Final, Yarı Final, Final vb.
        Durum               NVARCHAR(20) NOT NULL DEFAULT 'Planlandi', -- Planlandi, Oynandi, Iptal
        Notlar              NVARCHAR(500) NULL,
        CONSTRAINT FK_Mac_Turnuva FOREIGN KEY (TurnuvaId)
            REFERENCES Turnuvalar(Id) ON DELETE CASCADE,
        CONSTRAINT FK_Mac_EvSahibi FOREIGN KEY (EvSahibiTakimId)
            REFERENCES Takimlar(Id),
        CONSTRAINT FK_Mac_Deplasman FOREIGN KEY (DeplasmanTakimId)
            REFERENCES Takimlar(Id),
        CONSTRAINT FK_Mac_Kazanan FOREIGN KEY (KazananTakimId)
            REFERENCES Takimlar(Id)
    );
END
GO

-- ---------------------------------------------------------------
-- Varsayılan admin kullanıcı (admin / admin123)
-- SHA256("admin123") = 240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9
-- ---------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM Kullanicilar WHERE KullaniciAdi = 'admin')
BEGIN
    INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, AdSoyad, Email, Rol)
    VALUES ('admin',
            '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9',
            'Sistem Yöneticisi',
            'admin@espor.com',
            'Admin');
END
GO

-- ---------------------------------------------------------------
-- Örnek veriler (opsiyonel)
-- ---------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM Takimlar)
BEGIN
    INSERT INTO Takimlar (TakimAdi, KisaAd, Ulke, KurulusTarihi, Aciklama) VALUES
        ('Galakticos', 'GAL', 'Türkiye', '2017-01-01', 'Türkiye Şampiyonluk Ligi takımı'),
        ('Fenerbahçe Espor', 'FB', 'Türkiye', '2010-01-01', 'Fenerbahçe SK e-spor takımı'),
        ('Beşiktaş Espor', 'BJK', 'Türkiye', '2015-01-01', 'Beşiktaş JK e-spor takımı'),
        ('Team Liquid', 'TL', 'ABD', '2000-01-01', 'Çok şampiyonalı uluslararası takım'),
        ('G2 Esports', 'G2', 'Almanya', '2014-01-01', 'Avrupa LEC takımı'),
        ('T1', 'T1', 'Kore', '2002-01-01', 'Kore LCK takımı - Faker''ın takımı');
END
GO

IF NOT EXISTS (SELECT * FROM Oyuncular)
BEGIN
    INSERT INTO Oyuncular (AdSoyad, Nickname, TakimId, Pozisyon, Ulke) VALUES
        ('Lee Sang-hyeok', 'Faker', 6, 'Mid', 'Kore'),
        ('Martin Larsson', 'Rekkles', 5, 'ADC', 'İsveç'),
        ('Berke Demir', 'Thaldrin', 1, 'Top', 'Türkiye'),
        ('Doğukan Balaban', 'Doss', 1, 'Support', 'Türkiye'),
        ('Bahadır Çolak', 'Padden', 2, 'Mid', 'Türkiye');
END
GO

IF NOT EXISTS (SELECT * FROM Turnuvalar)
BEGIN
    INSERT INTO Turnuvalar (TurnuvaAdi, Oyun, Format, BaslangicTarihi, BitisTarihi, OdulHavuzu, MaxTakimSayisi, Sehir, Durum, Aciklama) VALUES
        ('Şampiyonluk Ligi 2026 Yaz', 'League of Legends', 'Round Robin', '2026-06-01', '2026-08-30', 1000000, 10, 'İstanbul', 'Planlandi', 'Türkiye''nin en büyük LoL ligi'),
        ('Worlds 2026', 'League of Legends', 'Single Elimination', '2026-10-01', '2026-11-15', 5000000, 16, 'Berlin', 'Planlandi', 'Dünya Şampiyonası');
END
GO

PRINT 'Veritabanı hazır.';
