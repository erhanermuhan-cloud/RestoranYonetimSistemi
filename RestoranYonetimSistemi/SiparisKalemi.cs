
using System;

namespace RestoranYonetimSistemi
{
    public class SiparisKalemi
    {
        public MenuUrunu Urun { get; private set; }
        public int Adet { get; private set; }
        public decimal BirimFiyat { get; private set; }

        public decimal ToplamFiyat
        {
            get { return BirimFiyat * Adet; }
        }

        public SiparisKalemi(MenuUrunu urun, int adet,
     decimal? birimFiyat = null)
        {
            if (adet <= 0)
            {
                throw new ArgumentException(
                    "Ürün adedi sıfırdan büyük olmalıdır.");
            }

            Urun = urun;
            Adet = adet;
            BirimFiyat = birimFiyat ?? urun.Fiyat;
        }

        public void AdetArtir(int adet)
        {
            if (adet <= 0)
            {
                throw new ArgumentException("Geçersiz adet!");
            }

            Adet += adet;
        }
    }
}
