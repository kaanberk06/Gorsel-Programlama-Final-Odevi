using ESporYonetimSistemi.Models;

namespace ESporYonetimSistemi.Data
{
    /// <summary>
    /// Uygulama boyunca aktif kullanıcıyı tutar.
    /// </summary>
    public static class Oturum
    {
        public static Kullanici AktifKullanici { get; set; }

        public static bool AdminMi => AktifKullanici != null && AktifKullanici.AdminMi;

        public static void Cikis()
        {
            AktifKullanici = null;
        }
    }
}
