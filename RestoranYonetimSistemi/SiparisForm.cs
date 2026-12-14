
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RestoranYonetimSistemi
{
    public partial class SiparisForm : Form
    {
        private List<Masa> masalar;
        private List<MenuUrunu> menu;
        private List<Siparis> siparisler;

        private Siparis? aktifSiparis;

        public SiparisForm() : this(
            new List<Masa>(),
            MenuVerileri.MenuOlustur(),
            new List<Siparis>())
        {
        }

        public SiparisForm(List<Masa> masaListesi,
            List<MenuUrunu> menuListesi,
            List<Siparis> siparisListesi)
        {
            InitializeComponent();

            masalar = masaListesi;
            menu = menuListesi;
            siparisler = siparisListesi;

            FormuHazirla();
            MenuListele();
        }

        private void FormuHazirla()
        {
            // Masa listesi

            cmbMasa.Items.Clear();

            foreach (Masa masa in masalar)
            {
                cmbMasa.Items.Add(masa);
            }

            if (cmbMasa.Items.Count > 0)
            {
                cmbMasa.SelectedIndex = 0;
            }

            // Menü kategorileri

            cmbKategori.Items.Clear();

            cmbKategori.Items.AddRange(new object[]
            {
                "Tümü",
                "Çorba",
                "Ana Yemek",
                "Salata",
                "Tatlı",
                "İçecek"
            });

            cmbKategori.SelectedIndex = 0;

            cmbKategori.SelectedIndexChanged +=
                (s, e) => MenuListele();

            // Sipariş tablosu

            dgvSiparis.Columns.Clear();

            dgvSiparis.ReadOnly = true;
            dgvSiparis.AllowUserToAddRows = false;
            dgvSiparis.AllowUserToDeleteRows = false;
            dgvSiparis.MultiSelect = false;
            dgvSiparis.RowHeadersVisible = false;

            dgvSiparis.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSiparis.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSiparis.EnableHeadersVisualStyles = false;

            dgvSiparis.ColumnHeadersDefaultCellStyle.BackColor =
                Color.Maroon;

            dgvSiparis.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvSiparis.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvSiparis.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvSiparis.ColumnHeadersHeight = 40;
            dgvSiparis.RowTemplate.Height = 35;

            dgvSiparis.Columns.Add("Urun", "Ürün");
            dgvSiparis.Columns.Add("Adet", "Adet");
            dgvSiparis.Columns.Add("Fiyat", "Birim Fiyat");
            dgvSiparis.Columns.Add("Toplam", "Toplam");

            // Buton olayları

            btnEkle.Click += UrunEkle;
            btnSil.Click += UrunSil;
            btnGonder.Click += MutfağaGonder;
            btnKapat.Click += (s, e) => Close();

            FormClosing += SiparisFormKapanis;

            lblToplam.Text = "Toplam Tutar: 0,00 TL";
        }

        private void MenuListele()
        {
            lstMenu.Items.Clear();

            string kategori =
                cmbKategori.SelectedItem?.ToString() ?? "Tümü";

            foreach (MenuUrunu urun in menu)
            {
                if (kategori == "Tümü" ||
                    urun.KategoriGetir() == kategori)
                {
                    lstMenu.Items.Add(urun);
                }
            }
        }

        private void UrunEkle(object? sender, EventArgs e)
        {
            try
            {
                if (cmbMasa.SelectedItem is not Masa masa)
                {
                    MessageBox.Show("Lütfen masa seçiniz.");
                    return;
                }

                if (lstMenu.SelectedItem is not MenuUrunu urun)
                {
                    MessageBox.Show("Lütfen ürün seçiniz.");
                    return;
                }

                if (aktifSiparis == null)
                {
                    int yeniNo = siparisler.Count == 0
                        ? 1
                        : siparisler.Max(s => s.SiparisNo) + 1;

                    aktifSiparis = new Siparis(yeniNo, masa);

                    cmbMasa.Enabled = false;
                }

                aktifSiparis.UrunEkle(
                    urun, (int)nudAdet.Value);

                TabloGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void UrunSil(object? sender, EventArgs e)
        {
            if (aktifSiparis == null ||
                dgvSiparis.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.");
                return;
            }

            if (dgvSiparis.SelectedRows[0].Tag
                is SiparisKalemi kalem)
            {
                aktifSiparis.UrunSil(kalem);

                if (aktifSiparis.Kalemler.Count == 0)
                {
                    aktifSiparis = null;
                    cmbMasa.Enabled = true;
                }

                TabloGuncelle();
            }
        }

        private void TabloGuncelle()
        {
            dgvSiparis.Rows.Clear();

            if (aktifSiparis == null)
            {
                lblToplam.Text = "Toplam Tutar: 0,00 TL";
                return;
            }

            foreach (SiparisKalemi kalem in aktifSiparis.Kalemler)
            {
                int index = dgvSiparis.Rows.Add(
                    kalem.Urun.Ad,
                    kalem.Adet,
                    $"{kalem.BirimFiyat:N2} TL",
                    $"{kalem.ToplamFiyat:N2} TL");

                dgvSiparis.Rows[index].Tag = kalem;
            }

            lblToplam.Text =
                $"Toplam Tutar: {aktifSiparis.ToplamTutar:N2} TL";
        }

        private void MutfağaGonder(object? sender, EventArgs e)
        {
            if (aktifSiparis == null ||
                aktifSiparis.Kalemler.Count == 0)
            {
                MessageBox.Show("Sipariş boş olamaz!");
                return;
            }


            try
            {
                Veritabani.SiparisEkle(aktifSiparis);

                siparisler.Add(aktifSiparis);

                aktifSiparis.SecilenMasa.DurumDegistir(
                    MasaDurumu.Dolu);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sipariş kaydedilemedi: " + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }


            MessageBox.Show(
                "Sipariş başarıyla mutfağa gönderildi!",
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            aktifSiparis = null;
            cmbMasa.Enabled = true;

            TabloGuncelle();
        }

        private void SiparisFormKapanis(
            object? sender, FormClosingEventArgs e)
        {
            if (aktifSiparis != null &&
                aktifSiparis.Kalemler.Count > 0)
            {
                DialogResult sonuc = MessageBox.Show(
                    "Gönderilmemiş sipariş silinecektir. Emin misiniz?",
                    "Uyarı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (sonuc == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
