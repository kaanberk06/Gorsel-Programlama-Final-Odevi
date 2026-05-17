using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;

namespace ESporYonetimSistemi.Forms
{
    public class KayitForm : Form
    {
        private TextBox tbAdSoyad;
        private TextBox tbKullaniciAdi;
        private TextBox tbEmail;
        private TextBox tbSifre;
        private TextBox tbSifreTekrar;
        private Label lblHata;

        public string YeniKullaniciAdi { get; private set; }

        public KayitForm()
        {
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "Yeni Kullanıcı Kaydı";
            Size = new Size(460, 620);
            Tema.FormStyle(this);

            var pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Tema.Vurgu
            };
            Controls.Add(pnlUst);

            var lblBaslik = new Label
            {
                Text = "KAYIT OL",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlUst.Controls.Add(lblBaslik);

            int y = 110;
            tbAdSoyad        = AlanEkle("Ad Soyad", ref y);
            tbKullaniciAdi   = AlanEkle("Kullanıcı Adı", ref y);
            tbEmail          = AlanEkle("E-posta (opsiyonel)", ref y);
            tbSifre          = AlanEkle("Şifre", ref y, sifre: true);
            tbSifreTekrar    = AlanEkle("Şifre Tekrar", ref y, sifre: true);

            lblHata = new Label
            {
                Location = new Point(40, y + 5),
                Size = new Size(380, 25),
                ForeColor = Tema.Vurgu,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(lblHata);

            var btnKayit = Tema.ModernButon("KAYDI TAMAMLA");
            btnKayit.Location = new Point(40, y + 35);
            btnKayit.Size = new Size(380, 45);
            btnKayit.Click += BtnKayit_Click;
            Controls.Add(btnKayit);

            var btnIptal = Tema.ModernButon("İptal", Tema.PanelAcik);
            btnIptal.Location = new Point(40, y + 88);
            btnIptal.Size = new Size(380, 38);
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnIptal);

            AcceptButton = btnKayit;
        }

        private TextBox AlanEkle(string etiket, ref int y, bool sifre = false)
        {
            var lbl = Tema.ModernLabel(etiket);
            lbl.Location = new Point(40, y);
            Controls.Add(lbl);

            var tb = Tema.ModernTextBox();
            tb.Location = new Point(40, y + 22);
            tb.Width = 380;
            if (sifre) tb.UseSystemPasswordChar = true;
            Controls.Add(tb);
            y += 65;
            return tb;
        }

        private void BtnKayit_Click(object sender, EventArgs e)
        {
            lblHata.Text = "";

            string adSoyad = tbAdSoyad.Text.Trim();
            string kullaniciAdi = tbKullaniciAdi.Text.Trim();
            string email = tbEmail.Text.Trim();
            string sifre = tbSifre.Text;
            string sifreTekrar = tbSifreTekrar.Text;

            if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                lblHata.Text = "Ad Soyad, Kullanıcı Adı ve Şifre zorunludur.";
                return;
            }

            if (kullaniciAdi.Length < 3)
            {
                lblHata.Text = "Kullanıcı adı en az 3 karakter olmalı.";
                return;
            }

            if (sifre.Length < 6)
            {
                lblHata.Text = "Şifre en az 6 karakter olmalı.";
                return;
            }

            if (sifre != sifreTekrar)
            {
                lblHata.Text = "Şifreler eşleşmiyor.";
                return;
            }

            if (!string.IsNullOrEmpty(email) &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblHata.Text = "Geçersiz e-posta formatı.";
                return;
            }

            try
            {
                var mevcut = VeritabaniYardimcisi.TekDeger(
                    "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @k",
                    VeritabaniYardimcisi.P("@k", kullaniciAdi));

                if ((int)mevcut > 0)
                {
                    lblHata.Text = "Bu kullanıcı adı zaten kullanılıyor.";
                    return;
                }

                VeritabaniYardimcisi.Calistir(
                    @"INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, AdSoyad, Email, Rol)
                      VALUES (@k, @h, @a, @e, 'Kullanici')",
                    VeritabaniYardimcisi.P("@k", kullaniciAdi),
                    VeritabaniYardimcisi.P("@h", SifreYardimcisi.Hashle(sifre)),
                    VeritabaniYardimcisi.P("@a", adSoyad),
                    VeritabaniYardimcisi.P("@e", string.IsNullOrEmpty(email) ? null : email));

                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                YeniKullaniciAdi = kullaniciAdi;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                lblHata.Text = "Hata: " + ex.Message;
            }
        }
    }
}
