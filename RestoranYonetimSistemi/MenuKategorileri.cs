
using System.Collections.Generic;

namespace RestoranYonetimSistemi
{
    public class AnaYemek : MenuUrunu
    {
        public AnaYemek(int id, string ad, decimal fiyat,
            List<string> icerikler, List<string> alerjenler)
            : base(id, ad, fiyat, icerikler, alerjenler)
        {
        }

        public override string KategoriGetir()
        {
            return "Ana Yemek";
        }
    }

    public class Corba : MenuUrunu
    {
        public Corba(int id, string ad, decimal fiyat,
            List<string> icerikler, List<string> alerjenler)
            : base(id, ad, fiyat, icerikler, alerjenler)
        {
        }

        public override string KategoriGetir()
        {
            return "Çorba";
        }
    }

    public class Tatli : MenuUrunu
    {
        public Tatli(int id, string ad, decimal fiyat,
            List<string> icerikler, List<string> alerjenler)
            : base(id, ad, fiyat, icerikler, alerjenler)
        {
        }

        public override string KategoriGetir()
        {
            return "Tatlı";
        }
    }

    public class Icecek : MenuUrunu
    {
        public Icecek(int id, string ad, decimal fiyat,
            List<string> icerikler, List<string> alerjenler)
            : base(id, ad, fiyat, icerikler, alerjenler)
        {
        }

        public override string KategoriGetir()
        {
            return "İçecek";
        }
    }

    public class Salata : MenuUrunu
    {
        public Salata(int id, string ad, decimal fiyat,
            List<string> icerikler, List<string> alerjenler)
            : base(id, ad, fiyat, icerikler, alerjenler)
        {
        }

        public override string KategoriGetir()
        {
            return "Salata";
        }
    }
}
