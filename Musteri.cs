using System.Collections.Generic;

namespace BankaOtomasyonu
{
    public abstract class Musteri
    {
        public int MusteriNo { get; set; }
        public string Ad { get; set; }
        public string SoyadUnvan { get; set; }
        public List<Hesap> Hesaplar { get; set; }

        public Musteri()
        {
            Hesaplar = new List<Hesap>();
        }

        public abstract decimal HavaleUcretiHesapla(decimal tutar);
    }

    public class BireyselMusteri : Musteri
    {
        public override decimal HavaleUcretiHesapla(decimal tutar)
        {
            return tutar * 0.02m;
        }
    }

    public class TicariMusteri : Musteri
    {
        public override decimal HavaleUcretiHesapla(decimal tutar)
        {
            return 0; // Ticari müşteriden havale ücreti alınmaz
        }
    }
}
