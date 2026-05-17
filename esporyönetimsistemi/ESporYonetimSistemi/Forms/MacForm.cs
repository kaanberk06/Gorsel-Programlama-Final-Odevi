using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;

namespace ESporYonetimSistemi.Forms
{
    public class MacForm : Form
    {
        private DataGridView grid;
        private ComboBox cbTurnuvaFilter;
        private TextBox tbArama;

        // Form alanları
        private ComboBox cbTurnuva;
        private ComboBox cbEvSahibi;
        private ComboBox cbDeplasman;
        private DateTimePicker dtTarih;
        private NumericUpDown nEvSkor;
        private NumericUpDown nDepSkor;
        private ComboBox cbAsama;
        private ComboBox cbDurum;
        private TextBox tbNotlar;
        private Label lblKazanan;

        private int? seciliId;

        public MacForm()
        {
            ArayuzuOlustur();
            TurnuvalariYukle();
            TakimlariYukle();
            Yukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "Maç Yönetimi";
            BackColor = Tema.ArkaPlan;
            ForeColor = Tema.Metin;
            Font = Tema.NormalFont;
            Size = new Size(1280, 720);

            var lblBaslik = new Label
            {
                Text = "Maç Yönetimi",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(lblBaslik);

            // Sol form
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
                Text = "Maç Bilgileri",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Vurgu,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlForm.Controls.Add(lblFB);

            int y = 50;

            cbTurnuva = ComboEkle(pnlForm, "Turnuva *", ref y);
            cbEvSahibi = ComboEkle(pnlForm, "Ev Sahibi Takım *", ref y);
            cbDeplasman = ComboEkle(pnlForm, "Deplasman Takım *", ref y);

            var lblTarih = Tema.ModernLabel("Maç Tarihi & Saati");
            lblTarih.Location = new Point(15, y);
            pnlForm.Controls.Add(lblTarih);
            dtTarih = new DateTimePicker
            {
                Location = new Point(15, y + 22),
                Width = 340,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                ShowUpDown = true
            };
            pnlForm.Controls.Add(dtTarih);
            y += 55;

            var lblEvSkor = Tema.ModernLabel("Ev Sahibi Skor");
            lblEvSkor.Location = new Point(15, y);
            pnlForm.Controls.Add(lblEvSkor);
            nEvSkor = new NumericUpDown
            {
                Location = new Point(15, y + 22),
                Width = 160,
                Maximum = 999,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                BorderStyle = BorderStyle.FixedSingle
            };
            nEvSkor.ValueChanged += (s, e) => KazananHesapla();
            pnlForm.Controls.Add(nEvSkor);

            var lblDepSkor = Tema.ModernLabel("Deplasman Skor");
            lblDepSkor.Location = new Point(195, y);
            pnlForm.Controls.Add(lblDepSkor);
            nDepSkor = new NumericUpDown
            {
                Location = new Point(195, y + 22),
                Width = 160,
                Maximum = 999,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                BorderStyle = BorderStyle.FixedSingle
            };
            nDepSkor.ValueChanged += (s, e) => KazananHesapla();
            pnlForm.Controls.Add(nDepSkor);
            y += 55;

            lblKazanan = new Label
            {
                Text = "Kazanan: -",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Tema.BasariYesil,
                Location = new Point(15, y),
                AutoSize = true
            };
            pnlForm.Controls.Add(lblKazanan);
            y += 35;

            var lblA = Tema.ModernLabel("Aşama");
            lblA.Location = new Point(15, y);
            pnlForm.Controls.Add(lblA);
            cbAsama = new ComboBox
            {
                Location = new Point(15, y + 22),
                Width = 340,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            cbAsama.Items.AddRange(new object[]
            {
                "Grup Aşaması", "1/16 Final", "Çeyrek Final",
                "Yarı Final", "Final", "Konsolasyon"
            });
            pnlForm.Controls.Add(cbAsama);
            y += 55;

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
            cbDurum.Items.AddRange(new object[] { "Planlandi", "Oynandi", "Iptal" });
            cbDurum.SelectedIndex = 0;
            pnlForm.Controls.Add(cbDurum);
            y += 55;

            var lblN = Tema.ModernLabel("Notlar");
            lblN.Location = new Point(15, y);
            pnlForm.Controls.Add(lblN);
            tbNotlar = new TextBox
            {
                Location = new Point(15, y + 22),
                Size = new Size(340, 60),
                Multiline = true,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlForm.Controls.Add(tbNotlar);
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

            // Sağ - filtre + grid
            var lblFiltre = Tema.ModernLabel("Turnuva:");
            lblFiltre.Location = new Point(420, 75);
            Controls.Add(lblFiltre);

            cbTurnuvaFilter = new ComboBox
            {
                Location = new Point(490, 70),
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            cbTurnuvaFilter.SelectedIndexChanged += (s, e) => Yukle();
            Controls.Add(cbTurnuvaFilter);

            var lblAra = Tema.ModernLabel("Ara:");
            lblAra.Location = new Point(790, 75);
            Controls.Add(lblAra);

            tbArama = Tema.ModernTextBox();
            tbArama.Location = new Point(830, 70);
            tbArama.Width = 410;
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

        private ComboBox ComboEkle(Control parent, string etiket, ref int y)
        {
            var lbl = Tema.ModernLabel(etiket);
            lbl.Location = new Point(15, y);
            parent.Controls.Add(lbl);
            var cb = new ComboBox
            {
                Location = new Point(15, y + 22),
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.Metin,
                FlatStyle = FlatStyle.Flat
            };
            parent.Controls.Add(cb);
            y += 55;
            return cb;
        }

        private void TurnuvalariYukle()
        {
            try
            {
                var dt = VeritabaniYardimcisi.Sorgula(
                    "SELECT Id, TurnuvaAdi FROM Turnuvalar ORDER BY BaslangicTarihi DESC");
                cbTurnuva.DataSource = dt.Copy();
                cbTurnuva.DisplayMember = "TurnuvaAdi";
                cbTurnuva.ValueMember = "Id";

                // Filter combobox - includes "Tümü"
                var dtFilter = dt.Copy();
                var row = dtFilter.NewRow();
                row["Id"] = 0;
                row["TurnuvaAdi"] = "-- Tümü --";
                dtFilter.Rows.InsertAt(row, 0);
                cbTurnuvaFilter.DataSource = dtFilter;
                cbTurnuvaFilter.DisplayMember = "TurnuvaAdi";
                cbTurnuvaFilter.ValueMember = "Id";
            }
            catch { }
        }

        private void TakimlariYukle()
        {
            try
            {
                var dt1 = VeritabaniYardimcisi.Sorgula("SELECT Id, TakimAdi FROM Takimlar ORDER BY TakimAdi");
                cbEvSahibi.DataSource = dt1.Copy();
                cbEvSahibi.DisplayMember = "TakimAdi";
                cbEvSahibi.ValueMember = "Id";

                cbDeplasman.DataSource = dt1.Copy();
                cbDeplasman.DisplayMember = "TakimAdi";
                cbDeplasman.ValueMember = "Id";
            }
            catch { }
        }

        private void Yukle()
        {
            try
            {
                string filtre = "%" + (tbArama?.Text ?? "") + "%";
                int turnuvaId = 0;
                if (cbTurnuvaFilter.SelectedValue != null && cbTurnuvaFilter.SelectedValue is int)
                    turnuvaId = (int)cbTurnuvaFilter.SelectedValue;

                string sql = @"
                    SELECT M.Id,
                           T.TurnuvaAdi AS Turnuva,
                           E.TakimAdi AS [Ev Sahibi],
                           CASE WHEN M.EvSahibiSkor IS NULL THEN 'vs'
                                ELSE CAST(M.EvSahibiSkor AS NVARCHAR) + ' - ' + CAST(M.DeplasmanSkor AS NVARCHAR)
                           END AS Skor,
                           D.TakimAdi AS Deplasman,
                           M.MacTarihi AS Tarih,
                           ISNULL(K.TakimAdi, '-') AS Kazanan,
                           ISNULL(M.Asama, '-') AS Aşama,
                           M.Durum
                    FROM Maclar M
                    INNER JOIN Turnuvalar T ON M.TurnuvaId = T.Id
                    INNER JOIN Takimlar E ON M.EvSahibiTakimId = E.Id
                    INNER JOIN Takimlar D ON M.DeplasmanTakimId = D.Id
                    LEFT JOIN Takimlar K ON M.KazananTakimId = K.Id
                    WHERE (@tid = 0 OR M.TurnuvaId = @tid)
                      AND (T.TurnuvaAdi LIKE @f OR E.TakimAdi LIKE @f OR D.TakimAdi LIKE @f)
                    ORDER BY M.MacTarihi DESC";

                var dt = VeritabaniYardimcisi.Sorgula(sql,
                    VeritabaniYardimcisi.P("@tid", turnuvaId),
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
                    "SELECT * FROM Maclar WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", id));
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];
                seciliId = id;
                cbTurnuva.SelectedValue = (int)r["TurnuvaId"];
                cbEvSahibi.SelectedValue = (int)r["EvSahibiTakimId"];
                cbDeplasman.SelectedValue = (int)r["DeplasmanTakimId"];
                dtTarih.Value = (DateTime)r["MacTarihi"];
                nEvSkor.Value = r["EvSahibiSkor"] == DBNull.Value ? 0 : (int)r["EvSahibiSkor"];
                nDepSkor.Value = r["DeplasmanSkor"] == DBNull.Value ? 0 : (int)r["DeplasmanSkor"];
                cbAsama.Text = r["Asama"] == DBNull.Value ? "" : r["Asama"].ToString();
                cbDurum.Text = r["Durum"].ToString();
                tbNotlar.Text = r["Notlar"] == DBNull.Value ? "" : r["Notlar"].ToString();
                KazananHesapla();
            }
            catch { }
        }

        private void KazananHesapla()
        {
            if (cbEvSahibi.SelectedItem == null || cbDeplasman.SelectedItem == null)
            {
                lblKazanan.Text = "Kazanan: -";
                return;
            }
            string evAd = ((DataRowView)cbEvSahibi.SelectedItem)["TakimAdi"].ToString();
            string depAd = ((DataRowView)cbDeplasman.SelectedItem)["TakimAdi"].ToString();
            if (nEvSkor.Value > nDepSkor.Value)
                lblKazanan.Text = "Kazanan: " + evAd;
            else if (nDepSkor.Value > nEvSkor.Value)
                lblKazanan.Text = "Kazanan: " + depAd;
            else
                lblKazanan.Text = "Kazanan: Beraberlik";
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (cbTurnuva.SelectedValue == null || cbEvSahibi.SelectedValue == null ||
                cbDeplasman.SelectedValue == null)
            {
                MessageBox.Show("Turnuva ve iki takım seçilmelidir.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int evId = (int)cbEvSahibi.SelectedValue;
            int depId = (int)cbDeplasman.SelectedValue;
            if (evId == depId)
            {
                MessageBox.Show("Bir takım kendisiyle maç yapamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? kazananId = null;
            if (cbDurum.Text == "Oynandi")
            {
                if (nEvSkor.Value > nDepSkor.Value) kazananId = evId;
                else if (nDepSkor.Value > nEvSkor.Value) kazananId = depId;
            }

            try
            {
                if (seciliId.HasValue)
                {
                    VeritabaniYardimcisi.Calistir(
                        @"UPDATE Maclar SET
                            TurnuvaId=@t, EvSahibiTakimId=@e, DeplasmanTakimId=@d,
                            MacTarihi=@mt, EvSahibiSkor=@es, DeplasmanSkor=@ds,
                            KazananTakimId=@k, Asama=@a, Durum=@du, Notlar=@n
                          WHERE Id=@id",
                        VeritabaniYardimcisi.P("@t", (int)cbTurnuva.SelectedValue),
                        VeritabaniYardimcisi.P("@e", evId),
                        VeritabaniYardimcisi.P("@d", depId),
                        VeritabaniYardimcisi.P("@mt", dtTarih.Value),
                        VeritabaniYardimcisi.P("@es", cbDurum.Text == "Oynandi" ? (object)(int)nEvSkor.Value : DBNull.Value),
                        VeritabaniYardimcisi.P("@ds", cbDurum.Text == "Oynandi" ? (object)(int)nDepSkor.Value : DBNull.Value),
                        VeritabaniYardimcisi.P("@k", (object)kazananId ?? DBNull.Value),
                        VeritabaniYardimcisi.P("@a", BosNull(cbAsama.Text)),
                        VeritabaniYardimcisi.P("@du", cbDurum.Text),
                        VeritabaniYardimcisi.P("@n", BosNull(tbNotlar.Text)),
                        VeritabaniYardimcisi.P("@id", seciliId.Value));
                    MessageBox.Show("Maç güncellendi.");
                }
                else
                {
                    VeritabaniYardimcisi.Calistir(
                        @"INSERT INTO Maclar (TurnuvaId, EvSahibiTakimId, DeplasmanTakimId, MacTarihi,
                                              EvSahibiSkor, DeplasmanSkor, KazananTakimId, Asama, Durum, Notlar)
                          VALUES (@t, @e, @d, @mt, @es, @ds, @k, @a, @du, @n)",
                        VeritabaniYardimcisi.P("@t", (int)cbTurnuva.SelectedValue),
                        VeritabaniYardimcisi.P("@e", evId),
                        VeritabaniYardimcisi.P("@d", depId),
                        VeritabaniYardimcisi.P("@mt", dtTarih.Value),
                        VeritabaniYardimcisi.P("@es", cbDurum.Text == "Oynandi" ? (object)(int)nEvSkor.Value : DBNull.Value),
                        VeritabaniYardimcisi.P("@ds", cbDurum.Text == "Oynandi" ? (object)(int)nDepSkor.Value : DBNull.Value),
                        VeritabaniYardimcisi.P("@k", (object)kazananId ?? DBNull.Value),
                        VeritabaniYardimcisi.P("@a", BosNull(cbAsama.Text)),
                        VeritabaniYardimcisi.P("@du", cbDurum.Text),
                        VeritabaniYardimcisi.P("@n", BosNull(tbNotlar.Text)));
                    MessageBox.Show("Maç eklendi.");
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
                MessageBox.Show("Silmek için maç seçin.");
                return;
            }
            if (MessageBox.Show("Bu maçı silmek istediğinize emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                VeritabaniYardimcisi.Calistir(
                    "DELETE FROM Maclar WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                MessageBox.Show("Maç silindi.");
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
            if (cbTurnuva.Items.Count > 0) cbTurnuva.SelectedIndex = 0;
            if (cbEvSahibi.Items.Count > 0) cbEvSahibi.SelectedIndex = 0;
            if (cbDeplasman.Items.Count > 0) cbDeplasman.SelectedIndex = 0;
            dtTarih.Value = DateTime.Now;
            nEvSkor.Value = 0;
            nDepSkor.Value = 0;
            cbAsama.SelectedIndex = -1;
            cbAsama.Text = "";
            cbDurum.SelectedIndex = 0;
            tbNotlar.Clear();
            lblKazanan.Text = "Kazanan: -";
            grid.ClearSelection();
        }

        private static object BosNull(string s) =>
            string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
    }
}
