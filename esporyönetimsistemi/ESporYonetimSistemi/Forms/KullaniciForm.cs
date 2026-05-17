using System;
using System.Drawing;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;

namespace ESporYonetimSistemi.Forms
{
    public class KullaniciForm : Form
    {
        private DataGridView grid;
        private TextBox tbArama;
        private int? seciliId;

        public KullaniciForm()
        {
            ArayuzuOlustur();
            Yukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "Kullanıcı Yönetimi";
            BackColor = Tema.ArkaPlan;
            ForeColor = Tema.Metin;
            Font = Tema.NormalFont;
            Size = new Size(1280, 720);

            var lblBaslik = new Label
            {
                Text = "Kullanıcı Yönetimi (Admin)",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(lblBaslik);

            var lblBilgi = new Label
            {
                Text = "Burada sistem kullanıcılarını yönetebilirsiniz.",
                Font = Tema.NormalFont,
                ForeColor = Tema.MetinSilik,
                AutoSize = true,
                Location = new Point(22, 55)
            };
            Controls.Add(lblBilgi);

            var lblAra = Tema.ModernLabel("Ara:");
            lblAra.Location = new Point(20, 95);
            Controls.Add(lblAra);

            tbArama = Tema.ModernTextBox();
            tbArama.Location = new Point(60, 90);
            tbArama.Width = 400;
            tbArama.TextChanged += (s, e) => Yukle();
            Controls.Add(tbArama);

            // Butonlar
            var btnRolDegis = Tema.ModernButon("Rolü Değiştir (Admin/Kullanıcı)", Tema.VurguMavi);
            btnRolDegis.Location = new Point(480, 88);
            btnRolDegis.Size = new Size(240, 34);
            btnRolDegis.Click += BtnRolDegis_Click;
            Controls.Add(btnRolDegis);

            var btnDurumDegis = Tema.ModernButon("Aktif/Pasif Yap", Tema.UyariSari);
            btnDurumDegis.Location = new Point(730, 88);
            btnDurumDegis.Size = new Size(180, 34);
            btnDurumDegis.Click += BtnDurumDegis_Click;
            Controls.Add(btnDurumDegis);

            var btnSil = Tema.ModernButon("Sil", Tema.Vurgu);
            btnSil.Location = new Point(920, 88);
            btnSil.Size = new Size(120, 34);
            btnSil.Click += BtnSil_Click;
            Controls.Add(btnSil);

            var btnSifre = Tema.ModernButon("Şifre Sıfırla", Tema.PanelAcik);
            btnSifre.Location = new Point(1050, 88);
            btnSifre.Size = new Size(190, 34);
            btnSifre.Click += BtnSifre_Click;
            Controls.Add(btnSifre);

            grid = new DataGridView
            {
                Location = new Point(20, 140),
                Size = new Size(1220, 525)
            };
            Tema.GridStyle(grid);
            grid.SelectionChanged += (s, e) =>
            {
                if (grid.CurrentRow != null && grid.CurrentRow.Cells["Id"].Value != null)
                    seciliId = (int)grid.CurrentRow.Cells["Id"].Value;
            };
            Controls.Add(grid);
        }

        private void Yukle()
        {
            try
            {
                string filtre = "%" + (tbArama?.Text ?? "") + "%";
                var dt = VeritabaniYardimcisi.Sorgula(
                    @"SELECT Id, KullaniciAdi AS [Kullanıcı Adı], AdSoyad AS [Ad Soyad],
                             ISNULL(Email,'-') AS Email, Rol,
                             KayitTarihi AS [Kayıt Tarihi],
                             CASE WHEN Aktif=1 THEN 'Aktif' ELSE 'Pasif' END AS Durum
                      FROM Kullanicilar
                      WHERE KullaniciAdi LIKE @f OR AdSoyad LIKE @f OR ISNULL(Email,'') LIKE @f
                      ORDER BY KayitTarihi DESC",
                    VeritabaniYardimcisi.P("@f", filtre));
                grid.DataSource = dt;
                if (grid.Columns.Contains("Id")) grid.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnRolDegis_Click(object sender, EventArgs e)
        {
            if (!seciliId.HasValue) { MessageBox.Show("Kullanıcı seçin."); return; }
            if (seciliId.Value == Oturum.AktifKullanici.Id)
            {
                MessageBox.Show("Kendi rolünüzü değiştiremezsiniz!");
                return;
            }
            try
            {
                VeritabaniYardimcisi.Calistir(
                    @"UPDATE Kullanicilar
                      SET Rol = CASE WHEN Rol='Admin' THEN 'Kullanici' ELSE 'Admin' END
                      WHERE Id = @id",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                Yukle();
                MessageBox.Show("Rol değiştirildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnDurumDegis_Click(object sender, EventArgs e)
        {
            if (!seciliId.HasValue) { MessageBox.Show("Kullanıcı seçin."); return; }
            if (seciliId.Value == Oturum.AktifKullanici.Id)
            {
                MessageBox.Show("Kendinizi pasif yapamazsınız!");
                return;
            }
            try
            {
                VeritabaniYardimcisi.Calistir(
                    "UPDATE Kullanicilar SET Aktif = ~Aktif WHERE Id = @id",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                Yukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!seciliId.HasValue) { MessageBox.Show("Kullanıcı seçin."); return; }
            if (seciliId.Value == Oturum.AktifKullanici.Id)
            {
                MessageBox.Show("Kendinizi silemezsiniz!");
                return;
            }
            if (MessageBox.Show("Bu kullanıcıyı silmek istediğinize emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                VeritabaniYardimcisi.Calistir(
                    "DELETE FROM Kullanicilar WHERE Id=@id",
                    VeritabaniYardimcisi.P("@id", seciliId.Value));
                Yukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnSifre_Click(object sender, EventArgs e)
        {
            if (!seciliId.HasValue) { MessageBox.Show("Kullanıcı seçin."); return; }
            using (var dlg = new SifreSifirlaDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(dlg.YeniSifre))
                {
                    try
                    {
                        VeritabaniYardimcisi.Calistir(
                            "UPDATE Kullanicilar SET SifreHash=@h WHERE Id=@id",
                            VeritabaniYardimcisi.P("@h", SifreYardimcisi.Hashle(dlg.YeniSifre)),
                            VeritabaniYardimcisi.P("@id", seciliId.Value));
                        MessageBox.Show("Şifre sıfırlandı.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message);
                    }
                }
            }
        }
    }

    internal class SifreSifirlaDialog : Form
    {
        private TextBox tb;
        public string YeniSifre => tb?.Text;

        public SifreSifirlaDialog()
        {
            Text = "Şifre Sıfırla";
            Size = new Size(380, 200);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Tema.ArkaPlan;
            ForeColor = Tema.Metin;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lbl = new Label
            {
                Text = "Yeni şifre (en az 6 karakter):",
                Location = new Point(20, 25),
                AutoSize = true,
                ForeColor = Tema.Metin
            };
            Controls.Add(lbl);

            tb = Tema.ModernTextBox();
            tb.Location = new Point(20, 55);
            tb.Width = 320;
            Controls.Add(tb);

            var btnOk = Tema.ModernButon("Sıfırla", Tema.BasariYesil);
            btnOk.Location = new Point(20, 100);
            btnOk.Size = new Size(150, 38);
            btnOk.Click += (s, e) =>
            {
                if (tb.Text.Length < 6)
                {
                    MessageBox.Show("Şifre en az 6 karakter olmalı.");
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(btnOk);

            var btnIptal = Tema.ModernButon("İptal", Tema.PanelAcik);
            btnIptal.Location = new Point(190, 100);
            btnIptal.Size = new Size(150, 38);
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnIptal);

            AcceptButton = btnOk;
        }
    }
}
