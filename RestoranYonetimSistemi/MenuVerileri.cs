
using System.Collections.Generic;

namespace RestoranYonetimSistemi
{
    public static class MenuVerileri
    {
        public static List<MenuUrunu> MenuOlustur()
        {
            return new List<MenuUrunu>
            {
                new Corba(1, "Mercimek Çorbası", 90m,
                    new() { "Mercimek", "Soğan", "Tereyağı", "Un" },
                    new() { "Süt", "Gluten" }),

                new Corba(2, "Ezogelin Çorbası", 100m,
                    new() { "Mercimek", "Bulgur", "Pirinç" },
                    new() { "Gluten" }),

                new AnaYemek(3, "Adana Kebap", 320m,
                    new() { "Kıyma", "Biber", "Baharat", "Lavaş" },
                    new() { "Gluten" }),

                new AnaYemek(4, "İskender Kebap", 350m,
                    new() { "Döner", "Yoğurt", "Pide", "Tereyağı" },
                    new() { "Gluten", "Süt" }),

                new AnaYemek(5, "Izgara Tavuk", 250m,
                    new() { "Tavuk", "Zeytinyağı", "Baharat" },
                    new()),

                new AnaYemek(6, "Karışık Pizza", 280m,
                    new() { "Un", "Peynir", "Sucuk", "Domates" },
                    new() { "Gluten", "Süt" }),

                new AnaYemek(7, "Hamburger", 260m,
                    new() { "Ekmek", "Köfte", "Peynir", "Susam" },
                    new() { "Gluten", "Süt", "Susam" }),

                new Salata(8, "Çoban Salata", 110m,
                    new() { "Domates", "Salatalık", "Soğan" },
                    new()),

                new Salata(9, "Sezar Salata", 180m,
                    new() { "Marul", "Tavuk", "Peynir", "Kruton" },
                    new() { "Süt", "Gluten" }),

                new Tatli(10, "Baklava", 150m,
                    new() { "Yufka", "Fıstık", "Tereyağı", "Şeker" },
                    new() { "Gluten", "Antep Fıstığı", "Süt" }),

                new Tatli(11, "Sütlaç", 120m,
                    new() { "Süt", "Pirinç", "Şeker" },
                    new() { "Süt" }),

                new Tatli(12, "Künefe", 170m,
                    new() { "Kadayıf", "Peynir", "Tereyağı" },
                    new() { "Gluten", "Süt" }),

                new Icecek(13, "Çay", 30m,
                    new() { "Çay", "Su" },
                    new()),

                new Icecek(14, "Türk Kahvesi", 65m,
                    new() { "Kahve", "Su" },
                    new()),

                new Icecek(15, "Ayran", 45m,
                    new() { "Yoğurt", "Su", "Tuz" },
                    new() { "Süt" }),

                new Icecek(16, "Limonata", 75m,
                    new() { "Limon", "Su", "Şeker" },
                    new()),

                new Icecek(17, "Su", 20m,
                    new() { "Su" },
                    new())
            };
        }
    }
}
