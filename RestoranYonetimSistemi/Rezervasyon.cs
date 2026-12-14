
namespace RestoranYonetimSistemi
{
    public class Rezervasyon
    {
        public int RezervasyonId { get; private set; }

        public string MusteriAdi { get; private set; }
        public string Telefon { get; private set; }
        public DateTime TarihSaat { get; private set; }
        public int KisiSayisi { get; private set; }
        public Masa SecilenMasa { get; private set; }
        public string Notlar { get; private set; }

        public Rezervasyon(string musteriAdi, string telefon,
            DateTime tarihSaat, int kisiSayisi,
            Masa secilenMasa, string notlar,
            int rezervasyonId = 0)
        {
            RezervasyonId = rezervasyonId;
            MusteriAdi = musteriAdi;
            Telefon = telefon;
            TarihSaat = tarihSaat;
            KisiSayisi = kisiSayisi;
            SecilenMasa = secilenMasa;
            Notlar = notlar;
        }

        public void IdBelirle(int id)
        {
            RezervasyonId = id;
        }
    }
}
