using System.Linq;
using System.Collections.Generic;
using System;
using Microsoft.Data.SqlClient;

namespace RestoranYonetimSistemi
{
    public static class Veritabani
    {
        private static readonly string baglantiCumlesi =
            @"Server=(localdb)\MSSQLLocalDB;
              Database=RestoranDB;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection BaglantiOlustur()
        {
            return new SqlConnection(baglantiCumlesi);
        }

        public static bool BaglantiTestEt()
        {
            using SqlConnection baglanti = BaglantiOlustur();

            baglanti.Open();

            return true;
        }

        public static List<Masa> MasalariGetir()
        {
            List<Masa> masalar = new List<Masa>();

            using SqlConnection baglanti = BaglantiOlustur();

            baglanti.Open();

            string sorgu =
                "SELECT MasaNo, Kapasite, Durum " +
                "FROM Masalar ORDER BY MasaNo";

            using SqlCommand komut =
                new SqlCommand(sorgu, baglanti);

            using SqlDataReader okuyucu =
                komut.ExecuteReader();

            while (okuyucu.Read())
            {
                int masaNo = okuyucu.GetInt32(0);
                int kapasite = okuyucu.GetInt32(1);

                Masa masa = new Masa(masaNo, kapasite);

                MasaDurumu durum = Enum.Parse<MasaDurumu>(
                    okuyucu.GetString(2));

                masa.DurumDegistir(durum);

                masalar.Add(masa);
            }

            return masalar;
        }

        public static void MasaDurumuGuncelle(Masa masa)
        {
            using SqlConnection baglanti = BaglantiOlustur();

            baglanti.Open();

            string sorgu =
                "UPDATE Masalar SET Durum = @Durum " +
                "WHERE MasaNo = @MasaNo";

            using SqlCommand komut =
                new SqlCommand(sorgu, baglanti);

            komut.Parameters.Add(
                "@Durum", System.Data.SqlDbType.NVarChar, 20
            ).Value = masa.Durum.ToString();

            komut.Parameters.Add(
                "@MasaNo", System.Data.SqlDbType.Int
            ).Value = masa.MasaNo;

            komut.ExecuteNonQuery();
        }

        public static void RezervasyonEkle(Rezervasyon rezervasyon)
        {
            using SqlConnection baglanti = BaglantiOlustur();

            baglanti.Open();

            string sorgu = @"
        INSERT INTO Rezervasyonlar
        (MusteriAdi, Telefon, TarihSaat,
         KisiSayisi, MasaNo, Notlar)

        OUTPUT INSERTED.RezervasyonId

        VALUES
        (@MusteriAdi, @Telefon, @TarihSaat,
         @KisiSayisi, @MasaNo, @Notlar)";

            using SqlCommand komut =
                new SqlCommand(sorgu, baglanti);

            komut.Parameters.AddWithValue(
                "@MusteriAdi", rezervasyon.MusteriAdi);

            komut.Parameters.AddWithValue(
                "@Telefon", rezervasyon.Telefon);

            komut.Parameters.Add(
                "@TarihSaat", System.Data.SqlDbType.DateTime2
            ).Value = rezervasyon.TarihSaat;

            komut.Parameters.AddWithValue(
                "@KisiSayisi", rezervasyon.KisiSayisi);

            komut.Parameters.AddWithValue(
                "@MasaNo", rezervasyon.SecilenMasa.MasaNo);

            komut.Parameters.AddWithValue(
                "@Notlar", rezervasyon.Notlar ?? "");

            int id = Convert.ToInt32(komut.ExecuteScalar());

            rezervasyon.IdBelirle(id);
        }

        public static List<Rezervasyon> RezervasyonlariGetir(
            List<Masa> masalar)
        {
            List<Rezervasyon> rezervasyonlar =
                new List<Rezervasyon>();

            using SqlConnection baglanti = BaglantiOlustur();

            baglanti.Open();

            string sorgu = @"
        SELECT RezervasyonId, MusteriAdi,
               Telefon, TarihSaat, KisiSayisi,
               MasaNo, Notlar
        FROM Rezervasyonlar
        ORDER BY TarihSaat";

            using SqlCommand komut =
                new SqlCommand(sorgu, baglanti);

            using SqlDataReader okuyucu =
                komut.ExecuteReader();

            while (okuyucu.Read())
            {
                int masaNo = okuyucu.GetInt32(5);

                Masa masa = masalar.First(
                    m => m.MasaNo == masaNo);

                Rezervasyon rezervasyon = new Rezervasyon(
                    okuyucu.GetString(1),
                    okuyucu.GetString(2),
                    okuyucu.GetDateTime(3),
                    okuyucu.GetInt32(4),
                    masa,
                    okuyucu.IsDBNull(6)
                        ? "" : okuyucu.GetString(6),
                    okuyucu.GetInt32(0));

                rezervasyonlar.Add(rezervasyon);
            }

            return rezervasyonlar;
        }

        public static void RezervasyonSil(int rezervasyonId)
        {
            using SqlConnection baglanti = BaglantiOlustur();

            baglanti.Open();

            string sorgu = @"
        DELETE FROM Rezervasyonlar
        WHERE RezervasyonId = @RezervasyonId";

            using SqlCommand komut =
                new SqlCommand(sorgu, baglanti);

            komut.Parameters.AddWithValue(
                "@RezervasyonId", rezervasyonId);

            if (komut.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    "Rezervasyon bulunamadı.");
            }
        }


        public static List<MenuUrunu> MenuyuGetir()
        {
            List<MenuUrunu> menu = new List<MenuUrunu>();

            using SqlConnection baglanti = BaglantiOlustur();

            baglanti.Open();

            Dictionary<int, List<string>> icerikler = new();
            Dictionary<int, List<string>> alerjenler = new();

            using (SqlCommand komut = new SqlCommand(
                "SELECT UrunId, IcerikAdi FROM Icerikler ORDER BY IcerikId",
                baglanti))
            {
                using SqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    int id = okuyucu.GetInt32(0);

                    if (!icerikler.ContainsKey(id))
                        icerikler[id] = new List<string>();

                    icerikler[id].Add(okuyucu.GetString(1));
                }
            }

            using (SqlCommand komut = new SqlCommand(
                "SELECT UrunId, AlerjenAdi FROM Alerjenler ORDER BY AlerjenId",
                baglanti))
            {
                using SqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    int id = okuyucu.GetInt32(0);

                    if (!alerjenler.ContainsKey(id))
                        alerjenler[id] = new List<string>();

                    alerjenler[id].Add(okuyucu.GetString(1));
                }
            }

            using (SqlCommand komut = new SqlCommand(
                "SELECT UrunId, Ad, Fiyat, Kategori " +
                "FROM MenuUrunleri ORDER BY UrunId",
                baglanti))
            {
                using SqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    int id = okuyucu.GetInt32(0);
                    string ad = okuyucu.GetString(1);
                    decimal fiyat = okuyucu.GetDecimal(2);
                    string kategori = okuyucu.GetString(3);

                    List<string> urunIcerikleri =
                        icerikler.ContainsKey(id)
                        ? icerikler[id]
                        : new List<string>();

                    List<string> urunAlerjenleri =
                        alerjenler.ContainsKey(id)
                        ? alerjenler[id]
                        : new List<string>();

                    MenuUrunu urun = kategori switch
                    {
                        "Ana Yemek" => new AnaYemek(id, ad, fiyat,
                            urunIcerikleri, urunAlerjenleri),

                        "Çorba" => new Corba(id, ad, fiyat,
                            urunIcerikleri, urunAlerjenleri),

                        "Salata" => new Salata(id, ad, fiyat,
                            urunIcerikleri, urunAlerjenleri),

                        "Tatlı" => new Tatli(id, ad, fiyat,
                            urunIcerikleri, urunAlerjenleri),

                        "İçecek" => new Icecek(id, ad, fiyat,
                            urunIcerikleri, urunAlerjenleri),

                        _ => throw new InvalidOperationException(
                            "Geçersiz menü kategorisi: " + kategori)
                    };

                    menu.Add(urun);
                }
            }

            return menu;
        }

        public static void SiparisEkle(Siparis siparis)
        {
            using SqlConnection baglanti = BaglantiOlustur();
            baglanti.Open();

            using SqlTransaction islem = baglanti.BeginTransaction();

            try
            {
                string sorgu = @"
            INSERT INTO Siparisler
            (MasaNo, TarihSaat, Durum)
            OUTPUT INSERTED.SiparisId
            VALUES (@MasaNo, @TarihSaat, @Durum)";

                using SqlCommand komut =
                    new SqlCommand(sorgu, baglanti, islem);

                komut.Parameters.AddWithValue(
                    "@MasaNo", siparis.SecilenMasa.MasaNo);

                komut.Parameters.AddWithValue(
                    "@TarihSaat", siparis.TarihSaat);

                komut.Parameters.AddWithValue(
                    "@Durum", siparis.Durum.ToString());

                int siparisId =
                    Convert.ToInt32(komut.ExecuteScalar());

                foreach (SiparisKalemi kalem in siparis.Kalemler)
                {
                    string kalemSorgusu = @"
                INSERT INTO SiparisKalemleri
                (SiparisId, UrunId, Adet, BirimFiyat)
                VALUES
                (@SiparisId, @UrunId, @Adet, @BirimFiyat)";

                    using SqlCommand kalemKomut =
                        new SqlCommand(kalemSorgusu, baglanti, islem);

                    kalemKomut.Parameters.AddWithValue(
                        "@SiparisId", siparisId);

                    kalemKomut.Parameters.AddWithValue(
                        "@UrunId", kalem.Urun.Id);

                    kalemKomut.Parameters.AddWithValue(
                        "@Adet", kalem.Adet);

                    kalemKomut.Parameters.AddWithValue(
                        "@BirimFiyat", kalem.BirimFiyat);

                    kalemKomut.ExecuteNonQuery();
                }

                using SqlCommand masaKomut = new SqlCommand(
                    "UPDATE Masalar SET Durum = N'Dolu' " +
                    "WHERE MasaNo = @MasaNo",
                    baglanti, islem);

                masaKomut.Parameters.AddWithValue(
                    "@MasaNo", siparis.SecilenMasa.MasaNo);

                masaKomut.ExecuteNonQuery();

                islem.Commit();

                siparis.IdBelirle(siparisId);
            }
            catch
            {
                islem.Rollback();
                throw;
            }
        }

        public static void SiparisDurumuGuncelle(
            Siparis siparis)
        {
            using SqlConnection baglanti = BaglantiOlustur();
            baglanti.Open();

            string sorgu = @"
        UPDATE Siparisler
        SET Durum = @Durum
        WHERE SiparisId = @SiparisId";

            using SqlCommand komut =
                new SqlCommand(sorgu, baglanti);

            komut.Parameters.AddWithValue(
                "@Durum", siparis.Durum.ToString());

            komut.Parameters.AddWithValue(
                "@SiparisId", siparis.SiparisNo);

            if (komut.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    "Sipariş bulunamadı.");
            }
        }

        public static List<Siparis> SiparisleriGetir(
            List<Masa> masalar, List<MenuUrunu> menu)
        {
            List<Siparis> siparisler = new List<Siparis>();

            using SqlConnection baglanti = BaglantiOlustur();
            baglanti.Open();

            string sorgu = @"
        SELECT SiparisId, MasaNo, TarihSaat, Durum
        FROM Siparisler
        ORDER BY SiparisId";

            using (SqlCommand komut =
                new SqlCommand(sorgu, baglanti))
            {
                using SqlDataReader okuyucu =
                    komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    int id = okuyucu.GetInt32(0);
                    int masaNo = okuyucu.GetInt32(1);

                    Masa masa = masalar.First(
                        m => m.MasaNo == masaNo);

                    Siparis siparis = new Siparis(id, masa);

                    siparis.VeritabanindanYukle(
                        okuyucu.GetDateTime(2),
                        Enum.Parse<SiparisDurumu>(
                            okuyucu.GetString(3)));

                    siparisler.Add(siparis);
                }
            }

            foreach (Siparis siparis in siparisler)
            {
                string kalemSorgusu = @"
            SELECT UrunId, Adet, BirimFiyat
            FROM SiparisKalemleri
            WHERE SiparisId = @SiparisId
            ORDER BY KalemId";

                using SqlCommand komut =
                    new SqlCommand(kalemSorgusu, baglanti);

                komut.Parameters.AddWithValue(
                    "@SiparisId", siparis.SiparisNo);

                using SqlDataReader okuyucu =
                    komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    int urunId = okuyucu.GetInt32(0);

                    MenuUrunu urun = menu.First(
                        u => u.Id == urunId);

                    siparis.KalemYukle(
                        urun,
                        okuyucu.GetInt32(1),
                        okuyucu.GetDecimal(2));
                }
            }

            return siparisler;
        }

        public static void OdemeKaydet(
            List<Siparis> siparisler, Masa masa)
        {
            using SqlConnection baglanti = BaglantiOlustur();
            baglanti.Open();

            using SqlTransaction islem =
                baglanti.BeginTransaction();

            try
            {
                foreach (Siparis siparis in siparisler)
                {
                    string sorgu = @"
                UPDATE Siparisler
                SET Durum = N'Odendi'
                WHERE SiparisId = @SiparisId
                AND MasaNo = @MasaNo
                AND Durum = N'TeslimEdildi'";

                    using SqlCommand komut =
                        new SqlCommand(sorgu, baglanti, islem);

                    komut.Parameters.AddWithValue(
                        "@SiparisId", siparis.SiparisNo);

                    komut.Parameters.AddWithValue(
                        "@MasaNo", masa.MasaNo);

                    if (komut.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException(
                            "Sipariş ödemeye uygun değil.");
                    }
                }

                string masaSorgusu = @"
            UPDATE Masalar
            SET Durum = N'Bos'
            WHERE MasaNo = @MasaNo
            AND NOT EXISTS
            (
                SELECT 1 FROM Siparisler
                WHERE MasaNo = @MasaNo
                AND Durum <> N'Odendi'
            )";

                using SqlCommand masaKomut =
                    new SqlCommand(masaSorgusu, baglanti, islem);

                masaKomut.Parameters.AddWithValue(
                    "@MasaNo", masa.MasaNo);

                if (masaKomut.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Masanın ödenmemiş siparişleri var.");
                }

                islem.Commit();
            }
            catch
            {
                islem.Rollback();
                throw;
            }
        }

    }


}

