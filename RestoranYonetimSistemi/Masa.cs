
namespace RestoranYonetimSistemi
{
    public enum MasaDurumu
    {
        Bos,
        Dolu,
        Rezerve
    }

    public class Masa
    {
        public int MasaNo { get; private set; }
        public int Kapasite { get; private set; }
        public MasaDurumu Durum { get; private set; }

        public Masa(int masaNo, int kapasite)
        {
            MasaNo = masaNo;
            Kapasite = kapasite;
            Durum = MasaDurumu.Bos;
        }

        public void DurumDegistir(MasaDurumu yeniDurum)
        {
            Durum = yeniDurum;
        }
        public override string ToString()
        {
            return $"Masa {MasaNo} - {Kapasite} Kişilik";
        }
    }
}
