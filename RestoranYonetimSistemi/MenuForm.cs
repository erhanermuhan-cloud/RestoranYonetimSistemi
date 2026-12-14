
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RestoranYonetimSistemi
{
    public partial class MenuForm : Form
    {
        private List<MenuUrunu> menu;

        public MenuForm() : this(MenuVerileri.MenuOlustur())
        {
        }

        public MenuForm(List<MenuUrunu> menuListesi)
        {
            InitializeComponent();

            menu = menuListesi;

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
                (s, e) => UrunleriListele();

            txtArama.TextChanged +=
                (s, e) => UrunleriListele();

            btnKapat.Click += (s, e) => Close();

            UrunleriListele();
        }

        private void UrunleriListele()
        {
            while (panelUrunler.Controls.Count > 0)
            {
                panelUrunler.Controls[0].Dispose();
            }

            string kategori =
                cmbKategori.SelectedItem?.ToString() ?? "Tümü";

            string arama = txtArama.Text.Trim();

            var filtreliMenu = menu.Where(urun =>
                (kategori == "Tümü" ||
                urun.KategoriGetir() == kategori) &&
                urun.Ad.Contains(arama,
                    StringComparison.CurrentCultureIgnoreCase));

            foreach (MenuUrunu urun in filtreliMenu)
            {
                Panel kart = new Panel();
                kart.Size = new Size(330, 215);
                kart.Margin = new Padding(7);
                kart.BackColor = Color.White;
                kart.BorderStyle = BorderStyle.FixedSingle;

                Label kategoriEtiketi = new Label();
                kategoriEtiketi.Text = urun.KategoriGetir();
                kategoriEtiketi.ForeColor = Color.DimGray;
                kategoriEtiketi.Location = new Point(15, 10);
                kategoriEtiketi.AutoSize = true;

                kart.Controls.Add(kategoriEtiketi);

                Label lblAd = new Label();
                lblAd.Text = urun.Ad;
                lblAd.Font = new Font(
                    "Segoe UI", 14, FontStyle.Bold);

                lblAd.ForeColor = Color.Maroon;
                lblAd.Location = new Point(15, 35);
                lblAd.AutoSize = true;

                kart.Controls.Add(lblAd);

                Label lblFiyat = new Label();
                lblFiyat.Text = $"{urun.Fiyat:N2} TL";
                lblFiyat.Font = new Font(
                    "Segoe UI", 18, FontStyle.Bold);

                lblFiyat.ForeColor = Color.DarkGoldenrod;
                lblFiyat.Location = new Point(15, 65);
                lblFiyat.AutoSize = true;

                kart.Controls.Add(lblFiyat);

                Label lblAlerjen = new Label();

                lblAlerjen.Text = urun.Alerjenler.Count > 0
                    ? "Alerjen: " +
                        string.Join(", ", urun.Alerjenler)
                    : "Kayıtlı alerjen bulunmuyor";

                lblAlerjen.Font = new Font("Segoe UI", 10);
                lblAlerjen.ForeColor = Color.Maroon;
                lblAlerjen.Location = new Point(15, 110);
                lblAlerjen.Size = new Size(295, 45);

                kart.Controls.Add(lblAlerjen);

                Button btnDetay = new Button();

                btnDetay.Text = "Ürün Detayları";
                btnDetay.Location = new Point(15, 160);
                btnDetay.Size = new Size(295, 40);
                btnDetay.BackColor = Color.Maroon;
                btnDetay.ForeColor = Color.White;
                btnDetay.FlatStyle = FlatStyle.Flat;
                btnDetay.FlatAppearance.BorderSize = 0;
                btnDetay.Cursor = Cursors.Hand;

                btnDetay.Click +=
                    (s, e) => UrunDetayGoster(urun);

                kart.Controls.Add(btnDetay);

                panelUrunler.Controls.Add(kart);
            }

            if (panelUrunler.Controls.Count == 0)
            {
                Label lblSonuc = new Label();

                lblSonuc.Text =
                    "Aramanıza uygun ürün bulunamadı.";

                lblSonuc.AutoSize = true;
                lblSonuc.ForeColor = Color.Maroon;

                panelUrunler.Controls.Add(lblSonuc);
            }
        }

        private void UrunDetayGoster(MenuUrunu urun)
        {
            string icerikler =
                string.Join("\n", urun.Icerikler);

            string alerjenler = urun.Alerjenler.Count > 0
                ? string.Join("\n", urun.Alerjenler.Select(ad =>
                {
                    Alerjen alerjen =
                        AlerjenYoneticisi.Olustur(ad);

                    return $"{alerjen.GrupGetir()} > {alerjen.Ad}";
                }))
                : "Kayıtlı alerjen bulunmuyor.";

            MessageBox.Show(
                $"Ürün: {urun.Ad}\n" +
                $"Kategori: {urun.KategoriGetir()}\n" +
                $"Fiyat: {urun.Fiyat:N2} TL\n\n" +
                $"İÇİNDEKİLER:\n{icerikler}\n\n" +
                $"ALERJEN BİLGİLERİ:\n{alerjenler}\n\n" +
                "Bilgiler örnek menü verileridir.",
                "Ürün Detayları",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
