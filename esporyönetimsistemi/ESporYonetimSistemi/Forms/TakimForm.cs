using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;

namespace ESporYonetimSistemi.Forms
{
    public class TakimForm : Form
    {
        private DataGridView grid;
        private TextBox tbArama;
        private TextBox tbTakimAdi;
        private TextBox tbKisaAd;
        private TextBox tbUlke;
        private DateTimePicker dtKurulus;
        private TextBox tbAciklama;
        private PictureBox pbLogo;
        private byte[] seciliLogo;
        private int? seciliId;

        public TakimForm()
        {
            ArayuzuOlustur();
            Yukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "Takım Yönetimi";
            BackColor = Tema.ArkaPlan;
            ForeColor = Tema.Metin;
            Font = Tema.NormalFont;

            // 1) En altta: sağ ana içerik alanı (Fill)
            var pnlSag = new Panel { Dock = DockStyle.Fill, BackColor = Tema.ArkaPlan, Padding = new Padding(15) };
            Controls.Add(pnlSag);

            // İçinde arama + grid
            var pnlAra = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Tema.ArkaPlan };
            pnlSag.Controls.Add(pnlAra);

            var lblArama = Tema.ModernLabel("Ara:");
            lblArama.Location = new Point(5, 20);
            pnlAra.Controls.Add(lblArama);

            tbArama = Tema.ModernTextBox();
            tbArama.Location = new Point(50, 15);
            tbArama.Size = new Size(400, 30);
            tbArama.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            tbArama.TextChanged += (s, e) => Yukle();
            pnlAra.Controls.Add(tbArama);

            grid = new DataGridView { Dock = DockStyle.Fill };
            Tema.GridStyle(grid);
            grid.SelectionChanged += Grid_SelectionChanged;
            pnlSag.Controls.Add(grid);
            grid.BringToFront();
            pnlAra.SendToBack(); // garantici
            // Add order trick: ensure Top docks first, Fill takes rest
            pnlSag.Controls.SetChildIndex(grid, 0);
            pnlSag.Controls.SetChildIndex(pnlAra, 1);

            // 2) Sol form paneli
            var pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                BackColor = Tema.Panel,
                Padding = new Padding(15),
                AutoScroll = true
            };
            Controls.Add(pnlSol);

            // 3) Üst başlık şeridi
            var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.ArkaPlan, Padding = new Padding(20, 10, 20, 0) };
            Controls.Add(pnlBaslik);

            var lblBaslik = new Label
            {
                Text = "Takım Yönetimi",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                Dock = DockStyle.Fill
            };
            pnlBaslik.Controls.Add(lblBaslik);

            // ----- Sol panel içeriği -----
            var lblFB = new Label
            {
                Text = "Takım Bilgileri",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Vurgu,
                AutoSize = true,
                Location = new Point(5, 0)
            };
            pnlSol.Controls.Add(lblFB);

            int y = 40;
            tbTakimAdi = AlanEkle(pnlSol, "Takım Adı *", ref y);
            tbKisaAd = AlanEkle(pnlSol, "Kısa Ad (örn: FB)", ref y);
            tbUlke = AlanEkle(pnlSol, "Ülke", ref y);

            var lblTarih = Tema.ModernLabel("Kuruluş Tarihi");
            lblTarih.Location = new Point(5, y);
            pnlSol.Controls.Add(lblTarih);
            dtKurulus = new DateTimePicker
            {
                Location = new Point(5, y + 22),
                Width = 335,
                Format = DateTimePickerFormat.Short,
                Font = Tema.NormalFont,
                Value = new DateTime(2020, 1, 1)
            };
            pnlSol.Controls.Add(dtKurulus);
            y += 60;

            var lblAcik = Tema.ModernLabel("Açıklama");
            lblAcik.Location = new Point(5, y);
            pnlSol.Controls.Add(lblAcik);
            tbAciklama = new TextBox
            {
                Location = new Point(5, y + 22),
                Size = new Size(335, 60),
                Multiline = true,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlSol.Controls.Add(tbAciklama);
            y += 95;

            // Logo
            pbLogo = new PictureBox
            {
                Location = new Point(5, y),
                Size = new Size(80, 80),
                BackColor = Tema.PanelAcik,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            pnlSol.Controls.Add(pbLogo);

            var btnLogo = Tema.ModernButon("Logo Seç", Tema.VurguMavi);
            btnLogo.Location = new Point(95, y);
            btnLogo.Size = new Size(245, 35);
            btnLogo.Click += BtnLogoSec_Click;
            pnlSol.Controls.Add(btnLogo);

            var btnLogoSil = Tema.ModernButon("Logoyu Kaldır", Tema.PanelAcik);
            btnLogoSil.Location = new Point(95, y + 45);
            btnLogoSil.Size = new Size(245, 35);
            btnLogoSil.Click += (s, e) => { seciliLogo = null; pbLogo.Image = null; };
            pnlSol.Controls.Add(btnLogoSil);
            y += 95;

            var btnKaydet = Tema.ModernButon("KAYDET", Tema.BasariYesil);
            btnKaydet.Location = new Point(5, y);
            btnKaydet.Size = new Size(165, 40);
            btnKaydet.Click += BtnKaydet_Click;
            pnlSol.Controls.Add(btnKaydet);

            var btnSil = Tema.ModernButon("SİL", Tema.Vurgu);
            btnSil.Location = new Point(175, y);
            btnSil.Size = new Size(165, 40);
            btnSil.Click += BtnSil_Click;
            pnlSol.Controls.Add(btnSil);

            y += 50;
            var btnTemizle = Tema.ModernButon("Yeni / Temizle", Tema.PanelAcik);
            btnTemizle.Location = new Point(5, y);
            btnTemizle.Size = new Size(335, 35);
            btnTemizle.Click += (s, e) => FormuTemizle();
            pnlSol.Controls.Add(btnTemizle);
        }

        private TextBox AlanEkle(Control parent, string etiket, ref int y)
        {
            var lbl = Tema.ModernLabel(etiket);
            lbl.Location = new Point(5, y);
            parent.Controls.Add(lbl);
            var tb = Tema.ModernTextBox();
            tb.Location = new Point(5, y + 22);
            tb.Width = 335;
            parent.Controls.Add(tb);
            y += 60;
            return tb;
        }

        private void Yukle()
        {
            try
            {
                string filtre = "%" + (tbArama?.Text ?? "") + "%";
                var dt = VeritabaniYardimcisi.Sorgula(
                    @"SELECT Id, TakimAdi AS [Takım Adı], KisaAd AS [Kısa Ad],
                             Ulke AS Ülke, KurulusTarihi AS [Kuruluş]
                      FROM Takimlar
                      WHERE TakimAdi LIKE @f OR ISNULL(Ulke,'') LIKE @f OR ISNULL(KisaAd,'') LIKE @f
                      ORDER BY TakimAdi",
                    VeritabaniYardimcisi.P("@f", filtre));
                grid.DataSource = dt;
                if (grid.Columns.Contains("Id")) grid.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme hatası: " + ex.Message);
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Cells["Id"].Value == null) return;
            int id = (int)grid.CurrentRow.Cells["Id"].Value;
            try
            {
                var dt = VeritabaniYardimcisi.Sorgula(
                    "SELECT * FROM Takimlar WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", id));
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];
                seciliId = id;
                tbTakimAdi.Text = r["TakimAdi"].ToString();
                tbKisaAd.Text = r["KisaAd"] == DBNull.Value ? "" : r["KisaAd"].ToString();
                tbUlke.Text = r["Ulke"] == DBNull.Value ? "" : r["Ulke"].ToString();
                tbAciklama.Text = r["Aciklama"] == DBNull.Value ? "" : r["Aciklama"].ToString();
                dtKurulus.Value = r["KurulusTarihi"] == DBNull.Value
                    ? new DateTime(2020, 1, 1)
                    : (DateTime)r["KurulusTarihi"];

                if (r["Logo"] != DBNull.Value)
                {
                    seciliLogo = (byte[])r["Logo"];
                    using (var ms = new MemoryStream(seciliLogo))
                        pbLogo.Image = Image.FromStream(ms);
                }
                else
                {
                    seciliLogo = null;
                    pbLogo.Image = null;
                }
            }
            catch { }
        }

        private void BtnLogoSec_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog
            {
                Filter = "Resim Dosyaları|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
                Title = "Takım Logosu Seç"
            })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    seciliLogo = File.ReadAllBytes(dlg.FileName);
                    using (var ms = new MemoryStream(seciliLogo))
                        pbLogo.Image = Image.FromStream(ms);
                }
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTakimAdi.Text))
            {
                MessageBox.Show("Takım adı zorunludur.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (seciliId.HasValue)
                {
                    VeritabaniYardimcisi.Calistir(
                        @"UPDATE Takimlar SET
                            TakimAdi=@a, KisaAd=@k, Ulke=@u, KurulusTarihi=@t,
                            Aciklama=@ac, Logo=@l
                          WHERE Id=@id",
                        VeritabaniYardimcisi.P("@a", tbTakimAdi.Text.Trim()),
                        VeritabaniYardimcisi.P("@k", BosNull(tbKisaAd.Text)),
                        VeritabaniYardimcisi.P("@u", BosNull(tbUlke.Text)),
                        VeritabaniYardimcisi.P("@t", dtKurulus.Value.Date),
                        VeritabaniYardimcisi.P("@ac", BosNull(tbAciklama.Text)),
                        VeritabaniYardimcisi.P("@l", (object)seciliLogo ?? DBNull.Value),
                        VeritabaniYardimcisi.P("@id", seciliId.Value));
                    MessageBox.Show("Takım güncellendi.", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    VeritabaniYardimcisi.Calistir(
                        @"INSERT INTO Takimlar (TakimAdi, KisaAd, Ulke, KurulusTarihi, Aciklama, Logo)
                          VALUES (@a, @k, @u, @t, @ac, @l)",
                        VeritabaniYardimcisi.P("@a", tbTakimAdi.Text.Trim()),
                        VeritabaniYardimcisi.P("@k", BosNull(tbKisaAd.Text)),
                        VeritabaniYardimcisi.P("@u", BosNull(tbUlke.Text)),
                        VeritabaniYardimcisi.P("@t", dtKurulus.Value.Date),
                        VeritabaniYardimcisi.P("@ac", BosNull(tbAciklama.Text)),
                        VeritabaniYardimcisi.P("@l", (object)seciliLogo ?? DBNull.Value));
                    MessageBox.Show("Takım eklendi.", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Yukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!seciliId.HasValue)
            {
                MessageBox.Show("Silmek için bir takım seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"'{tbTakimAdi.Text}' takımını silmek istediğinize emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                VeritabaniYardimcisi.Calistir(
                    "DELETE FROM Takimlar WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                MessageBox.Show("Takım silindi.");
                Yukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message +
                    "\n\nBu takıma ait maçlar varsa önce onları silmelisiniz.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            seciliId = null;
            seciliLogo = null;
            tbTakimAdi.Clear();
            tbKisaAd.Clear();
            tbUlke.Clear();
            tbAciklama.Clear();
            pbLogo.Image = null;
            dtKurulus.Value = new DateTime(2020, 1, 1);
            grid.ClearSelection();
        }

        private static object BosNull(string s) =>
            string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
    }
}
