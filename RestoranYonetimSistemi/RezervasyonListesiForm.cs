
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RestoranYonetimSistemi
{
    public partial class RezervasyonListesiForm : Form
    {
        private List<Rezervasyon> rezervasyonlar;

        public RezervasyonListesiForm()
            : this(new List<Rezervasyon>())
        {
        }

        public RezervasyonListesiForm(List<Rezervasyon> liste)
        {
            InitializeComponent();

            rezervasyonlar = liste;

            TabloAyarla();

            btnSil.Click += RezervasyonSil;
            btnKapat.Click += (s, e) => Close();

            ListeyiGuncelle();
        }

        private void TabloAyarla()
        {
            dgvRezervasyonlar.EnableHeadersVisualStyles = false;

            dgvRezervasyonlar.ColumnHeadersDefaultCellStyle.BackColor =
                Color.Maroon;

            dgvRezervasyonlar.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvRezervasyonlar.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvRezervasyonlar.ColumnHeadersHeight = 40;
            dgvRezervasyonlar.RowTemplate.Height = 35;

            dgvRezervasyonlar.ReadOnly = true;
            dgvRezervasyonlar.AllowUserToAddRows = false;
            dgvRezervasyonlar.AllowUserToDeleteRows = false;
            dgvRezervasyonlar.MultiSelect = false;
            dgvRezervasyonlar.RowHeadersVisible = false;

            dgvRezervasyonlar.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRezervasyonlar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRezervasyonlar.Columns.Clear();

            dgvRezervasyonlar.Columns.Add("Musteri", "Müşteri");
            dgvRezervasyonlar.Columns.Add("Telefon", "Telefon");
            dgvRezervasyonlar.Columns.Add("Masa", "Masa");
            dgvRezervasyonlar.Columns.Add("Tarih", "Tarih");
            dgvRezervasyonlar.Columns.Add("Saat", "Saat");
            dgvRezervasyonlar.Columns.Add("Kisi", "Kişi Sayısı");
            dgvRezervasyonlar.Columns.Add("Notlar", "Özel Notlar");
        }

        private void ListeyiGuncelle()
        {
            dgvRezervasyonlar.Rows.Clear();

            foreach (Rezervasyon r in rezervasyonlar)
            {
                int index = dgvRezervasyonlar.Rows.Add(
                    r.MusteriAdi,
                    r.Telefon,
                    r.SecilenMasa.MasaNo,
                    r.TarihSaat.ToString("dd.MM.yyyy"),
                    r.TarihSaat.ToString("HH:mm"),
                    r.KisiSayisi,
                    r.Notlar);

                dgvRezervasyonlar.Rows[index].Tag = r;
            }

            dgvRezervasyonlar.ClearSelection();
        }

        private void RezervasyonSil(object? sender, EventArgs e)
        {
            if (dgvRezervasyonlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir rezervasyon seçiniz.");
                return;
            }

            if (dgvRezervasyonlar.SelectedRows[0].Tag
                is not Rezervasyon rezervasyon)
            {
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Rezervasyonu iptal etmek istiyor musunuz?",
                "Rezervasyon İptali",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {

                try
                {
                    Veritabani.RezervasyonSil(
                        rezervasyon.RezervasyonId);

                    rezervasyonlar.Remove(rezervasyon);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Rezervasyon iptal edilemedi: " + ex.Message,
                        "Veritabanı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }


               

                ListeyiGuncelle();

                MessageBox.Show("Rezervasyon iptal edildi.");
            }
        }
    }
}
