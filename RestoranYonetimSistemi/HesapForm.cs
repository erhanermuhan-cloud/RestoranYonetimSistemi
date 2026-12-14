
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RestoranYonetimSistemi
{
    public partial class HesapForm : Form
    {
        private List<Masa> masalar;
        private List<Siparis> siparisler;

        

        private List<Siparis> masaSiparisleri = new();
        private Dictionary<SiparisKalemi, int> kalanAdetler = new();

        private decimal toplamTutar;
        private decimal dagitilanTutar;
        private int kisiNo = 1;

        public HesapForm() : this(
            new List<Masa>(), new List<Siparis>())
        {
        }


        public HesapForm(List<Masa> masaListesi,
            List<Siparis> siparisListesi)
        {
            InitializeComponent();

            masalar = masaListesi;
            siparisler = siparisListesi;

            FormuHazirla();
            MasalariListele();
        }




        private void MasalariListele()
        {
            cmbMasa.Items.Clear();

            foreach (Masa masa in masalar)
            {
                if (siparisler.Any(s =>
                    s.SecilenMasa.MasaNo == masa.MasaNo &&
                    s.Durum != SiparisDurumu.Odendi))
                {
                    cmbMasa.Items.Add(masa);
                }
            }

            if (cmbMasa.Items.Count > 0)
            {
                cmbMasa.SelectedIndex = 0;
            }
            else
            {
                HesabiGetir();
            }
        }

        private void HesabiGetir()
        {
            dgvHesap.Rows.Clear();
            lstBolme.Items.Clear();

            masaSiparisleri.Clear();
            kalanAdetler.Clear();

            toplamTutar = 0;
            dagitilanTutar = 0;
            kisiNo = 1;

            if (cmbMasa.SelectedItem is Masa masa)
            {
                masaSiparisleri = siparisler.Where(s =>
                    s.SecilenMasa.MasaNo == masa.MasaNo &&
                    s.Durum != SiparisDurumu.Odendi)
                    .ToList();

                foreach (Siparis siparis in masaSiparisleri)
                {
                    foreach (SiparisKalemi kalem
                        in siparis.Kalemler)
                    {
                        kalanAdetler[kalem] = kalem.Adet;

                        toplamTutar += kalem.ToplamFiyat;
                    }
                }
            }

            TabloGuncelle();
        }

        private void TabloGuncelle()
        {
            dgvHesap.Rows.Clear();

            foreach (var kayit in kalanAdetler)
            {
                SiparisKalemi kalem = kayit.Key;

                int index = dgvHesap.Rows.Add(
                    kalem.Urun.Ad,
                    kalem.Adet,
                    $"{kalem.BirimFiyat:N2} TL",
                    $"{kalem.ToplamFiyat:N2} TL",
                    kayit.Value);

                dgvHesap.Rows[index].Tag = kalem;
            }

            lblToplam.Text =
                $"Toplam Tutar: {toplamTutar:N2} TL";

            lblKalan.Text =
                $"Dağıtılmamış Tutar: " +
                $"{toplamTutar - dagitilanTutar:N2} TL";
        }

        private void EsitBol(object? sender, EventArgs e)
        {
            if (toplamTutar <= 0)
            {
                MessageBox.Show("Hesap bulunamadı.");
                return;
            }

            HesabiGetir();

            int kisiSayisi = (int)nudKisi.Value;

            List<decimal> tutarlar =
                HesapBolme.EsitBol(toplamTutar, kisiSayisi);

            for (int i = 0; i < tutarlar.Count; i++)
            {
                lstBolme.Items.Add(
                    $"Kişi {i + 1}: {tutarlar[i]:N2} TL");
            }

            dagitilanTutar = toplamTutar;

            foreach (var kalem in kalanAdetler.Keys.ToList())
            {
                kalanAdetler[kalem] = 0;
            }

            TabloGuncelle();
        }

        private void UrunBol(object? sender, EventArgs e)
        {
            if (dgvHesap.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen ürün seçiniz.");
                return;
            }

            if (dgvHesap.SelectedRows[0].Tag
                is not SiparisKalemi kalem)
            {
                return;
            }

            if (kalanAdetler[kalem] <= 0)
            {
                MessageBox.Show(
                    "Bu ürünün tamamı dağıtılmıştır.");
                return;
            }

            using Form secim = new Form();

            secim.Text = "Kişi ve Adet Seçimi";
            secim.ClientSize = new Size(350, 240);
            secim.BackColor = Color.FloralWhite;
            secim.StartPosition =
                FormStartPosition.CenterParent;

            secim.FormBorderStyle =
                FormBorderStyle.FixedDialog;

            secim.MaximizeBox = false;
            secim.MinimizeBox = false;

            Label lblKisi = new Label();
            lblKisi.Text = "Kişi Numarası:";
            lblKisi.Location = new Point(20, 20);
            lblKisi.AutoSize = true;
            secim.Controls.Add(lblKisi);

            NumericUpDown kisi = new NumericUpDown();
            kisi.Location = new Point(20, 50);
            kisi.Width = 300;
            kisi.Minimum = 1;
            kisi.Maximum = nudKisi.Value;
            kisi.Value = Math.Min(
                kisiNo, (int)nudKisi.Value);

            secim.Controls.Add(kisi);

            Label lblAdet = new Label();
            lblAdet.Text = "Ürün Adedi:";
            lblAdet.Location = new Point(20, 90);
            lblAdet.AutoSize = true;
            secim.Controls.Add(lblAdet);

            NumericUpDown adet = new NumericUpDown();
            adet.Location = new Point(20, 120);
            adet.Width = 300;
            adet.Minimum = 1;
            adet.Maximum = kalanAdetler[kalem];

            secim.Controls.Add(adet);

            Button btnOnay = new Button();
            btnOnay.Text = "Onayla";
            btnOnay.Location = new Point(20, 175);
            btnOnay.Size = new Size(300, 40);
            btnOnay.BackColor = Color.Maroon;
            btnOnay.ForeColor = Color.White;
            btnOnay.FlatStyle = FlatStyle.Flat;
            btnOnay.DialogResult = DialogResult.OK;

            secim.Controls.Add(btnOnay);

            if (secim.ShowDialog(this) == DialogResult.OK)
            {
                int secilenAdet = (int)adet.Value;
                kisiNo = (int)kisi.Value;

                decimal tutar =
                    HesapBolme.UrunBazliHesapla(
                        kalem.BirimFiyat, secilenAdet);

                kalanAdetler[kalem] -= secilenAdet;
                dagitilanTutar += tutar;

                lstBolme.Items.Add(
                    $"Kişi {kisiNo}: {kalem.Urun.Ad} " +
                    $"x{secilenAdet} = {tutar:N2} TL");

                TabloGuncelle();
            }
        }

        private void FormuHazirla()
        {
            dgvHesap.Columns.Clear();

            dgvHesap.ReadOnly = true;
            dgvHesap.AllowUserToAddRows = false;
            dgvHesap.AllowUserToDeleteRows = false;
            dgvHesap.RowHeadersVisible = false;
            dgvHesap.MultiSelect = false;

            dgvHesap.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHesap.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHesap.EnableHeadersVisualStyles = false;

            dgvHesap.ColumnHeadersDefaultCellStyle.BackColor =
                Color.Maroon;

            dgvHesap.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvHesap.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvHesap.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvHesap.ColumnHeadersHeight = 40;
            dgvHesap.RowTemplate.Height = 35;

            dgvHesap.Columns.Add("Urun", "Ürün");
            dgvHesap.Columns.Add("Adet", "Adet");
            dgvHesap.Columns.Add("Fiyat", "Birim Fiyat");
            dgvHesap.Columns.Add("Toplam", "Toplam");
            dgvHesap.Columns.Add("Kalan", "Kalan Adet");

            cmbMasa.SelectedIndexChanged +=
                (s, e) => HesabiGetir();

            nudKisi.ValueChanged +=
                (s, e) => HesabiGetir();

            btnEsit.Click += EsitBol;
            btnUrun.Click += UrunBol;
            btnSifirla.Click += (s, e) => HesabiGetir();
            btnOdeme.Click += OdemeTamamla;
            btnKapat.Click += (s, e) => Close();

            lblToplam.Text = "Toplam Tutar: 0,00 TL";
            lblKalan.Text = "Dağıtılmamış Tutar: 0,00 TL";
        }


        private void OdemeTamamla(object? sender, EventArgs e)
        {
            if (masaSiparisleri.Count == 0)
            {
                MessageBox.Show("Ödenecek hesap bulunamadı.");
                return;
            }

            if (masaSiparisleri.Any(s =>
                s.Durum != SiparisDurumu.TeslimEdildi))
            {
                MessageBox.Show(
                    "Tüm siparişler teslim edilmelidir!");
                return;
            }

            if (dagitilanTutar > 0 &&
                dagitilanTutar != toplamTutar)
            {
                MessageBox.Show(
                    "Hesabın tamamını dağıtınız!");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                $"Toplam: {toplamTutar:N2} TL\n" +
                "Ödemeyi onaylıyor musunuz?",
                "Ödeme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Masa masa = masaSiparisleri[0].SecilenMasa;
                Veritabani.OdemeKaydet(masaSiparisleri, masa);

                foreach (Siparis siparis in masaSiparisleri)
                {
                    siparis.DurumDegistir(
                        SiparisDurumu.Odendi);
                }

                masa.DurumDegistir(MasaDurumu.Bos);

                MessageBox.Show(
                    "Ödeme başarıyla tamamlandı!",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MasalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
