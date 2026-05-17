using System;

namespace ESporYonetimSistemi.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; }
        public string SifreHash { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public DateTime KayitTarihi { get; set; }
        public bool Aktif { get; set; }

        public bool AdminMi => string.Equals(Rol, "Admin", StringComparison.OrdinalIgnoreCase);
    }
}
