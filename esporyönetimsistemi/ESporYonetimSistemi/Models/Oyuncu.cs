using System;

namespace ESporYonetimSistemi.Models
{
    public class Oyuncu
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Nickname { get; set; }
        public int? TakimId { get; set; }
        public string TakimAdi { get; set; } // join'den gelir
        public string Pozisyon { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public string Ulke { get; set; }
        public decimal? Maas { get; set; }
        public DateTime? SozlesmeBitis { get; set; }
        public bool Aktif { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        public int? Yas
        {
            get
            {
                if (!DogumTarihi.HasValue) return null;
                var bugun = DateTime.Today;
                var yas = bugun.Year - DogumTarihi.Value.Year;
                if (DogumTarihi.Value.Date > bugun.AddYears(-yas)) yas--;
                return yas;
            }
        }
    }
}
