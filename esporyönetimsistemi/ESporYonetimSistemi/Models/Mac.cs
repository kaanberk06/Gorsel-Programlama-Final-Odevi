using System;

namespace ESporYonetimSistemi.Models
{
    public class Mac
    {
        public int Id { get; set; }
        public int TurnuvaId { get; set; }
        public string TurnuvaAdi { get; set; } // join
        public int EvSahibiTakimId { get; set; }
        public string EvSahibiAdi { get; set; } // join
        public int DeplasmanTakimId { get; set; }
        public string DeplasmanAdi { get; set; } // join
        public DateTime MacTarihi { get; set; }
        public int? EvSahibiSkor { get; set; }
        public int? DeplasmanSkor { get; set; }
        public int? KazananTakimId { get; set; }
        public string KazananAdi { get; set; } // join
        public string Asama { get; set; }
        public string Durum { get; set; }
        public string Notlar { get; set; }

        public string SkorMetni
        {
            get
            {
                if (EvSahibiSkor.HasValue && DeplasmanSkor.HasValue)
                    return $"{EvSahibiSkor} - {DeplasmanSkor}";
                return "vs";
            }
        }
    }
}
