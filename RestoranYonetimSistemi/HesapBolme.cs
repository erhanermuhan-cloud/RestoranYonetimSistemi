
using System;
using System.Collections.Generic;

namespace RestoranYonetimSistemi
{
    public static class HesapBolme
    {
        public static List<decimal> EsitBol(
            decimal toplam, int kisiSayisi)
        {
            if (kisiSayisi <= 0 || toplam < 0)
            {
                throw new ArgumentException(
                    "Geçersiz hesap bilgileri!");
            }

            List<decimal> sonuclar = new List<decimal>();

            decimal kisiBasi =
                Math.Floor(toplam / kisiSayisi * 100) / 100;

            decimal kalan = toplam;

            for (int i = 1; i <= kisiSayisi; i++)
            {
                decimal tutar = i == kisiSayisi
                    ? kalan
                    : kisiBasi;

                sonuclar.Add(tutar);
                kalan -= tutar;
            }

            return sonuclar;
        }

        public static decimal UrunBazliHesapla(
            decimal birimFiyat, int adet)
        {
            if (adet <= 0 || birimFiyat < 0)
            {
                throw new ArgumentException(
                    "Geçersiz ürün bilgileri!");
            }

            return birimFiyat * adet;
        }
    }
}
