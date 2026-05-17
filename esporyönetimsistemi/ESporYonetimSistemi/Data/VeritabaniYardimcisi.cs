using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ESporYonetimSistemi.Data
{
    /// <summary>
    /// Tek noktadan veritabanı erişimi. Tüm sorgular parametreli (SQL injection koruması).
    /// </summary>
    public static class VeritabaniYardimcisi
    {
        public static string BaglantiCumlesi =>
            ConfigurationManager.ConnectionStrings["ESporDb"].ConnectionString;

        public static SqlConnection BaglantiAc()
        {
            var conn = new SqlConnection(BaglantiCumlesi);
            conn.Open();
            return conn;
        }

        // ----------------------------------------------------------
        // İlk açılışta veritabanı + tabloları kontrol et / oluştur
        // ----------------------------------------------------------
        public static void VeritabaniniHazirla()
        {
            // 1) master'a bağlanıp veritabanı var mı kontrol et
            var builder = new SqlConnectionStringBuilder(BaglantiCumlesi);
            string hedefDb = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var conn = new SqlConnection(builder.ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = @db) " +
                        "EXEC('CREATE DATABASE [' + @db + ']')";
                    cmd.Parameters.AddWithValue("@db", hedefDb);
                    cmd.ExecuteNonQuery();
                }
            }

            // 2) Hedef veritabanına bağlan ve tabloları oluştur
            using (var conn = BaglantiAc())
            {
                TabloOlustur(conn);
                VarsayilanAdminEkle(conn);
                OrnekVeriEkle(conn);
            }
        }

        private static void TabloOlustur(SqlConnection conn)
        {
            string[] komutlar =
            {
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Kullanicilar' AND xtype='U')
                  CREATE TABLE Kullanicilar (
                      Id INT IDENTITY(1,1) PRIMARY KEY,
                      KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
                      SifreHash NVARCHAR(128) NOT NULL,
                      AdSoyad NVARCHAR(100) NOT NULL,
                      Email NVARCHAR(100) NULL,
                      Rol NVARCHAR(20) NOT NULL DEFAULT 'Kullanici',
                      KayitTarihi DATETIME NOT NULL DEFAULT GETDATE(),
                      Aktif BIT NOT NULL DEFAULT 1
                  )",

                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Takimlar' AND xtype='U')
                  CREATE TABLE Takimlar (
                      Id INT IDENTITY(1,1) PRIMARY KEY,
                      TakimAdi NVARCHAR(100) NOT NULL UNIQUE,
                      KisaAd NVARCHAR(20) NULL,
                      Ulke NVARCHAR(50) NULL,
                      KurulusTarihi DATE NULL,
                      Aciklama NVARCHAR(500) NULL,
                      Logo VARBINARY(MAX) NULL,
                      OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE()
                  )",

                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Oyuncular' AND xtype='U')
                  CREATE TABLE Oyuncular (
                      Id INT IDENTITY(1,1) PRIMARY KEY,
                      AdSoyad NVARCHAR(100) NOT NULL,
                      Nickname NVARCHAR(50) NOT NULL,
                      TakimId INT NULL,
                      Pozisyon NVARCHAR(50) NULL,
                      DogumTarihi DATE NULL,
                      Ulke NVARCHAR(50) NULL,
                      Maas DECIMAL(18,2) NULL,
                      SozlesmeBitis DATE NULL,
                      Aktif BIT NOT NULL DEFAULT 1,
                      OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE(),
                      CONSTRAINT FK_Oyuncu_Takim FOREIGN KEY (TakimId)
                          REFERENCES Takimlar(Id) ON DELETE SET NULL
                  )",

                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Turnuvalar' AND xtype='U')
                  CREATE TABLE Turnuvalar (
                      Id INT IDENTITY(1,1) PRIMARY KEY,
                      TurnuvaAdi NVARCHAR(150) NOT NULL,
                      Oyun NVARCHAR(50) NOT NULL,
                      Format NVARCHAR(50) NULL,
                      BaslangicTarihi DATE NOT NULL,
                      BitisTarihi DATE NULL,
                      OdulHavuzu DECIMAL(18,2) NULL,
                      MaxTakimSayisi INT NULL,
                      Sehir NVARCHAR(50) NULL,
                      Durum NVARCHAR(20) NOT NULL DEFAULT 'Planlandi',
                      Aciklama NVARCHAR(500) NULL,
                      OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE()
                  )",

                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TurnuvaKatilimlar' AND xtype='U')
                  CREATE TABLE TurnuvaKatilimlar (
                      Id INT IDENTITY(1,1) PRIMARY KEY,
                      TurnuvaId INT NOT NULL,
                      TakimId INT NOT NULL,
                      KatilimTarihi DATETIME NOT NULL DEFAULT GETDATE(),
                      CONSTRAINT FK_Katilim_Turnuva FOREIGN KEY (TurnuvaId)
                          REFERENCES Turnuvalar(Id) ON DELETE CASCADE,
                      CONSTRAINT FK_Katilim_Takim FOREIGN KEY (TakimId)
                          REFERENCES Takimlar(Id) ON DELETE CASCADE,
                      CONSTRAINT UQ_TurnuvaTakim UNIQUE (TurnuvaId, TakimId)
                  )",

                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Maclar' AND xtype='U')
                  CREATE TABLE Maclar (
                      Id INT IDENTITY(1,1) PRIMARY KEY,
                      TurnuvaId INT NOT NULL,
                      EvSahibiTakimId INT NOT NULL,
                      DeplasmanTakimId INT NOT NULL,
                      MacTarihi DATETIME NOT NULL,
                      EvSahibiSkor INT NULL,
                      DeplasmanSkor INT NULL,
                      KazananTakimId INT NULL,
                      Asama NVARCHAR(50) NULL,
                      Durum NVARCHAR(20) NOT NULL DEFAULT 'Planlandi',
                      Notlar NVARCHAR(500) NULL,
                      CONSTRAINT FK_Mac_Turnuva FOREIGN KEY (TurnuvaId)
                          REFERENCES Turnuvalar(Id) ON DELETE CASCADE,
                      CONSTRAINT FK_Mac_EvSahibi FOREIGN KEY (EvSahibiTakimId)
                          REFERENCES Takimlar(Id),
                      CONSTRAINT FK_Mac_Deplasman FOREIGN KEY (DeplasmanTakimId)
                          REFERENCES Takimlar(Id),
                      CONSTRAINT FK_Mac_Kazanan FOREIGN KEY (KazananTakimId)
                          REFERENCES Takimlar(Id)
                  )"
            };

            foreach (var komut in komutlar)
            {
                using (var cmd = new SqlCommand(komut, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        private static void VarsayilanAdminEkle(SqlConnection conn)
        {
            const string sql =
                @"IF NOT EXISTS (SELECT * FROM Kullanicilar WHERE KullaniciAdi = 'admin')
                  INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, AdSoyad, Email, Rol)
                  VALUES ('admin', @hash, 'Sistem Yöneticisi', 'admin@espor.com', 'Admin')";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hash", SifreYardimcisi.Hashle("admin123"));
                cmd.ExecuteNonQuery();
            }
        }

        private static void OrnekVeriEkle(SqlConnection conn)
        {
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Takimlar", conn))
            {
                if ((int)cmd.ExecuteScalar() > 0) return;
            }

            var ornekler = new[]
            {
                "INSERT INTO Takimlar (TakimAdi, KisaAd, Ulke, KurulusTarihi, Aciklama) VALUES ('Galakticos', 'GAL', 'Türkiye', '2017-01-01', 'TR Şampiyonluk Ligi takımı')",
                "INSERT INTO Takimlar (TakimAdi, KisaAd, Ulke, KurulusTarihi, Aciklama) VALUES ('Fenerbahçe Espor', 'FB', 'Türkiye', '2010-01-01', 'Fenerbahçe SK e-spor')",
                "INSERT INTO Takimlar (TakimAdi, KisaAd, Ulke, KurulusTarihi, Aciklama) VALUES ('Beşiktaş Espor', 'BJK', 'Türkiye', '2015-01-01', 'Beşiktaş JK e-spor')",
                "INSERT INTO Takimlar (TakimAdi, KisaAd, Ulke, KurulusTarihi, Aciklama) VALUES ('Team Liquid', 'TL', 'ABD', '2000-01-01', 'Uluslararası takım')",
                "INSERT INTO Takimlar (TakimAdi, KisaAd, Ulke, KurulusTarihi, Aciklama) VALUES ('G2 Esports', 'G2', 'Almanya', '2014-01-01', 'Avrupa LEC takımı')",
                "INSERT INTO Takimlar (TakimAdi, KisaAd, Ulke, KurulusTarihi, Aciklama) VALUES ('T1', 'T1', 'Kore', '2002-01-01', 'Kore LCK - Faker takımı')"
            };
            foreach (var sql in ornekler)
                using (var cmd = new SqlCommand(sql, conn))
                    cmd.ExecuteNonQuery();

            var oyuncular = new[]
            {
                "INSERT INTO Oyuncular (AdSoyad, Nickname, TakimId, Pozisyon, Ulke) VALUES ('Lee Sang-hyeok', 'Faker', 6, 'Mid', 'Kore')",
                "INSERT INTO Oyuncular (AdSoyad, Nickname, TakimId, Pozisyon, Ulke) VALUES ('Martin Larsson', 'Rekkles', 5, 'ADC', 'İsveç')",
                "INSERT INTO Oyuncular (AdSoyad, Nickname, TakimId, Pozisyon, Ulke) VALUES ('Berke Demir', 'Thaldrin', 1, 'Top', 'Türkiye')",
                "INSERT INTO Oyuncular (AdSoyad, Nickname, TakimId, Pozisyon, Ulke) VALUES ('Doğukan Balaban', 'Doss', 1, 'Support', 'Türkiye')",
                "INSERT INTO Oyuncular (AdSoyad, Nickname, TakimId, Pozisyon, Ulke) VALUES ('Bahadır Çolak', 'Padden', 2, 'Mid', 'Türkiye')"
            };
            foreach (var sql in oyuncular)
                using (var cmd = new SqlCommand(sql, conn))
                    cmd.ExecuteNonQuery();

            var turnuvalar = new[]
            {
                "INSERT INTO Turnuvalar (TurnuvaAdi, Oyun, Format, BaslangicTarihi, BitisTarihi, OdulHavuzu, MaxTakimSayisi, Sehir, Durum, Aciklama) VALUES ('Şampiyonluk Ligi 2026 Yaz', 'League of Legends', 'Round Robin', '2026-06-01', '2026-08-30', 1000000, 10, 'İstanbul', 'Planlandi', 'Türkiye LoL ligi')",
                "INSERT INTO Turnuvalar (TurnuvaAdi, Oyun, Format, BaslangicTarihi, BitisTarihi, OdulHavuzu, MaxTakimSayisi, Sehir, Durum, Aciklama) VALUES ('Worlds 2026', 'League of Legends', 'Single Elimination', '2026-10-01', '2026-11-15', 5000000, 16, 'Berlin', 'Planlandi', 'Dünya Şampiyonası')"
            };
            foreach (var sql in turnuvalar)
                using (var cmd = new SqlCommand(sql, conn))
                    cmd.ExecuteNonQuery();
        }

        // ----------------------------------------------------------
        // Genel yardımcılar
        // ----------------------------------------------------------
        public static DataTable Sorgula(string sql, params SqlParameter[] parametreler)
        {
            using (var conn = BaglantiAc())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null) cmd.Parameters.AddRange(parametreler);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public static int Calistir(string sql, params SqlParameter[] parametreler)
        {
            using (var conn = BaglantiAc())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null) cmd.Parameters.AddRange(parametreler);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object TekDeger(string sql, params SqlParameter[] parametreler)
        {
            using (var conn = BaglantiAc())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null) cmd.Parameters.AddRange(parametreler);
                return cmd.ExecuteScalar();
            }
        }

        public static SqlParameter P(string ad, object deger)
        {
            return new SqlParameter(ad, deger ?? DBNull.Value);
        }
    }
}
