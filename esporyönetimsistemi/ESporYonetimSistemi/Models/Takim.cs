using System;

namespace ESporYonetimSistemi.Models
{
    public class Takim
    {
        public int Id { get; set; }
        public string TakimAdi { get; set; }
        public string KisaAd { get; set; }
        public string Ulke { get; set; }
        public DateTime? KurulusTarihi { get; set; }
        public string Aciklama { get; set; }
        public byte[] Logo { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        public override string ToString()
        {
            return string.IsNullOrEmpty(KisaAd) ? TakimAdi : $"{TakimAdi} ({KisaAd})";
        }
    }
}
