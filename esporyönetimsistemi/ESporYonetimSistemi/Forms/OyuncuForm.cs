using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;

namespace ESporYonetimSistemi.Forms
{
    public class OyuncuForm : Form
    {
        private DataGridView grid;
        private TextBox tbArama;
        private TextBox tbAdSoyad;
        private TextBox tbNickname;
        private ComboBox cbTakim;
        private ComboBox cbPozisyon;
        private DateTimePicker dtDogum;
        private TextBox tbUlke;
        private TextBox tbMaas;
        private DateTimePicker dtSozlesme;
        private CheckBox chkAktif;
        private int? seciliId;

        public OyuncuForm()
        {
            ArayuzuOlustur();
            TakimlariYukle();
            Yukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "Oyuncu Yönetimi";
            BackColor = Tema.ArkaPlan;
            ForeColor = Tema.Metin;
            Font = Tema.NormalFont;
            Size = new Size(1280, 720);

            var lblBaslik = new Label
            {
                Text = "Oyuncu Yönetimi",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(lblBaslik);

            // Form paneli
            var pnlForm = new Panel
            {
                Location = new Point(20, 65),
                Size = new Size(380, 600),
                BackColor = Tema.Panel,
                Padding = new Padding(15),
                AutoScroll = true
            };
            Controls.Add(pnlForm);

            var lblFB = new Label
            {
                Text = "Oyuncu Bilgileri",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Vurgu,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlForm.Controls.Add(lblFB);

            int y = 50;
            tbAdSoyad = AlanEkle(pnlForm, "Ad Soyad *", ref y);
            tbNickname = AlanEkle(pnlForm, "Nickname *", ref y);

            var lblTakim = Tema.ModernLabel("Takım");
            lblTakim.Location = new Point(15, y);
            pnlForm.Controls.Add(lblTakim);
            cbTakim = new ComboBox
            {
                Location = new Point(15, y + 22),
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            pnlForm.Controls.Add(cbTakim);
            y += 55;

            var lblPoz = Tema.ModernLabel("Pozisyon");
            lblPoz.Location = new Point(15, y);
            pnlForm.Controls.Add(lblPoz);
            cbPozisyon = new ComboBox
            {
                Location = new Point(15, y + 22),
                Width = 340,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            cbPozisyon.Items.AddRange(new object[]
            {
                "Top", "Jungle", "Mid", "ADC", "Support",
                "Duelist", "Sentinel", "Controller", "Initiator",
                "IGL", "AWP", "Rifle", "Entry", "Yedek", "Koç"
            });
            pnlForm.Controls.Add(cbPozisyon);
            y += 55;

            var lblDog = Tema.ModernLabel("Doğum Tarihi");
            lblDog.Location = new Point(15, y);
            pnlForm.Controls.Add(lblDog);
            dtDogum = new DateTimePicker
            {
                Location = new Point(15, y + 22),
                Width = 340,
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(2000, 1, 1)
            };
            pnlForm.Controls.Add(dtDogum);
            y += 55;

            tbUlke = AlanEkle(pnlForm, "Ülke", ref y);
            tbMaas = AlanEkle(pnlForm, "Maaş (TL)", ref y);

            var lblSoz = Tema.ModernLabel("Sözleşme Bitiş");
            lblSoz.Location = new Point(15, y);
            pnlForm.Controls.Add(lblSoz);
            dtSozlesme = new DateTimePicker
            {
                Location = new Point(15, y + 22),
                Width = 340,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddYears(1)
            };
            pnlForm.Controls.Add(dtSozlesme);
            y += 55;

            chkAktif = new CheckBox
            {
                Text = "Aktif Oyuncu",
                Location = new Point(15, y),
                ForeColor = Tema.Metin,
                Checked = true,
                AutoSize = true
            };
            pnlForm.Controls.Add(chkAktif);
            y += 35;

            var btnKaydet = Tema.ModernButon("KAYDET", Tema.BasariYesil);
            btnKaydet.Location = new Point(15, y);
            btnKaydet.Size = new Size(165, 40);
            btnKaydet.Click += BtnKaydet_Click;
            pnlForm.Controls.Add(btnKaydet);

            var btnSil = Tema.ModernButon("SİL", Tema.Vurgu);
            btnSil.Location = new Point(190, y);
            btnSil.Size = new Size(165, 40);
            btnSil.Click += BtnSil_Click;
            pnlForm.Controls.Add(btnSil);

            y += 50;
            var btnTemizle = Tema.ModernButon("Yeni / Temizle", Tema.PanelAcik);
            btnTemizle.Location = new Point(15, y);
            btnTemizle.Size = new Size(340, 35);
            btnTemizle.Click += (s, e) => FormuTemizle();
            pnlForm.Controls.Add(btnTemizle);

            // Sağ - Grid
            var lblArama = Tema.ModernLabel("Ara:");
            lblArama.Location = new Point(420, 75);
            Controls.Add(lblArama);

            tbArama = Tema.ModernTextBox();
            tbArama.Location = new Point(460, 70);
            tbArama.Width = 400;
            tbArama.TextChanged += (s, e) => Yukle();
            Controls.Add(tbArama);

            grid = new DataGridView
            {
                Location = new Point(420, 110),
                Size = new Size(820, 555)
            };
            Tema.GridStyle(grid);
            grid.SelectionChanged += Grid_SelectionChanged;
            Controls.Add(grid);
        }

        private TextBox AlanEkle(Control parent, string etiket, ref int y)
        {
            var lbl = Tema.ModernLabel(etiket);
            lbl.Location = new Point(15, y);
            parent.Controls.Add(lbl);
            var tb = Tema.ModernTextBox();
            tb.Location = new Point(15, y + 22);
            tb.Width = 340;
            parent.Controls.Add(tb);
            y += 55;
            return tb;
        }

        private void TakimlariYukle()
        {
            try
            {
                var dt = VeritabaniYardimcisi.Sorgula("SELECT Id, TakimAdi FROM Takimlar ORDER BY TakimAdi");
                var row = dt.NewRow();
                row["Id"] = DBNull.Value;
                row["TakimAdi"] = "(Takımsız)";
                dt.Rows.InsertAt(row, 0);
                cbTakim.DataSource = dt;
                cbTakim.DisplayMember = "TakimAdi";
                cbTakim.ValueMember = "Id";
            }
            catch { }
        }

        private void Yukle()
        {
            try
            {
                string filtre = "%" + (tbArama?.Text ?? "") + "%";
                var dt = VeritabaniYardimcisi.Sorgula(
                    @"SELECT O.Id, O.AdSoyad AS [Ad Soyad], O.Nickname,
                             ISNULL(T.TakimAdi, '-') AS Takım,
                             ISNULL(O.Pozisyon, '-') AS Pozisyon,
                             ISNULL(O.Ulke, '-') AS Ülke,
                             O.Aktif
                      FROM Oyuncular O
                      LEFT JOIN Takimlar T ON O.TakimId = T.Id
                      WHERE O.AdSoyad LIKE @f OR O.Nickname LIKE @f
                            OR ISNULL(T.TakimAdi,'') LIKE @f
                            OR ISNULL(O.Pozisyon,'') LIKE @f
                      ORDER BY O.AdSoyad",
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
                    "SELECT * FROM Oyuncular WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", id));
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];
                seciliId = id;
                tbAdSoyad.Text = r["AdSoyad"].ToString();
                tbNickname.Text = r["Nickname"].ToString();
                cbTakim.SelectedValue = r["TakimId"] == DBNull.Value ? (object)DBNull.Value : r["TakimId"];
                cbPozisyon.Text = r["Pozisyon"] == DBNull.Value ? "" : r["Pozisyon"].ToString();
                tbUlke.Text = r["Ulke"] == DBNull.Value ? "" : r["Ulke"].ToString();
                tbMaas.Text = r["Maas"] == DBNull.Value ? "" : r["Maas"].ToString();
                if (r["DogumTarihi"] != DBNull.Value) dtDogum.Value = (DateTime)r["DogumTarihi"];
                if (r["SozlesmeBitis"] != DBNull.Value) dtSozlesme.Value = (DateTime)r["SozlesmeBitis"];
                chkAktif.Checked = (bool)r["Aktif"];
            }
            catch { }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbAdSoyad.Text) || string.IsNullOrWhiteSpace(tbNickname.Text))
            {
                MessageBox.Show("Ad Soyad ve Nickname zorunludur.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal? maas = null;
            if (!string.IsNullOrWhiteSpace(tbMaas.Text))
            {
                if (!decimal.TryParse(tbMaas.Text.Replace('.', ','), out decimal m))
                {
                    MessageBox.Show("Maaş geçerli bir sayı olmalı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                maas = m;
            }

            object takimId = cbTakim.SelectedValue;
            if (takimId is DataRowView || takimId == null) takimId = DBNull.Value;

            try
            {
                if (seciliId.HasValue)
                {
                    VeritabaniYardimcisi.Calistir(
                        @"UPDATE Oyuncular SET
                            AdSoyad=@a, Nickname=@n, TakimId=@t, Pozisyon=@p,
                            DogumTarihi=@d, Ulke=@u, Maas=@m, SozlesmeBitis=@s, Aktif=@ak
                          WHERE Id=@id",
                        VeritabaniYardimcisi.P("@a", tbAdSoyad.Text.Trim()),
                        VeritabaniYardimcisi.P("@n", tbNickname.Text.Trim()),
                        VeritabaniYardimcisi.P("@t", takimId),
                        VeritabaniYardimcisi.P("@p", BosNull(cbPozisyon.Text)),
                        VeritabaniYardimcisi.P("@d", dtDogum.Value.Date),
                        VeritabaniYardimcisi.P("@u", BosNull(tbUlke.Text)),
                        VeritabaniYardimcisi.P("@m", (object)maas ?? DBNull.Value),
                        VeritabaniYardimcisi.P("@s", dtSozlesme.Value.Date),
                        VeritabaniYardimcisi.P("@ak", chkAktif.Checked),
                        VeritabaniYardimcisi.P("@id", seciliId.Value));
                    MessageBox.Show("Oyuncu güncellendi.", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    VeritabaniYardimcisi.Calistir(
                        @"INSERT INTO Oyuncular (AdSoyad, Nickname, TakimId, Pozisyon, DogumTarihi, Ulke, Maas, SozlesmeBitis, Aktif)
                          VALUES (@a, @n, @t, @p, @d, @u, @m, @s, @ak)",
                        VeritabaniYardimcisi.P("@a", tbAdSoyad.Text.Trim()),
                        VeritabaniYardimcisi.P("@n", tbNickname.Text.Trim()),
                        VeritabaniYardimcisi.P("@t", takimId),
                        VeritabaniYardimcisi.P("@p", BosNull(cbPozisyon.Text)),
                        VeritabaniYardimcisi.P("@d", dtDogum.Value.Date),
                        VeritabaniYardimcisi.P("@u", BosNull(tbUlke.Text)),
                        VeritabaniYardimcisi.P("@m", (object)maas ?? DBNull.Value),
                        VeritabaniYardimcisi.P("@s", dtSozlesme.Value.Date),
                        VeritabaniYardimcisi.P("@ak", chkAktif.Checked));
                    MessageBox.Show("Oyuncu eklendi.", "Başarılı",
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
                MessageBox.Show("Silmek için bir oyuncu seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"'{tbNickname.Text}' oyuncusunu silmek istediğinize emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                VeritabaniYardimcisi.Calistir(
                    "DELETE FROM Oyuncular WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                MessageBox.Show("Oyuncu silindi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Yukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void FormuTemizle()
        {
            seciliId = null;
            tbAdSoyad.Clear();
            tbNickname.Clear();
            cbTakim.SelectedIndex = 0;
            cbPozisyon.SelectedIndex = -1;
            cbPozisyon.Text = "";
            tbUlke.Clear();
            tbMaas.Clear();
            dtDogum.Value = new DateTime(2000, 1, 1);
            dtSozlesme.Value = DateTime.Today.AddYears(1);
            chkAktif.Checked = true;
            grid.ClearSelection();
        }

        private static object BosNull(string s) =>
            string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
    }
}
