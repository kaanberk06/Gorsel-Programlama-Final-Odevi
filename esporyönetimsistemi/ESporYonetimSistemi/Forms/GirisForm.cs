using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;
using ESporYonetimSistemi.Models;

namespace ESporYonetimSistemi.Forms
{
    public class GirisForm : Form
    {
        private TextBox tbKullaniciAdi;
        private TextBox tbSifre;
        private Button btnGiris;
        private Button btnKayit;
        private Label lblHata;

        public GirisForm()
        {
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "E-Spor Yönetim Sistemi - Giriş";
            Size = new Size(460, 580);
            Tema.FormStyle(this);

            // Üst bar (logo alanı)
            var pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 180,
                BackColor = Tema.Vurgu
            };
            Controls.Add(pnlUst);

            var lblLogo = new Label
            {
                Text = "E-SPOR",
                Font = new Font("Segoe UI", 36F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100
            };
            pnlUst.Controls.Add(lblLogo);

            var lblAltBaslik = new Label
            {
                Text = "Takım & Turnuva Yönetim Sistemi",
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30,
                Top = 100
            };
            pnlUst.Controls.Add(lblAltBaslik);

            // Form alanı
            var pnlForm = new Panel
            {
                Location = new Point(40, 210),
                Size = new Size(380, 330),
                BackColor = Color.Transparent
            };
            Controls.Add(pnlForm);

            var lblKA = Tema.ModernLabel("Kullanıcı Adı");
            lblKA.Location = new Point(5, 0);
            pnlForm.Controls.Add(lblKA);

            tbKullaniciAdi = Tema.ModernTextBox();
            tbKullaniciAdi.Location = new Point(5, 22);
            tbKullaniciAdi.Width = 370;
            tbKullaniciAdi.Text = "admin";
            pnlForm.Controls.Add(tbKullaniciAdi);

            var lblSifre = Tema.ModernLabel("Şifre");
            lblSifre.Location = new Point(5, 60);
            pnlForm.Controls.Add(lblSifre);

            tbSifre = Tema.ModernTextBox();
            tbSifre.Location = new Point(5, 82);
            tbSifre.Width = 370;
            tbSifre.UseSystemPasswordChar = true;
            pnlForm.Controls.Add(tbSifre);

            lblHata = new Label
            {
                Location = new Point(5, 120),
                Size = new Size(370, 25),
                ForeColor = Tema.Vurgu,
                Font = Tema.NormalFont,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlForm.Controls.Add(lblHata);

            btnGiris = Tema.ModernButon("GİRİŞ YAP");
            btnGiris.Location = new Point(5, 155);
            btnGiris.Size = new Size(370, 45);
            btnGiris.Click += BtnGiris_Click;
            pnlForm.Controls.Add(btnGiris);

            btnKayit = Tema.ModernButon("Hesabın yok mu? Kayıt Ol", Tema.PanelAcik);
            btnKayit.Location = new Point(5, 210);
            btnKayit.Size = new Size(370, 40);
            btnKayit.Click += BtnKayit_Click;
            pnlForm.Controls.Add(btnKayit);

            var lblBilgi = new Label
            {
                Text = "Varsayılan: admin / admin123",
                ForeColor = Tema.MetinSilik,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(5, 270),
                Size = new Size(370, 20)
            };
            pnlForm.Controls.Add(lblBilgi);

            AcceptButton = btnGiris;
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            lblHata.Text = "";
            string kullaniciAdi = tbKullaniciAdi.Text.Trim();
            string sifre = tbSifre.Text;

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                lblHata.Text = "Kullanıcı adı ve şifre boş bırakılamaz.";
                return;
            }

            try
            {
                const string sql = @"SELECT Id, KullaniciAdi, SifreHash, AdSoyad, Email, Rol, KayitTarihi, Aktif
                                     FROM Kullanicilar WHERE KullaniciAdi = @k";
                var dt = VeritabaniYardimcisi.Sorgula(sql,
                    VeritabaniYardimcisi.P("@k", kullaniciAdi));

                if (dt.Rows.Count == 0)
                {
                    lblHata.Text = "Kullanıcı bulunamadı.";
                    return;
                }

                var row = dt.Rows[0];
                if (!(bool)row["Aktif"])
                {
                    lblHata.Text = "Hesabınız devre dışı bırakılmış.";
                    return;
                }

                if (!SifreYardimcisi.Dogrula(sifre, row["SifreHash"].ToString()))
                {
                    lblHata.Text = "Şifre hatalı.";
                    return;
                }

                Oturum.AktifKullanici = new Kullanici
                {
                    Id = (int)row["Id"],
                    KullaniciAdi = row["KullaniciAdi"].ToString(),
                    SifreHash = row["SifreHash"].ToString(),
                    AdSoyad = row["AdSoyad"].ToString(),
                    Email = row["Email"] == DBNull.Value ? null : row["Email"].ToString(),
                    Rol = row["Rol"].ToString(),
                    KayitTarihi = (DateTime)row["KayitTarihi"],
                    Aktif = (bool)row["Aktif"]
                };

                Hide();
                using (var ana = new AnaForm())
                {
                    ana.ShowDialog();
                }
                tbSifre.Clear();
                Oturum.Cikis();
                Show();
            }
            catch (SqlException ex)
            {
                lblHata.Text = "Veritabanı hatası: " + ex.Message;
            }
        }

        private void BtnKayit_Click(object sender, EventArgs e)
        {
            using (var kayit = new KayitForm())
            {
                if (kayit.ShowDialog() == DialogResult.OK)
                {
                    tbKullaniciAdi.Text = kayit.YeniKullaniciAdi;
                    tbSifre.Focus();
                }
            }
        }
    }
}
