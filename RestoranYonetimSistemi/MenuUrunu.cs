
using System.Collections.Generic;

namespace RestoranYonetimSistemi
{
    public abstract class MenuUrunu
    {
        public int Id { get; private set; }
        public string Ad { get; private set; }
        public decimal Fiyat { get; private set; }

        public List<string> Icerikler { get; private set; }
        public List<string> Alerjenler { get; private set; }

        protected MenuUrunu(int id, string ad, decimal fiyat,
            List<string> icerikler, List<string> alerjenler)
        {
            Id = id;
            Ad = ad;
            Fiyat = fiyat;
            Icerikler = new List<string>(icerikler);
            Alerjenler = new List<string>(alerjenler);
        }

        public abstract string KategoriGetir();

        public virtual string BilgiGetir()
        {
            return $"{Ad} - {Fiyat:N2} TL";
        }

        public override string ToString()
        {
            return BilgiGetir();
        }
    }
}

