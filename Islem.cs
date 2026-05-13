using System;

namespace BankaOtomasyonu
{
    public class Islem
    {
        public DateTime Tarih { get; set; }
        public string IslemTipi { get; set; }
        public decimal Tutar { get; set; }
        public string Aciklama { get; set; }
    }
}
