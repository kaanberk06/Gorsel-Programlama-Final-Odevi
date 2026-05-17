using System;
using System.Drawing;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;

namespace ESporYonetimSistemi.Forms
{
    public class AnaForm : Form
    {
        private Panel pnlMenu;
        private Panel pnlIcerik;
        private FlowLayoutPanel flowKartlar;
        private Label lblTakimSayisi;
        private Label lblOyuncuSayisi;
        private Label lblTurnuvaSayisi;
        private Label lblMacSayisi;

        public AnaForm()
        {
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "E-Spor Yönetim Sistemi";
            Size = new Size(1366, 768);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.ArkaPlan;
            ForeColor = Tema.Metin;
            Font = Tema.NormalFont;
            MinimumSize = new Size(1024, 640);
            WindowState = FormWindowState.Maximized;

            // ---- Sağ içerik paneli (önce eklenir - Fill için) ----
            pnlIcerik = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                AutoScroll = true
            };
            Controls.Add(pnlIcerik);

            // ---- Sol menü paneli (sonra eklenir - sol kenarı kapsar) ----
            pnlMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Tema.Panel
            };
            Controls.Add(pnlMenu);

            // Menü kontrolleri (alttan üste yığılır)
            MenuButonEkle("Çıkış Yap", CikisYap, true);
            MenuButonEkle("Hakkında", Hakkinda);
            if (Oturum.AdminMi)
                MenuButonEkle("Kullanıcılar", () => IcerikGetir(new KullaniciForm()));
            MenuButonEkle("Maçlar", () => IcerikGetir(new MacForm()));
            MenuButonEkle("Turnuvalar", () => IcerikGetir(new TurnuvaForm()));
            MenuButonEkle("Oyuncular", () => IcerikGetir(new OyuncuForm()));
            MenuButonEkle("Takımlar", () => IcerikGetir(new TakimForm()));
            MenuButonEkle("Ana Sayfa", AnaSayfayiGoster);

            // Kullanıcı bilgi (menü tepesinde)
            var lblKullaniciBilgi = new Label
            {
                Text = $"  {Oturum.AktifKullanici?.AdSoyad}\n  ({Oturum.AktifKullanici?.Rol})",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.Metin,
                BackColor = Tema.PanelAcik,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 5, 5, 5)
            };
            pnlMenu.Controls.Add(lblKullaniciBilgi);

            // Logo alanı (en üstte)
            var pnlLogo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Tema.Vurgu
            };
            pnlMenu.Controls.Add(pnlLogo);

            var lblLogo = new Label
            {
                Text = "E-SPOR",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLogo.Controls.Add(lblLogo);

            AnaSayfayiGoster();
        }

        private void MenuButonEkle(string metin, Action eylem, bool cikisRengi = false)
        {
            var btn = new Button
            {
                Text = "  " + metin,
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Tema.Metin,
                BackColor = cikisRengi ? Tema.Vurgu : Tema.Panel,
                Dock = DockStyle.Top,
                Height = 48,
                Cursor = Cursors.Hand,
                Padding = new Padding(15, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = cikisRengi ? Tema.VurguHover : Tema.PanelAcik;
            btn.Click += (s, e) => eylem();
            pnlMenu.Controls.Add(btn);
        }

        private void IcerikGetir(Form form)
        {
            pnlIcerik.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            // Alt formlar 1280x720'ye göre tasarlandı; içerik paneli daha darsa
            // kontroller kesilmesin diye scroll bar otomatik gelsin.
            form.AutoScroll = true;
            form.AutoScrollMinSize = new Size(1260, 690);
            form.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(form);
            form.Show();
        }

        private void AnaSayfayiGoster()
        {
            pnlIcerik.Controls.Clear();

            // Başlık paneli
            var pnlBaslik = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Tema.ArkaPlan,
                Padding = new Padding(25, 15, 25, 0)
            };
            pnlIcerik.Controls.Add(pnlBaslik);

            var lblBaslik = new Label
            {
                Text = "Genel Bakış",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                AutoSize = true,
                Location = new Point(25, 15)
            };
            pnlBaslik.Controls.Add(lblBaslik);

            var lblTarih = new Label
            {
                Text = DateTime.Now.ToString("dd MMMM yyyy, dddd"),
                Font = new Font("Segoe UI", 11F),
                ForeColor = Tema.MetinSilik,
                AutoSize = true,
                Location = new Point(27, 60)
            };
            pnlBaslik.Controls.Add(lblTarih);

            // İstatistik kartları - FlowLayoutPanel ile wrap olur
            flowKartlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 190,
                BackColor = Tema.ArkaPlan,
                Padding = new Padding(20, 5, 20, 10),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false
            };
            pnlIcerik.Controls.Add(flowKartlar);

            lblTakimSayisi   = KartEkle("TOPLAM TAKIM",   Tema.Vurgu);
            lblOyuncuSayisi  = KartEkle("TOPLAM OYUNCU",  Tema.VurguMavi);
            lblTurnuvaSayisi = KartEkle("TOPLAM TURNUVA", Tema.BasariYesil);
            lblMacSayisi     = KartEkle("TOPLAM MAÇ",     Tema.UyariSari);

            // Hızlı erişim paneli
            var pnlHizli = new Panel
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Tema.ArkaPlan,
                Padding = new Padding(20, 0, 20, 10)
            };
            pnlIcerik.Controls.Add(pnlHizli);

            var lblHizliBaslik = new Label
            {
                Text = "Hızlı Erişim",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Metin,
                AutoSize = true,
                Location = new Point(5, 5)
            };
            pnlHizli.Controls.Add(lblHizliBaslik);

            var flowButonlar = new FlowLayoutPanel
            {
                Location = new Point(5, 40),
                Size = new Size(1200, 80),
                BackColor = Tema.ArkaPlan,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlHizli.Controls.Add(flowButonlar);

            HizliButon(flowButonlar, "+ Yeni Takım",    Tema.Vurgu,        () => IcerikGetir(new TakimForm()));
            HizliButon(flowButonlar, "+ Yeni Oyuncu",   Tema.VurguMavi,    () => IcerikGetir(new OyuncuForm()));
            HizliButon(flowButonlar, "+ Yeni Turnuva",  Tema.BasariYesil,  () => IcerikGetir(new TurnuvaForm()));
            HizliButon(flowButonlar, "Maç Programı",    Tema.UyariSari,    () => IcerikGetir(new MacForm()));

            // Son maçlar
            var pnlMaclarBaslik = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Tema.ArkaPlan,
                Padding = new Padding(25, 5, 20, 0)
            };
            pnlIcerik.Controls.Add(pnlMaclarBaslik);

            var lblSonMaclar = new Label
            {
                Text = "Son Maçlar",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Metin,
                Dock = DockStyle.Fill
            };
            pnlMaclarBaslik.Controls.Add(lblSonMaclar);

            var pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                Padding = new Padding(25, 5, 25, 25)
            };
            pnlIcerik.Controls.Add(pnlGrid);

            var grid = new DataGridView { Dock = DockStyle.Fill };
            Tema.GridStyle(grid);
            pnlGrid.Controls.Add(grid);

            try
            {
                var dt = VeritabaniYardimcisi.Sorgula(
                    @"SELECT TOP 10
                          T.TurnuvaAdi AS Turnuva,
                          E.TakimAdi AS [Ev Sahibi],
                          ISNULL(CAST(M.EvSahibiSkor AS NVARCHAR) + ' - ' + CAST(M.DeplasmanSkor AS NVARCHAR), 'vs') AS Skor,
                          D.TakimAdi AS Deplasman,
                          M.MacTarihi AS Tarih,
                          M.Durum
                      FROM Maclar M
                      INNER JOIN Turnuvalar T ON M.TurnuvaId = T.Id
                      INNER JOIN Takimlar E ON M.EvSahibiTakimId = E.Id
                      INNER JOIN Takimlar D ON M.DeplasmanTakimId = D.Id
                      ORDER BY M.MacTarihi DESC");
                grid.DataSource = dt;
            }
            catch { }

            IstatistikleriYukle();
        }

        private Label KartEkle(string baslik, Color renk)
        {
            var pnl = new Panel
            {
                Size = new Size(250, 160),
                Margin = new Padding(8),
                BackColor = Tema.Panel
            };
            flowKartlar.Controls.Add(pnl);

            var renkBar = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = renk };
            pnl.Controls.Add(renkBar);

            var lblBas = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Tema.MetinSilik,
                Location = new Point(20, 25),
                AutoSize = true
            };
            pnl.Controls.Add(lblBas);

            var lblDeger = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 36F, FontStyle.Bold),
                ForeColor = renk,
                Location = new Point(15, 60),
                AutoSize = true
            };
            pnl.Controls.Add(lblDeger);

            return lblDeger;
        }

        private void HizliButon(FlowLayoutPanel parent, string metin, Color renk, Action eylem)
        {
            var btn = Tema.ModernButon(metin, renk);
            btn.Size = new Size(200, 65);
            btn.Margin = new Padding(5);
            btn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btn.Click += (s, e) => eylem();
            parent.Controls.Add(btn);
        }

        private void IstatistikleriYukle()
        {
            try
            {
                if (lblTakimSayisi != null)
                    lblTakimSayisi.Text = VeritabaniYardimcisi.TekDeger("SELECT COUNT(*) FROM Takimlar").ToString();
                if (lblOyuncuSayisi != null)
                    lblOyuncuSayisi.Text = VeritabaniYardimcisi.TekDeger("SELECT COUNT(*) FROM Oyuncular").ToString();
                if (lblTurnuvaSayisi != null)
                    lblTurnuvaSayisi.Text = VeritabaniYardimcisi.TekDeger("SELECT COUNT(*) FROM Turnuvalar").ToString();
                if (lblMacSayisi != null)
                    lblMacSayisi.Text = VeritabaniYardimcisi.TekDeger("SELECT COUNT(*) FROM Maclar").ToString();
            }
            catch { }
        }

        private void Hakkinda()
        {
            pnlIcerik.Controls.Clear();
            var pnl = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                Padding = new Padding(40)
            };
            pnlIcerik.Controls.Add(pnl);

            var lbl = new Label
            {
                Text = "E-Spor Takım ve Turnuva Yönetim Sistemi\n\n" +
                       "Versiyon: 1.0\n" +
                       "Geliştirici: Berk\n" +
                       ".NET Framework 4.8 / C# Windows Forms\n" +
                       "Veritabanı: SQL Server LocalDB\n\n" +
                       "Bu uygulama; takım, oyuncu, turnuva ve maç yönetimi için " +
                       "geliştirilmiş eğitim amaçlı bir bitirme projesidir.",
                Font = Tema.NormalFont,
                ForeColor = Tema.Metin,
                Dock = DockStyle.Top,
                AutoSize = true
            };
            pnl.Controls.Add(lbl);
        }

        private void CikisYap()
        {
            if (MessageBox.Show("Çıkış yapmak istediğinizden emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
