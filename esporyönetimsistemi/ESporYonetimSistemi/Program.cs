using System;
using System.Windows.Forms;
using ESporYonetimSistemi.Data;
using ESporYonetimSistemi.Forms;

namespace ESporYonetimSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                VeritabaniYardimcisi.VeritabaniniHazirla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı bağlantısı kurulamadı.\n\nHata: " + ex.Message +
                    "\n\nLocalDB'nin kurulu olduğundan emin olun.",
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new GirisForm());
        }
    }
}
