using System.Linq;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RestoranYonetimSistemi
{
    public partial class RezervasyonForm : Form
    {
        private List<Masa> masalar;
        private List<Rezervasyon> rezervasyonlar;

        public RezervasyonForm()
            : this(new List<Masa>(), new List<Rezervasyon>())
        {
        }

        public RezervasyonForm(List<Masa> masaListesi,
            List<Rezervasyon> rezervasyonListesi)
        {
            InitializeComponent();

            masalar = masaListesi;
            rezervasyonlar = rezervasyonListesi;

            dtpTarih.MinDate = DateTime.Today;
            dtpSaat.Value = DateTime.Now.AddHours(1);
            dtpTarih.Value = dtpSaat.Value.Date;

            btnRezervasyonOlustur.Click += RezervasyonOlustur;
            btnIptal.Click += IptalEt;

            MasalariListele();
        }

        private void MasalariListele()
        {
            cmbMasa.Items.Clear();

            foreach (Masa masa in masalar)
            {
                cmbMasa.Items.Add(masa);
            }

            if (cmbMasa.Items.Count > 0)
            {
                cmbMasa.SelectedIndex = 0;
            }
        }

        private void RezervasyonOlustur(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMusteriAdi.Text))
                {
                    MessageBox.Show("Lütfen müşteri adını giriniz.");
                    return;
                }

                string telefon = txtTelefon.Text.Replace(" ", "")
     .Replace("-", "");

                if (telefon.Length != 11 ||
                    !telefon.All(char.IsDigit) ||
                    !telefon.StartsWith("05"))
                {
                    MessageBox.Show(
                        "Geçerli bir telefon numarası giriniz. Örnek: 05551234567");
                    return;
                }

                if (cmbMasa.SelectedItem is not Masa masa)
                {
                    MessageBox.Show("Lütfen bir masa seçiniz.");
                    return;
                }

                int kisiSayisi = (int)nudKisiSayisi.Value;

                if (kisiSayisi > masa.Kapasite)
                {
                    MessageBox.Show("Masa kapasitesi yetersiz!");
                    return;
                }

                DateTime tarihSaat = dtpTarih.Value.Date
                    .AddHours(dtpSaat.Value.Hour)
                    .AddMinutes(dtpSaat.Value.Minute);

                if (tarihSaat <= DateTime.Now)
                {
                    MessageBox.Show("Geçmiş tarih veya saat seçilemez!");
                    return;
                }

                bool cakisma = rezervasyonlar.Any(r =>
         r.SecilenMasa.MasaNo == masa.MasaNo &&
         tarihSaat < r.TarihSaat.AddHours(2) &&
         tarihSaat.AddHours(2) > r.TarihSaat);

                if (cakisma)
                {
                    MessageBox.Show(
                        "Bu masa seçilen tarih ve saatte rezerve edilmiştir!");
                    return;
                }

                Rezervasyon rezervasyon = new Rezervasyon(
                    txtMusteriAdi.Text.Trim(),
                    txtTelefon.Text.Trim(),
                    tarihSaat,
                    kisiSayisi,
                    masa,
                    txtNotlar.Text.Trim());


                try
                {
                    Veritabani.RezervasyonEkle(rezervasyon);

                    rezervasyonlar.Add(rezervasyon);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Rezervasyon kaydedilemedi: " + ex.Message,
                        "Veritabanı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }


                MessageBox.Show(
                    "Rezervasyon başarıyla oluşturuldu!",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void IptalEt(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
