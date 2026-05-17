using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;

namespace ESporYonetimSistemi.Forms
{
    public class TurnuvaForm : Form
    {
        private DataGridView grid;
        private TextBox tbArama;
        private TextBox tbAd;
        private ComboBox cbOyun;
        private ComboBox cbFormat;
        private DateTimePicker dtBaslangic;
        private DateTimePicker dtBitis;
        private TextBox tbOdul;
        private NumericUpDown nMaxTakim;
        private TextBox tbSehir;
        private ComboBox cbDurum;
        private TextBox tbAciklama;

        // Katılım yönetim controlları
        private ListBox lbKatilanTakimlar;
        private ComboBox cbTakimEkle;

        private int? seciliId;

        public TurnuvaForm()
        {
            ArayuzuOlustur();
            Yukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "Turnuva Yönetimi";
            BackColor = Tema.ArkaPlan;
            ForeColor = Tema.Metin;
            Font = Tema.NormalFont;
            Size = new Size(1280, 720);

            var lblBaslik = new Label
            {
                Text = "Turnuva Yönetimi",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(lblBaslik);

            // Sol form paneli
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
                Text = "Turnuva Bilgileri",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Vurgu,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlForm.Controls.Add(lblFB);

            int y = 50;
            tbAd = AlanEkle(pnlForm, "Turnuva Adı *", ref y);

            var lblO = Tema.ModernLabel("Oyun *");
            lblO.Location = new Point(15, y);
            pnlForm.Controls.Add(lblO);
            cbOyun = new ComboBox
            {
                Location = new Point(15, y + 22),
                Width = 340,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            cbOyun.Items.AddRange(new object[]
            {
                "League of Legends", "Valorant", "CS2", "Dota 2",
                "Rainbow Six Siege", "Overwatch 2", "Rocket League",
                "FIFA", "PUBG", "Fortnite"
            });
            pnlForm.Controls.Add(cbOyun);
            y += 55;

            var lblF = Tema.ModernLabel("Format");
            lblF.Location = new Point(15, y);
            pnlForm.Controls.Add(lblF);
            cbFormat = new ComboBox
            {
                Location = new Point(15, y + 22),
                Width = 340,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            cbFormat.Items.AddRange(new object[]
            {
                "Single Elimination", "Double Elimination",
                "Round Robin", "Swiss", "Grup + Eleme"
            });
            pnlForm.Controls.Add(cbFormat);
            y += 55;

            var lblBT = Tema.ModernLabel("Başlangıç Tarihi");
            lblBT.Location = new Point(15, y);
            pnlForm.Controls.Add(lblBT);
            dtBaslangic = new DateTimePicker
            {
                Location = new Point(15, y + 22),
                Width = 340,
                Format = DateTimePickerFormat.Short
            };
            pnlForm.Controls.Add(dtBaslangic);
            y += 55;

            var lblBitis = Tema.ModernLabel("Bitiş Tarihi");
            lblBitis.Location = new Point(15, y);
            pnlForm.Controls.Add(lblBitis);
            dtBitis = new DateTimePicker
            {
                Location = new Point(15, y + 22),
                Width = 340,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(1)
            };
            pnlForm.Controls.Add(dtBitis);
            y += 55;

            tbOdul = AlanEkle(pnlForm, "Ödül Havuzu (TL)", ref y);

            var lblMax = Tema.ModernLabel("Max Takım Sayısı");
            lblMax.Location = new Point(15, y);
            pnlForm.Controls.Add(lblMax);
            nMaxTakim = new NumericUpDown
            {
                Location = new Point(15, y + 22),
                Width = 340,
                Minimum = 2,
                Maximum = 256,
                Value = 8,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlForm.Controls.Add(nMaxTakim);
            y += 55;

            tbSehir = AlanEkle(pnlForm, "Şehir", ref y);

            var lblD = Tema.ModernLabel("Durum");
            lblD.Location = new Point(15, y);
            pnlForm.Controls.Add(lblD);
            cbDurum = new ComboBox
            {
                Location = new Point(15, y + 22),
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            cbDurum.Items.AddRange(new object[] { "Planlandi", "Devam", "Tamamlandi", "Iptal" });
            cbDurum.SelectedIndex = 0;
            pnlForm.Controls.Add(cbDurum);
            y += 55;

            var lblAck = Tema.ModernLabel("Açıklama");
            lblAck.Location = new Point(15, y);
            pnlForm.Controls.Add(lblAck);
            tbAciklama = new TextBox
            {
                Location = new Point(15, y + 22),
                Size = new Size(340, 60),
                Multiline = true,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlForm.Controls.Add(tbAciklama);
            y += 95;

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

            // Sağ üst: arama + grid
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
                Size = new Size(820, 280)
            };
            Tema.GridStyle(grid);
            grid.SelectionChanged += Grid_SelectionChanged;
            Controls.Add(grid);

            // Sağ alt: Katılan takımlar paneli
            var pnlKatilim = new Panel
            {
                Location = new Point(420, 400),
                Size = new Size(820, 265),
                BackColor = Tema.Panel,
                Padding = new Padding(15)
            };
            Controls.Add(pnlKatilim);

            var lblKat = new Label
            {
                Text = "Turnuvaya Katılan Takımlar",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Vurgu,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlKatilim.Controls.Add(lblKat);

            lbKatilanTakimlar = new ListBox
            {
                Location = new Point(15, 50),
                Size = new Size(380, 200),
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Tema.NormalFont
            };
            pnlKatilim.Controls.Add(lbKatilanTakimlar);

            var lblEkle = Tema.ModernLabel("Takım Ekle:");
            lblEkle.Location = new Point(420, 55);
            pnlKatilim.Controls.Add(lblEkle);

            cbTakimEkle = new ComboBox
            {
                Location = new Point(420, 80),
                Width = 370,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            pnlKatilim.Controls.Add(cbTakimEkle);

            var btnEkle = Tema.ModernButon("+ Takımı Ekle", Tema.BasariYesil);
            btnEkle.Location = new Point(420, 115);
            btnEkle.Size = new Size(370, 38);
            btnEkle.Click += BtnTakimEkle_Click;
            pnlKatilim.Controls.Add(btnEkle);

            var btnCikar = Tema.ModernButon("- Seçili Takımı Çıkar", Tema.Vurgu);
            btnCikar.Location = new Point(420, 165);
            btnCikar.Size = new Size(370, 38);
            btnCikar.Click += BtnTakimCikar_Click;
            pnlKatilim.Controls.Add(btnCikar);

            var btnMaclar = Tema.ModernButon("Maçları Görüntüle", Tema.VurguMavi);
            btnMaclar.Location = new Point(420, 215);
            btnMaclar.Size = new Size(370, 35);
            btnMaclar.Click += (s, e) =>
            {
                if (!seciliId.HasValue) { MessageBox.Show("Önce turnuva seçin."); return; }
                MessageBox.Show("Maç yönetimi için sol menüden 'Maçlar' bölümüne geçiniz.\n" +
                    $"Bu turnuvanın Id'si: {seciliId}", "Bilgi");
            };
            pnlKatilim.Controls.Add(btnMaclar);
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

        private void Yukle()
        {
            try
            {
                string filtre = "%" + (tbArama?.Text ?? "") + "%";
                var dt = VeritabaniYardimcisi.Sorgula(
                    @"SELECT Id, TurnuvaAdi AS Turnuva, Oyun, Format,
                             BaslangicTarihi AS Başlangıç, BitisTarihi AS Bitiş,
                             OdulHavuzu AS [Ödül], Sehir AS Şehir, Durum
                      FROM Turnuvalar
                      WHERE TurnuvaAdi LIKE @f OR Oyun LIKE @f OR ISNULL(Sehir,'') LIKE @f
                      ORDER BY BaslangicTarihi DESC",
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
                    "SELECT * FROM Turnuvalar WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", id));
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];
                seciliId = id;
                tbAd.Text = r["TurnuvaAdi"].ToString();
                cbOyun.Text = r["Oyun"].ToString();
                cbFormat.Text = r["Format"] == DBNull.Value ? "" : r["Format"].ToString();
                dtBaslangic.Value = (DateTime)r["BaslangicTarihi"];
                if (r["BitisTarihi"] != DBNull.Value) dtBitis.Value = (DateTime)r["BitisTarihi"];
                tbOdul.Text = r["OdulHavuzu"] == DBNull.Value ? "" : r["OdulHavuzu"].ToString();
                nMaxTakim.Value = r["MaxTakimSayisi"] == DBNull.Value ? 8 : (int)r["MaxTakimSayisi"];
                tbSehir.Text = r["Sehir"] == DBNull.Value ? "" : r["Sehir"].ToString();
                cbDurum.Text = r["Durum"].ToString();
                tbAciklama.Text = r["Aciklama"] == DBNull.Value ? "" : r["Aciklama"].ToString();
                KatilimYukle();
            }
            catch { }
        }

        private void KatilimYukle()
        {
            if (!seciliId.HasValue) return;
            try
            {
                // Katılan takımlar
                var katilan = VeritabaniYardimcisi.Sorgula(
                    @"SELECT T.Id, T.TakimAdi
                      FROM TurnuvaKatilimlar K
                      INNER JOIN Takimlar T ON K.TakimId = T.Id
                      WHERE K.TurnuvaId = @id
                      ORDER BY T.TakimAdi",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                lbKatilanTakimlar.DataSource = katilan;
                lbKatilanTakimlar.DisplayMember = "TakimAdi";
                lbKatilanTakimlar.ValueMember = "Id";

                // Eklenebilir takımlar (henüz katılmamış)
                var eklenebilir = VeritabaniYardimcisi.Sorgula(
                    @"SELECT Id, TakimAdi FROM Takimlar
                      WHERE Id NOT IN (SELECT TakimId FROM TurnuvaKatilimlar WHERE TurnuvaId = @id)
                      ORDER BY TakimAdi",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                cbTakimEkle.DataSource = eklenebilir;
                cbTakimEkle.DisplayMember = "TakimAdi";
                cbTakimEkle.ValueMember = "Id";
            }
            catch { }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbAd.Text) || string.IsNullOrWhiteSpace(cbOyun.Text))
            {
                MessageBox.Show("Turnuva adı ve oyun zorunludur.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal? odul = null;
            if (!string.IsNullOrWhiteSpace(tbOdul.Text))
            {
                if (!decimal.TryParse(tbOdul.Text.Replace('.', ','), out decimal m))
                {
                    MessageBox.Show("Ödül havuzu geçerli bir sayı olmalı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                odul = m;
            }

            try
            {
                if (seciliId.HasValue)
                {
                    VeritabaniYardimcisi.Calistir(
                        @"UPDATE Turnuvalar SET
                            TurnuvaAdi=@a, Oyun=@o, Format=@f, BaslangicTarihi=@bt,
                            BitisTarihi=@bit, OdulHavuzu=@od, MaxTakimSayisi=@mx,
                            Sehir=@sh, Durum=@d, Aciklama=@ac
                          WHERE Id=@id",
                        VeritabaniYardimcisi.P("@a", tbAd.Text.Trim()),
                        VeritabaniYardimcisi.P("@o", cbOyun.Text.Trim()),
                        VeritabaniYardimcisi.P("@f", BosNull(cbFormat.Text)),
                        VeritabaniYardimcisi.P("@bt", dtBaslangic.Value.Date),
                        VeritabaniYardimcisi.P("@bit", dtBitis.Value.Date),
                        VeritabaniYardimcisi.P("@od", (object)odul ?? DBNull.Value),
                        VeritabaniYardimcisi.P("@mx", (int)nMaxTakim.Value),
                        VeritabaniYardimcisi.P("@sh", BosNull(tbSehir.Text)),
                        VeritabaniYardimcisi.P("@d", cbDurum.Text),
                        VeritabaniYardimcisi.P("@ac", BosNull(tbAciklama.Text)),
                        VeritabaniYardimcisi.P("@id", seciliId.Value));
                    MessageBox.Show("Turnuva güncellendi.");
                }
                else
                {
                    VeritabaniYardimcisi.Calistir(
                        @"INSERT INTO Turnuvalar (TurnuvaAdi, Oyun, Format, BaslangicTarihi, BitisTarihi,
                                                  OdulHavuzu, MaxTakimSayisi, Sehir, Durum, Aciklama)
                          VALUES (@a, @o, @f, @bt, @bit, @od, @mx, @sh, @d, @ac)",
                        VeritabaniYardimcisi.P("@a", tbAd.Text.Trim()),
                        VeritabaniYardimcisi.P("@o", cbOyun.Text.Trim()),
                        VeritabaniYardimcisi.P("@f", BosNull(cbFormat.Text)),
                        VeritabaniYardimcisi.P("@bt", dtBaslangic.Value.Date),
                        VeritabaniYardimcisi.P("@bit", dtBitis.Value.Date),
                        VeritabaniYardimcisi.P("@od", (object)odul ?? DBNull.Value),
                        VeritabaniYardimcisi.P("@mx", (int)nMaxTakim.Value),
                        VeritabaniYardimcisi.P("@sh", BosNull(tbSehir.Text)),
                        VeritabaniYardimcisi.P("@d", cbDurum.Text),
                        VeritabaniYardimcisi.P("@ac", BosNull(tbAciklama.Text)));
                    MessageBox.Show("Turnuva eklendi.");
                }
                Yukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!seciliId.HasValue)
            {
                MessageBox.Show("Silmek için turnuva seçin.");
                return;
            }
            if (MessageBox.Show($"'{tbAd.Text}' turnuvasını silmek istiyor musunuz?\n" +
                "Tüm katılımlar ve maçlar da silinecek.",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                VeritabaniYardimcisi.Calistir(
                    "DELETE FROM Turnuvalar WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                MessageBox.Show("Turnuva silindi.");
                Yukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnTakimEkle_Click(object sender, EventArgs e)
        {
            if (!seciliId.HasValue) { MessageBox.Show("Önce turnuva seçin."); return; }
            if (cbTakimEkle.SelectedValue == null) return;
            try
            {
                VeritabaniYardimcisi.Calistir(
                    "INSERT INTO TurnuvaKatilimlar (TurnuvaId, TakimId) VALUES (@t, @tk)",
                    VeritabaniYardimcisi.P("@t", seciliId.Value),
                    VeritabaniYardimcisi.P("@tk", (int)cbTakimEkle.SelectedValue));
                KatilimYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnTakimCikar_Click(object sender, EventArgs e)
        {
            if (!seciliId.HasValue || lbKatilanTakimlar.SelectedValue == null) return;
            int takimId = (int)lbKatilanTakimlar.SelectedValue;
            try
            {
                VeritabaniYardimcisi.Calistir(
                    "DELETE FROM TurnuvaKatilimlar WHERE TurnuvaId=@t AND TakimId=@tk",
                    VeritabaniYardimcisi.P("@t", seciliId.Value),
                    VeritabaniYardimcisi.P("@tk", takimId));
                KatilimYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void FormuTemizle()
        {
            seciliId = null;
            tbAd.Clear();
            cbOyun.Text = "";
            cbFormat.Text = "";
            dtBaslangic.Value = DateTime.Today;
            dtBitis.Value = DateTime.Today.AddMonths(1);
            tbOdul.Clear();
            nMaxTakim.Value = 8;
            tbSehir.Clear();
            cbDurum.SelectedIndex = 0;
            tbAciklama.Clear();
            lbKatilanTakimlar.DataSource = null;
            cbTakimEkle.DataSource = null;
            grid.ClearSelection();
        }

        private static object BosNull(string s) =>
            string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
    }
}
