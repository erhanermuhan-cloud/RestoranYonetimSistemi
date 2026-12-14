
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestoranYonetimSistemi
{
    public enum SiparisDurumu
    {
        Bekliyor,
        Hazirlaniyor,
        Hazir,
        TeslimEdildi,
        Odendi
    }

    public class Siparis
    {
        public int SiparisNo { get; private set; }
        public Masa SecilenMasa { get; private set; }
        public DateTime TarihSaat { get; private set; }
        public SiparisDurumu Durum { get; private set; }

        private List<SiparisKalemi> kalemler =
            new List<SiparisKalemi>();

        public IReadOnlyList<SiparisKalemi> Kalemler
        {
            get { return kalemler.AsReadOnly(); }
        }

        public decimal ToplamTutar
        {
            get { return kalemler.Sum(k => k.ToplamFiyat); }
        }

        public Siparis(int siparisNo, Masa masa)
        {
            SiparisNo = siparisNo;
            SecilenMasa = masa;
            TarihSaat = DateTime.Now;
            Durum = SiparisDurumu.Bekliyor;
        }

        public void UrunEkle(MenuUrunu urun, int adet)
        {
            if (Durum != SiparisDurumu.Bekliyor)
            {
                throw new InvalidOperationException(
                    "Bu sipariş artık düzenlenemez.");
            }

            SiparisKalemi? mevcut = kalemler.FirstOrDefault(
                k => k.Urun.Id == urun.Id);

            if (mevcut != null)
            {
                mevcut.AdetArtir(adet);
            }
            else
            {
                kalemler.Add(new SiparisKalemi(urun, adet));
            }
        }

        public void UrunSil(SiparisKalemi kalem)
        {
            if (Durum != SiparisDurumu.Bekliyor)
            {
                throw new InvalidOperationException(
                    "Bu sipariş artık düzenlenemez.");
            }

            kalemler.Remove(kalem);
        }

        public void DurumDegistir(SiparisDurumu yeniDurum)
        {
            if (kalemler.Count == 0 ||
                (int)yeniDurum != (int)Durum + 1)
            {
                throw new InvalidOperationException(
                    "Geçersiz sipariş durumu!");
            }

            Durum = yeniDurum;
        }

        public void IdBelirle(int id)
        {
            SiparisNo = id;
        }

        public void VeritabanindanYukle(
            DateTime tarihSaat, SiparisDurumu durum)
        {
            TarihSaat = tarihSaat;
            Durum = durum;
        }

        public void KalemYukle(MenuUrunu urun,
            int adet, decimal birimFiyat)
        {
            kalemler.Add(
                new SiparisKalemi(urun, adet, birimFiyat));
        }

    }
}
