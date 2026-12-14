
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RestoranYonetimSistemi
{
    public partial class MutfakForm : Form
    {
        private List<Siparis> siparisler;

   

        public MutfakForm() : this(new List<Siparis>())
        {
        }


        public MutfakForm(List<Siparis> liste)
        {
            InitializeComponent();

            siparisler = liste;

            btnYenile.Click += (s, e) => SiparisleriListele();

            btnKapat.Click += (s, e) => Close();

            SiparisleriListele();
        }




        private Button ButonOlustur(string metin, Color renk)
        {
            Button btn = new Button();

            btn.Text = metin;
            btn.BackColor = renk;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            btn.Cursor = Cursors.Hand;

            return btn;
        }

        private string DurumMetni(SiparisDurumu durum)
        {
            return durum switch
            {
                SiparisDurumu.Bekliyor => "Bekliyor",
                SiparisDurumu.Hazirlaniyor => "Hazırlanıyor",
                SiparisDurumu.Hazir => "Hazır",
                SiparisDurumu.TeslimEdildi => "Teslim Edildi",
                SiparisDurumu.Odendi => "Ödendi",
                _ => "Bilinmiyor"
            };
        }

        private Color DurumRengi(SiparisDurumu durum)
        {
            return durum switch
            {
                SiparisDurumu.Bekliyor => Color.DarkGoldenrod,
                SiparisDurumu.Hazirlaniyor => Color.DarkOrange,
                SiparisDurumu.Hazir => Color.ForestGreen,
                SiparisDurumu.TeslimEdildi => Color.SteelBlue,
                _ => Color.DimGray
            };
        }

        private void SiparisleriListele()
        {
            while (panelSiparisler.Controls.Count > 0)
            {
                panelSiparisler.Controls[0].Dispose();
            }

            var aktifSiparisler = siparisler
                .Where(s =>
                    s.Durum != SiparisDurumu.Odendi &&
                    s.Durum != SiparisDurumu.TeslimEdildi)
                .OrderBy(s => s.TarihSaat)
                .ToList();

            foreach (Siparis siparis in aktifSiparisler)
            {
                Panel kart = new Panel();
                kart.Size = new Size(340, 340);
                kart.Margin = new Padding(10);
                kart.BackColor = Color.White;
                kart.BorderStyle = BorderStyle.FixedSingle;

                Label baslik = new Label();
                baslik.Text =
                    $"Masa {siparis.SecilenMasa.MasaNo}";

                baslik.Font = new Font(
                    "Segoe UI", 18, FontStyle.Bold);

                baslik.ForeColor = Color.Maroon;
                baslik.Location = new Point(15, 10);
                baslik.AutoSize = true;

                kart.Controls.Add(baslik);

                Label lblNo = new Label();
                lblNo.Text =
                    $"Sipariş No: {siparis.SiparisNo} | " +
                    $"{siparis.TarihSaat:HH:mm}";

                lblNo.ForeColor = Color.DimGray;
                lblNo.Location = new Point(15, 50);
                lblNo.AutoSize = true;

                kart.Controls.Add(lblNo);

                Label lblDurum = new Label();
                lblDurum.Text = DurumMetni(siparis.Durum);
                lblDurum.BackColor = DurumRengi(siparis.Durum);
                lblDurum.ForeColor = Color.White;
                lblDurum.Font = new Font(
                    "Segoe UI", 12, FontStyle.Bold);

                lblDurum.Location = new Point(15, 80);
                lblDurum.Size = new Size(305, 35);
                lblDurum.TextAlign = ContentAlignment.MiddleCenter;

                kart.Controls.Add(lblDurum);

                ListBox lstUrunler = new ListBox();
                lstUrunler.Location = new Point(15, 130);
                lstUrunler.Size = new Size(305, 140);
                lstUrunler.Font = new Font("Segoe UI", 11);

                foreach (SiparisKalemi kalem in siparis.Kalemler)
                {
                    lstUrunler.Items.Add(
                        $"{kalem.Adet} x {kalem.Urun.Ad}");
                }

                kart.Controls.Add(lstUrunler);

                string butonMetni = siparis.Durum switch
                {
                    SiparisDurumu.Bekliyor =>
                        "Hazırlamaya Başla",

                    SiparisDurumu.Hazirlaniyor =>
                        "Hazır Olarak İşaretle",

                    SiparisDurumu.Hazir =>
                        "Teslim Et",

                    _ => "Tamamlandı"
                };

                Button btnDurum = ButonOlustur(
                    butonMetni,
                    DurumRengi(siparis.Durum));

                btnDurum.Location = new Point(15, 280);
                btnDurum.Size = new Size(305, 45);

                btnDurum.Click +=
                    (s, e) => SiparisDurumGuncelle(siparis);

                kart.Controls.Add(btnDurum);

                panelSiparisler.Controls.Add(kart);
            }

            if (aktifSiparisler.Count == 0)
            {
                Label lblBos = new Label();

                lblBos.Text = "Bekleyen mutfak siparişi bulunmuyor.";
                lblBos.Font = new Font(
                    "Segoe UI", 16, FontStyle.Bold);

                lblBos.ForeColor = Color.Maroon;
                lblBos.AutoSize = true;

                panelSiparisler.Controls.Add(lblBos);
            }
        }

        private void SiparisDurumGuncelle(Siparis siparis)
        {
            SiparisDurumu eskiDurum = siparis.Durum;
            try
            {
                switch (siparis.Durum)
                {
                    case SiparisDurumu.Bekliyor:

                        siparis.DurumDegistir(
                            SiparisDurumu.Hazirlaniyor);
                        break;

                    case SiparisDurumu.Hazirlaniyor:

                        siparis.DurumDegistir(
                            SiparisDurumu.Hazir);
                        break;

                    case SiparisDurumu.Hazir:

                        siparis.DurumDegistir(
                            SiparisDurumu.TeslimEdildi);
                        break;
                }

                Veritabani.SiparisDurumuGuncelle(siparis);

                SiparisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
