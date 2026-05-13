using System;
using System.Collections.Generic;
using System.Linq;

namespace BankaOtomasyonu
{
    public class Banka
    {
        public List<Musteri> Musteriler { get; set; }
        
        public decimal ToplamGelenPara { get; set; }
        public decimal ToplamCikanPara { get; set; }
        public decimal ToplamHavaleUcreti { get; set; }

        public Banka()
        {
            Musteriler = new List<Musteri>();
        }

        public void MusteriEkle(Musteri musteri)
        {
            if (Musteriler.Any(m => m.MusteriNo == musteri.MusteriNo))
            {
                throw new Exception("Bu müşteri numarası sistemde zaten kayıtlı.");
            }
            Musteriler.Add(musteri);
        }

        public void HesapAc(int musteriNo, int hesapNo)
        {
            var musteri = Musteriler.FirstOrDefault(m => m.MusteriNo == musteriNo);
            if (musteri == null)
            {
                throw new Exception("Müşteri bulunamadı.");
            }

            bool hesapVar = Musteriler.Any(m => m.Hesaplar.Any(h => h.HesapNo == hesapNo));
            if (hesapVar)
            {
                throw new Exception("Bu hesap numarası sistemde zaten mevcut.");
            }

            Hesap yeniHesap = new Hesap
            {
                HesapNo = hesapNo,
                MusteriNo = musteriNo,
                Bakiye = 0
            };
            musteri.Hesaplar.Add(yeniHesap);
        }

        public Hesap HesapBul(int hesapNo)
        {
            foreach (var musteri in Musteriler)
            {
                var hesap = musteri.Hesaplar.FirstOrDefault(h => h.HesapNo == hesapNo);
                if (hesap != null) return hesap;
            }
            return null;
        }

        public void ParaYatir(int hesapNo, decimal tutar)
        {
            if (tutar <= 0) throw new Exception("Yatırılacak tutar sıfırdan büyük olmalıdır.");

            var hesap = HesapBul(hesapNo);
            if (hesap == null) throw new Exception("Hesap bulunamadı.");

            hesap.Bakiye += tutar;
            hesap.Islemler.Add(new Islem { Tarih = DateTime.Now, IslemTipi = "Para Yatırma", Tutar = tutar, Aciklama = "Hesaba para yatırıldı" });
            
            ToplamGelenPara += tutar;
        }

        public void ParaCek(int hesapNo, decimal tutar)
        {
            if (tutar <= 0) throw new Exception("Çekilecek tutar sıfırdan büyük olmalıdır.");

            var hesap = HesapBul(hesapNo);
            if (hesap == null) throw new Exception("Hesap bulunamadı.");

            if (hesap.SonIslemTarihi.Date != DateTime.Today)
            {
                hesap.GunlukCekilenTutar = 0;
                hesap.SonIslemTarihi = DateTime.Today;
            }

            if (hesap.GunlukCekilenTutar + tutar > 750)
            {
                throw new Exception("Günlük maksimum para çekme limitini (750 TL) aşıyorsunuz.");
            }

            if (hesap.Bakiye + hesap.EkHesapLimiti < tutar)
            {
                throw new Exception("Bakiye ve ek hesap limiti yetersiz.");
            }

            hesap.Bakiye -= tutar;
            hesap.GunlukCekilenTutar += tutar;
            hesap.Islemler.Add(new Islem { Tarih = DateTime.Now, IslemTipi = "Para Çekme", Tutar = tutar, Aciklama = "Hesaptan para çekildi" });

            ToplamCikanPara += tutar;
        }

        public void HavaleYap(int gonderenHesapNo, int aliciHesapNo, decimal tutar)
        {
            if (tutar <= 0) throw new Exception("Havale tutarı sıfırdan büyük olmalıdır.");
            if (gonderenHesapNo == aliciHesapNo) throw new Exception("Aynı hesaba havale yapılamaz.");

            var gonderenHesap = HesapBul(gonderenHesapNo);
            var aliciHesap = HesapBul(aliciHesapNo);

            if (gonderenHesap == null) throw new Exception("Gönderen hesap bulunamadı.");
            if (aliciHesap == null) throw new Exception("Alıcı hesap bulunamadı.");

            var gonderenMusteri = Musteriler.FirstOrDefault(m => m.MusteriNo == gonderenHesap.MusteriNo);
            decimal ucret = gonderenMusteri.HavaleUcretiHesapla(tutar);
            decimal toplamCikis = tutar + ucret;

            if (gonderenHesap.Bakiye + gonderenHesap.EkHesapLimiti < toplamCikis)
            {
                throw new Exception("Bakiye ve ek hesap limiti havale işlemi için yetersiz.");
            }

            gonderenHesap.Bakiye -= toplamCikis;
            aliciHesap.Bakiye += tutar;

            gonderenHesap.Islemler.Add(new Islem { Tarih = DateTime.Now, IslemTipi = "Havale Gönderildi", Tutar = tutar, Aciklama = $"Alıcı No: {aliciHesapNo} (Kesilen Ücret: {ucret} TL)" });
            aliciHesap.Islemler.Add(new Islem { Tarih = DateTime.Now, IslemTipi = "Havale Alındı", Tutar = tutar, Aciklama = $"Gönderen No: {gonderenHesapNo}" });

            ToplamHavaleUcreti += ucret;
        }

        public void HesapKapat(int hesapNo)
        {
            var hesap = HesapBul(hesapNo);
            if (hesap == null) throw new Exception("Hesap bulunamadı.");

            if (hesap.Bakiye != 0)
            {
                throw new Exception("Sadece bakiyesi 0 olan hesaplar kapatılabilir.");
            }

            var musteri = Musteriler.FirstOrDefault(m => m.MusteriNo == hesap.MusteriNo);
            musteri.Hesaplar.Remove(hesap);
        }

        public decimal ToplamBakiyeGetir()
        {
            return Musteriler.SelectMany(m => m.Hesaplar).Sum(h => h.Bakiye);
        }
    }
}
