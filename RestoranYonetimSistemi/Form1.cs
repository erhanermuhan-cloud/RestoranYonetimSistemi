using System.Linq;
namespace RestoranYonetimSistemi

{
    public partial class Form1 : Form
    {
        private List<Masa> masalar = new List<Masa>();
        private List<Rezervasyon> rezervasyonlar = new List<Rezervasyon>();
        private System.Windows.Forms.Timer masaTimer =
    new System.Windows.Forms.Timer();
        private List<MenuUrunu> menu = new List<MenuUrunu>();
        private List<Siparis> siparisler = new List<Siparis>();

        public Form1()
        {
            InitializeComponent();

            MasalariOlustur();
            menu.AddRange(Veritabani.MenuyuGetir());
            siparisler.AddRange(
    Veritabani.SiparisleriGetir(masalar, menu));

            rezervasyonlar.Clear();

            rezervasyonlar.AddRange(
                Veritabani.RezervasyonlariGetir(masalar));

            MasaDurumlariniGuncelle();


            btnRezervasyon.Click += RezervasyonAc;

            RezervasyonListeButonuOlustur();

            btnMenu.Click += MenuAc;
            btnSiparisler.Click += SiparisAc;
            btnMutfak.Click += MutfakAc;
            btnHesapBolme.Click += HesapAc;

            btnAnaSayfa.Click += (s, e) =>
            {
                MasaDurumlariniGuncelle();
                panelIcerik.AutoScrollPosition = new Point(0, 0);
            };

            btnMasalar.Click += (s, e) =>
            {
                MasaDurumlariniGuncelle();
                panelIcerik.ScrollControlIntoView(panelMasalar);
            };

            btnCikis.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show(
                    "Programdan çıkmak istiyor musunuz?",
                    "Çıkış",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes)
                {
                    Close();
                }
            };

            masaTimer.Interval = 30000;
            masaTimer.Tick += (s, e) => MasaDurumlariniGuncelle();
            masaTimer.Start();

            FormClosed += (s, e) => masaTimer.Dispose();

        }


        private void MasalariOlustur()
        {
            masalar.Clear();
            panelMasalar.Controls.Clear();

            masalar.AddRange(Veritabani.MasalariGetir());

            foreach (Masa masa in masalar)
            {
                Button btn = new Button();

                btn.Name = "btnMasa" + masa.MasaNo;

                btn.Text = "Masa " + masa.MasaNo +
                    "\nBoş\n" + masa.Kapasite + " Kişilik";

                btn.Width = 130;
                btn.Height = 115;

                btn.BackColor = Color.Honeydew;
                btn.ForeColor = Color.ForestGreen;

                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.ForestGreen;

                btn.Margin = new Padding(8);
                btn.Cursor = Cursors.Hand;

                btn.Tag = masa;
                btn.Click += Masa_Click;

                panelMasalar.Controls.Add(btn);
                MasaGorunumGuncelle(btn, masa); 
            }

            IstatistikleriGuncelle();
        }
 


        private void Masa_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Masa masa)
            {
                using Form form = new Form();

                form.Text = $"Masa {masa.MasaNo} - Masa Yönetimi";
                form.ClientSize = new Size(400, 330);
                form.BackColor = Color.FloralWhite;
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                Label lbl = new Label();
                lbl.Text = $"MASA {masa.MasaNo}";
                lbl.Font = new Font("Segoe UI", 22, FontStyle.Bold);
                lbl.ForeColor = Color.Maroon;
                lbl.AutoSize = true;
                lbl.Location = new Point(25, 20);
                form.Controls.Add(lbl);

                Label bilgi = new Label();
                bilgi.Text = $"Kapasite: {masa.Kapasite} Kişilik";
                bilgi.Font = new Font("Segoe UI", 12);
                bilgi.ForeColor = Color.DimGray;
                bilgi.AutoSize = true;
                bilgi.Location = new Point(28, 65);
                form.Controls.Add(bilgi);

                Button btnDolu = new Button();
                btnDolu.Text = "Masayı Dolu Yap";
                btnDolu.Size = new Size(340, 50);
                btnDolu.Location = new Point(30, 110);
                btnDolu.BackColor = Color.Maroon;
                btnDolu.ForeColor = Color.White;
                btnDolu.FlatStyle = FlatStyle.Flat;
                btnDolu.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btnDolu.Cursor = Cursors.Hand;

                btnDolu.Click += (s, args) =>
                {

                    try
                    {
                        MasaDurumu eskiDurum = masa.Durum;

                        masa.DurumDegistir(MasaDurumu.Dolu);

                        try
                        {
                            Veritabani.MasaDurumuGuncelle(masa);
                        }
                        catch
                        {
                            masa.DurumDegistir(eskiDurum);
                            throw;
                        }

                        form.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    }

                };

                form.Controls.Add(btnDolu);

                Button btnBos = new Button();
                btnBos.Text = "Masayı Boşalt";
                btnBos.Size = new Size(340, 50);
                btnBos.Location = new Point(30, 175);
                btnBos.BackColor = Color.ForestGreen;
                btnBos.ForeColor = Color.White;
                btnBos.FlatStyle = FlatStyle.Flat;
                btnBos.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btnBos.Cursor = Cursors.Hand;

                btnBos.Click += (s, args) =>
                {
                    bool odenmemisSiparis = siparisler.Any(siparis =>
                        siparis.SecilenMasa.MasaNo == masa.MasaNo &&
                        siparis.Durum != SiparisDurumu.Odendi);

                    if (odenmemisSiparis)
                    {
                        MessageBox.Show(
                            "Masanın ödenmemiş hesabı bulunmaktadır!");
                        return;
                    }


                    try
                    {
                        MasaDurumu eskiDurum = masa.Durum;

                        masa.DurumDegistir(MasaDurumu.Bos);

                        try
                        {
                            Veritabani.MasaDurumuGuncelle(masa);
                        }
                        catch
                        {
                            masa.DurumDegistir(eskiDurum);
                            throw;
                        }

                        form.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    }

                };

                form.Controls.Add(btnBos);

                Button btnKapat = new Button();
                btnKapat.Text = "Kapat";
                btnKapat.Size = new Size(340, 50);
                btnKapat.Location = new Point(30, 240);
                btnKapat.BackColor = Color.DimGray;
                btnKapat.ForeColor = Color.White;
                btnKapat.FlatStyle = FlatStyle.Flat;
                btnKapat.Font = new Font("Segoe UI", 12, FontStyle.Bold);

                btnKapat.Click += (s, args) => form.Close();

                form.Controls.Add(btnKapat);

                form.ShowDialog(this);

                MasaDurumlariniGuncelle();
            }
        }


        private void MasaGorunumGuncelle(Button btn, Masa masa)
        {
            string durum = "";

            switch (masa.Durum)
            {
                case MasaDurumu.Bos:
                    durum = "Boş";
                    btn.BackColor = Color.Honeydew;
                    btn.ForeColor = Color.ForestGreen;
                    break;

                case MasaDurumu.Rezerve:
                    durum = "Rezerve";
                    btn.BackColor = Color.LemonChiffon;
                    btn.ForeColor = Color.DarkGoldenrod;
                    break;

                case MasaDurumu.Dolu:
                    durum = "Dolu";
                    btn.BackColor = Color.MistyRose;
                    btn.ForeColor = Color.Maroon;
                    break;
            }

            btn.FlatAppearance.BorderColor = btn.ForeColor;

            btn.Text = $"Masa {masa.MasaNo}\n{durum}\n{masa.Kapasite} Kişilik";
        }

        private void IstatistikleriGuncelle()
        {
            int bosMasa = 0;
            int doluMasa = 0;

            foreach (Masa masa in masalar)
            {
                if (masa.Durum == MasaDurumu.Bos)
                {
                    bosMasa++;
                }
                else if (masa.Durum == MasaDurumu.Dolu)
                {
                    doluMasa++;
                }
            }

            lblToplamMasaSayi.Text = masalar.Count.ToString();
            lblBosMasaSayi.Text = bosMasa.ToString();
            lblDoluMasaSayi.Text = doluMasa.ToString();
            lblAktifSiparisSayi.Text = siparisler.Count(
    s => s.Durum != SiparisDurumu.Odendi).ToString();
        }

        private void RezervasyonAc(object? sender, EventArgs e)
        {
            using (RezervasyonForm form =
                new RezervasyonForm(masalar, rezervasyonlar))
            {
                form.ShowDialog(this);
            }

            MasaDurumlariniGuncelle();
        }


        private void RezervasyonListeButonuOlustur()
        {
            Button btnListe = new Button();

            btnListe.Name = "btnRezervasyonListesi";
            btnListe.Text = "Rezervasyon Listesi";
            btnListe.Size = new Size(270, 50);
            btnListe.Location = new Point(35, 630);

            btnListe.BackColor = Color.Maroon;
            btnListe.ForeColor = Color.White;
            btnListe.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            btnListe.FlatStyle = FlatStyle.Flat;
            btnListe.FlatAppearance.BorderSize = 0;
            btnListe.Cursor = Cursors.Hand;

            btnListe.Click += RezervasyonListesiAc;

            panelIcerik.Controls.Add(btnListe);

            btnListe.Visible = true;
            btnListe.BringToFront();
        }


        private void RezervasyonListesiAc(object? sender, EventArgs e)
        {
            using (RezervasyonListesiForm form =
                new RezervasyonListesiForm(rezervasyonlar))
            {
                form.ShowDialog(this);
            }

            MasaDurumlariniGuncelle();
        }

        private void MasaDurumlariniGuncelle()
        {
            DateTime simdi = DateTime.Now;

            foreach (Masa masa in masalar)
            {
                if (masa.Durum != MasaDurumu.Dolu)
                {
                    bool aktifRezervasyon = rezervasyonlar.Any(r =>
                        r.SecilenMasa.MasaNo == masa.MasaNo &&
                        simdi >= r.TarihSaat &&
                        simdi < r.TarihSaat.AddHours(2));


                    MasaDurumu yeniDurum = aktifRezervasyon
                        ? MasaDurumu.Rezerve
                        : MasaDurumu.Bos;

                    if (masa.Durum != yeniDurum)
                    {
                        MasaDurumu eskiDurum = masa.Durum;

                        try
                        {
                            masa.DurumDegistir(yeniDurum);

                            Veritabani.MasaDurumuGuncelle(masa);
                        }
                        catch (Exception ex)
                        {
                            masa.DurumDegistir(eskiDurum);

                            MessageBox.Show(
                                "Masa durumu güncellenemedi: " + ex.Message,
                                "Veritabanı Hatası",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            return;
                        }
                    }

                }
            }

            foreach (Control kontrol in panelMasalar.Controls)
            {
                if (kontrol is Button btn && btn.Tag is Masa masa)
                {
                    MasaGorunumGuncelle(btn, masa);
                }
            }

            IstatistikleriGuncelle();
            lblAktifSiparisSayi.Text = siparisler.Count(
    s => s.Durum != SiparisDurumu.Odendi).ToString();
        }
        private void MenuAc(object? sender, EventArgs e)
        {
            using (MenuForm form = new MenuForm(menu))
            {
                form.ShowDialog(this);
            }
        }
        private void SiparisAc(object? sender, EventArgs e)
        {
            using (SiparisForm form =
                new SiparisForm(masalar, menu, siparisler))
            {
                form.ShowDialog(this);
            }

            MasaDurumlariniGuncelle();
        }
        private void MutfakAc(object? sender, EventArgs e)
        {
            using (MutfakForm form = new MutfakForm(siparisler))
            {
                form.ShowDialog(this);
            }

            MasaDurumlariniGuncelle();
        }
        private void HesapAc(object? sender, EventArgs e)
        {
            using (HesapForm form =
                new HesapForm(masalar, siparisler))
            {
                form.ShowDialog(this);
            }

            MasaDurumlariniGuncelle();
        }





        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
