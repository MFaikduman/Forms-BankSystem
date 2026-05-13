using System;
using System.Collections.Generic;

namespace BankaOtomasyonu
{
    public class Hesap
    {
        public int HesapNo { get; set; }
        public int MusteriNo { get; set; }
        public decimal Bakiye { get; set; }
        public decimal EkHesapLimiti { get; set; }
        public decimal GunlukCekilenTutar { get; set; }
        public DateTime SonIslemTarihi { get; set; }
        public List<Islem> Islemler { get; set; }

        public Hesap()
        {
            Islemler = new List<Islem>();
            EkHesapLimiti = 1000; // Varsayılan ek hesap limiti
            SonIslemTarihi = DateTime.Today;
        }
    }
}
