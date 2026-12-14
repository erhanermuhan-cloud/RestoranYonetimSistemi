
namespace RestoranYonetimSistemi
{
    public abstract class Alerjen
    {
        public string Ad { get; private set; }

        protected Alerjen(string ad)
        {
            Ad = ad;
        }

        public abstract string GrupGetir();
    }

    public class TahilAlerjeni : Alerjen
    {
        public TahilAlerjeni(string ad) : base(ad)
        {
        }

        public override string GrupGetir()
        {
            return "Tahıllar";
        }
    }

    public class SutAlerjeni : Alerjen
    {
        public SutAlerjeni(string ad) : base(ad)
        {
        }

        public override string GrupGetir()
        {
            return "Süt ve Süt Ürünleri";
        }
    }

    public class TohumAlerjeni : Alerjen
    {
        public TohumAlerjeni(string ad) : base(ad)
        {
        }

        public override string GrupGetir()
        {
            return "Tohumlar";
        }
    }

    public class KuruyemisAlerjeni : Alerjen
    {
        public KuruyemisAlerjeni(string ad) : base(ad)
        {
        }

        public override string GrupGetir()
        {
            return "Sert Kabuklu Yemişler";
        }
    }

    public class DigerAlerjen : Alerjen
    {
        public DigerAlerjen(string ad) : base(ad)
        {
        }

        public override string GrupGetir()
        {
            return "Diğer";
        }
    }

    public static class AlerjenYoneticisi
    {
        public static Alerjen Olustur(string ad)
        {
            return ad switch
            {
                "Gluten" => new TahilAlerjeni(ad),
                "Süt" => new SutAlerjeni(ad),
                "Susam" => new TohumAlerjeni(ad),
                "Antep Fıstığı" => new KuruyemisAlerjeni(ad),
                _ => new DigerAlerjen(ad)
            };
        }
    }
}
