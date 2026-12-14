namespace RestoranYonetimSistemi
{
    partial class SiparisForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSiparisUst = new Panel();
            lblBaslik = new Label();
            lblMasaSecimi = new Label();
            lblSiparisDetay = new Label();
            lblAdet = new Label();
            lblToplam = new Label();
            lblMenuUrunleri = new Label();
            lblKategori = new Label();
            cmbMasa = new ComboBox();
            cmbKategori = new ComboBox();
            lstMenu = new ListBox();
            nudAdet = new NumericUpDown();
            dgvSiparis = new DataGridView();
            btnEkle = new Button();
            btnSil = new Button();
            btnGonder = new Button();
            btnKapat = new Button();
            panelSiparisUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSiparis).BeginInit();
            SuspendLayout();
            // 
            // panelSiparisUst
            // 
            panelSiparisUst.BackColor = Color.Maroon;
            panelSiparisUst.Controls.Add(lblBaslik);
            panelSiparisUst.Dock = DockStyle.Top;
            panelSiparisUst.Location = new Point(0, 0);
            panelSiparisUst.Name = "panelSiparisUst";
            panelSiparisUst.Size = new Size(1314, 75);
            panelSiparisUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.Gold;
            lblBaslik.Location = new Point(25, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(284, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "SİPARİŞ YÖNETİMİ";
            // 
            // lblMasaSecimi
            // 
            lblMasaSecimi.AutoSize = true;
            lblMasaSecimi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblMasaSecimi.ForeColor = Color.Maroon;
            lblMasaSecimi.Location = new Point(25, 105);
            lblMasaSecimi.Name = "lblMasaSecimi";
            lblMasaSecimi.Size = new Size(109, 21);
            lblMasaSecimi.TabIndex = 1;
            lblMasaSecimi.Text = "Masa Seçimi:";
            // 
            // lblSiparisDetay
            // 
            lblSiparisDetay.AutoSize = true;
            lblSiparisDetay.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSiparisDetay.ForeColor = Color.Maroon;
            lblSiparisDetay.Location = new Point(530, 105);
            lblSiparisDetay.Name = "lblSiparisDetay";
            lblSiparisDetay.Size = new Size(182, 30);
            lblSiparisDetay.TabIndex = 2;
            lblSiparisDetay.Text = "Sipariş Detayları";
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAdet.ForeColor = Color.Maroon;
            lblAdet.Location = new Point(25, 580);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(50, 21);
            lblAdet.TabIndex = 3;
            lblAdet.Text = "Adet:";
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblToplam.ForeColor = Color.Maroon;
            lblToplam.Location = new Point(530, 570);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(294, 37);
            lblToplam.TabIndex = 4;
            lblToplam.Text = "Toplam Tutar: 0,00 TL";
            // 
            // lblMenuUrunleri
            // 
            lblMenuUrunleri.AutoSize = true;
            lblMenuUrunleri.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMenuUrunleri.ForeColor = Color.Maroon;
            lblMenuUrunleri.Location = new Point(25, 215);
            lblMenuUrunleri.Name = "lblMenuUrunleri";
            lblMenuUrunleri.Size = new Size(162, 30);
            lblMenuUrunleri.TabIndex = 5;
            lblMenuUrunleri.Text = "Menü Ürünleri";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblKategori.ForeColor = Color.Maroon;
            lblKategori.Location = new Point(25, 165);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(79, 21);
            lblKategori.TabIndex = 6;
            lblKategori.Text = "Kategori:";
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.FormattingEnabled = true;
            cmbMasa.Location = new Point(160, 100);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(340, 28);
            cmbMasa.TabIndex = 7;
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(160, 160);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(340, 28);
            cmbKategori.TabIndex = 8;
            // 
            // lstMenu
            // 
            lstMenu.BackColor = Color.White;
            lstMenu.Font = new Font("Segoe UI", 12F);
            lstMenu.FormattingEnabled = true;
            lstMenu.IntegralHeight = false;
            lstMenu.Location = new Point(25, 255);
            lstMenu.Name = "lstMenu";
            lstMenu.Size = new Size(475, 300);
            lstMenu.TabIndex = 9;
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(100, 575);
            nudAdet.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(100, 27);
            nudAdet.TabIndex = 10;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dgvSiparis
            // 
            dgvSiparis.AllowUserToAddRows = false;
            dgvSiparis.AllowUserToDeleteRows = false;
            dgvSiparis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiparis.BackgroundColor = Color.White;
            dgvSiparis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiparis.Location = new Point(530, 150);
            dgvSiparis.MultiSelect = false;
            dgvSiparis.Name = "dgvSiparis";
            dgvSiparis.ReadOnly = true;
            dgvSiparis.RowHeadersVisible = false;
            dgvSiparis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSiparis.Size = new Size(595, 350);
            dgvSiparis.TabIndex = 11;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.Maroon;
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(220, 570);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(280, 45);
            btnEkle.TabIndex = 12;
            btnEkle.Text = "Siparişe Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Brown;
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(530, 515);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(595, 40);
            btnSil.TabIndex = 13;
            btnSil.Text = "Seçili Ürünü Sil";
            btnSil.UseVisualStyleBackColor = false;
            // 
            // btnGonder
            // 
            btnGonder.BackColor = Color.ForestGreen;
            btnGonder.Cursor = Cursors.Hand;
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(530, 640);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(380, 50);
            btnGonder.TabIndex = 14;
            btnGonder.Text = "Mutfağa Gönder";
            btnGonder.UseVisualStyleBackColor = false;
            // 
            // btnKapat
            // 
            btnKapat.BackColor = Color.DimGray;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnKapat.ForeColor = Color.White;
            btnKapat.Location = new Point(925, 640);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(200, 50);
            btnKapat.TabIndex = 15;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            // 
            // SiparisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1314, 960);
            Controls.Add(btnKapat);
            Controls.Add(btnGonder);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(dgvSiparis);
            Controls.Add(nudAdet);
            Controls.Add(lstMenu);
            Controls.Add(cmbKategori);
            Controls.Add(cmbMasa);
            Controls.Add(lblKategori);
            Controls.Add(lblMenuUrunleri);
            Controls.Add(lblToplam);
            Controls.Add(lblAdet);
            Controls.Add(lblSiparisDetay);
            Controls.Add(lblMasaSecimi);
            Controls.Add(panelSiparisUst);
            Font = new Font("Segoe UI", 11F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SiparisForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sipariş Yönetimi";
            panelSiparisUst.ResumeLayout(false);
            panelSiparisUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSiparis).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelSiparisUst;
        private Label lblBaslik;
        private Label lblMasaSecimi;
        private Label lblSiparisDetay;
        private Label lblAdet;
        private Label lblToplam;
        private Label lblMenuUrunleri;
        private Label lblKategori;
        private ComboBox cmbMasa;
        private ComboBox cmbKategori;
        private ListBox lstMenu;
        private NumericUpDown nudAdet;
        private DataGridView dgvSiparis;
        private Button btnEkle;
        private Button btnSil;
        private Button btnGonder;
        private Button btnKapat;
    }
}