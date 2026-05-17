using System;

namespace ESporYonetimSistemi.Models
{
    public class Turnuva
    {
        public int Id { get; set; }
        public string TurnuvaAdi { get; set; }
        public string Oyun { get; set; }
        public string Format { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public decimal? OdulHavuzu { get; set; }
        public int? MaxTakimSayisi { get; set; }
        public string Sehir { get; set; }
        public string Durum { get; set; }
        public string Aciklama { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        public override string ToString() => TurnuvaAdi;
    }
}
