namespace RestoranYonetimSistemi
{
    partial class HesapForm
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
            panelHesapUst = new Panel();
            lblBaslik = new Label();
            lblMasaSecimi = new Label();
            lblSiparisDetay = new Label();
            lblToplam = new Label();
            lblHesapBolme = new Label();
            lblKalan = new Label();
            lblKisiSayisi = new Label();
            cmbMasa = new ComboBox();
            dgvHesap = new DataGridView();
            nudKisi = new NumericUpDown();
            lstBolme = new ListBox();
            btnEsit = new Button();
            btnUrun = new Button();
            btnSifirla = new Button();
            btnOdeme = new Button();
            btnKapat = new Button();
            panelHesapUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHesap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKisi).BeginInit();
            SuspendLayout();
            // 
            // panelHesapUst
            // 
            panelHesapUst.BackColor = Color.Maroon;
            panelHesapUst.Controls.Add(lblBaslik);
            panelHesapUst.Dock = DockStyle.Top;
            panelHesapUst.Location = new Point(0, 0);
            panelHesapUst.Name = "panelHesapUst";
            panelHesapUst.Size = new Size(1314, 75);
            panelHesapUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.Gold;
            lblBaslik.Location = new Point(25, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(381, 41);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "HESAP BÖLME VE ÖDEME";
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
            lblSiparisDetay.Location = new Point(25, 155);
            lblSiparisDetay.Name = "lblSiparisDetay";
            lblSiparisDetay.Size = new Size(182, 30);
            lblSiparisDetay.TabIndex = 2;
            lblSiparisDetay.Text = "Sipariş Detayları";
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblToplam.ForeColor = Color.Maroon;
            lblToplam.Location = new Point(25, 520);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(294, 37);
            lblToplam.TabIndex = 3;
            lblToplam.Text = "Toplam Tutar: 0,00 TL";
            // 
            // lblHesapBolme
            // 
            lblHesapBolme.AutoSize = true;
            lblHesapBolme.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblHesapBolme.ForeColor = Color.Maroon;
            lblHesapBolme.Location = new Point(675, 105);
            lblHesapBolme.Name = "lblHesapBolme";
            lblHesapBolme.Size = new Size(163, 32);
            lblHesapBolme.TabIndex = 4;
            lblHesapBolme.Text = "Hesap Bölme";
            // 
            // lblKalan
            // 
            lblKalan.AutoSize = true;
            lblKalan.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKalan.ForeColor = Color.Maroon;
            lblKalan.Location = new Point(25, 565);
            lblKalan.Name = "lblKalan";
            lblKalan.Size = new Size(254, 25);
            lblKalan.TabIndex = 5;
            lblKalan.Text = "Dağıtılmamış Tutar: 0,00 TL";
            // 
            // lblKisiSayisi
            // 
            lblKisiSayisi.AutoSize = true;
            lblKisiSayisi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblKisiSayisi.ForeColor = Color.Maroon;
            lblKisiSayisi.Location = new Point(675, 160);
            lblKisiSayisi.Name = "lblKisiSayisi";
            lblKisiSayisi.Size = new Size(89, 21);
            lblKisiSayisi.TabIndex = 6;
            lblKisiSayisi.Text = "Kişi Sayısı:";
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.FormattingEnabled = true;
            cmbMasa.Location = new Point(160, 100);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(380, 28);
            cmbMasa.TabIndex = 7;
            // 
            // dgvHesap
            // 
            dgvHesap.AllowUserToAddRows = false;
            dgvHesap.AllowUserToDeleteRows = false;
            dgvHesap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHesap.BackgroundColor = Color.White;
            dgvHesap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHesap.Location = new Point(25, 195);
            dgvHesap.MultiSelect = false;
            dgvHesap.Name = "dgvHesap";
            dgvHesap.ReadOnly = true;
            dgvHesap.RowHeadersVisible = false;
            dgvHesap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHesap.Size = new Size(620, 300);
            dgvHesap.TabIndex = 8;
            // 
            // nudKisi
            // 
            nudKisi.Location = new Point(820, 155);
            nudKisi.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudKisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKisi.Name = "nudKisi";
            nudKisi.Size = new Size(290, 27);
            nudKisi.TabIndex = 9;
            nudKisi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lstBolme
            // 
            lstBolme.BackColor = Color.White;
            lstBolme.FormattingEnabled = true;
            lstBolme.IntegralHeight = false;
            lstBolme.Location = new Point(675, 325);
            lstBolme.Name = "lstBolme";
            lstBolme.Size = new Size(435, 225);
            lstBolme.TabIndex = 10;
            // 
            // btnEsit
            // 
            btnEsit.BackColor = Color.Maroon;
            btnEsit.Cursor = Cursors.Hand;
            btnEsit.FlatAppearance.BorderSize = 0;
            btnEsit.FlatStyle = FlatStyle.Flat;
            btnEsit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnEsit.ForeColor = Color.White;
            btnEsit.Location = new Point(675, 205);
            btnEsit.Name = "btnEsit";
            btnEsit.Size = new Size(435, 45);
            btnEsit.TabIndex = 13;
            btnEsit.Text = "Eşit Böl";
            btnEsit.UseVisualStyleBackColor = false;
            // 
            // btnUrun
            // 
            btnUrun.BackColor = Color.Brown;
            btnUrun.Cursor = Cursors.Hand;
            btnUrun.FlatAppearance.BorderSize = 0;
            btnUrun.FlatStyle = FlatStyle.Flat;
            btnUrun.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnUrun.ForeColor = Color.White;
            btnUrun.Location = new Point(675, 265);
            btnUrun.Name = "btnUrun";
            btnUrun.Size = new Size(435, 45);
            btnUrun.TabIndex = 14;
            btnUrun.Text = "Seçili Ürünü Kişiye Ekle";
            btnUrun.UseVisualStyleBackColor = false;
            // 
            // btnSifirla
            // 
            btnSifirla.BackColor = Color.DimGray;
            btnSifirla.Cursor = Cursors.Hand;
            btnSifirla.FlatAppearance.BorderSize = 0;
            btnSifirla.FlatStyle = FlatStyle.Flat;
            btnSifirla.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSifirla.ForeColor = Color.White;
            btnSifirla.Location = new Point(675, 565);
            btnSifirla.Name = "btnSifirla";
            btnSifirla.Size = new Size(435, 40);
            btnSifirla.TabIndex = 15;
            btnSifirla.Text = "Bölmeyi Sıfırla";
            btnSifirla.UseVisualStyleBackColor = false;
            // 
            // btnOdeme
            // 
            btnOdeme.BackColor = Color.ForestGreen;
            btnOdeme.Cursor = Cursors.Hand;
            btnOdeme.FlatAppearance.BorderSize = 0;
            btnOdeme.FlatStyle = FlatStyle.Flat;
            btnOdeme.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnOdeme.ForeColor = Color.White;
            btnOdeme.Location = new Point(25, 645);
            btnOdeme.Name = "btnOdeme";
            btnOdeme.Size = new Size(620, 50);
            btnOdeme.TabIndex = 16;
            btnOdeme.Text = "Ödemeyi Tamamla";
            btnOdeme.UseVisualStyleBackColor = false;
            // 
            // btnKapat
            // 
            btnKapat.BackColor = Color.Maroon;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnKapat.ForeColor = Color.White;
            btnKapat.Location = new Point(675, 645);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(435, 50);
            btnKapat.TabIndex = 17;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            // 
            // HesapForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1314, 960);
            Controls.Add(btnKapat);
            Controls.Add(btnOdeme);
            Controls.Add(btnSifirla);
            Controls.Add(btnUrun);
            Controls.Add(btnEsit);
            Controls.Add(lstBolme);
            Controls.Add(nudKisi);
            Controls.Add(dgvHesap);
            Controls.Add(cmbMasa);
            Controls.Add(lblKisiSayisi);
            Controls.Add(lblKalan);
            Controls.Add(lblHesapBolme);
            Controls.Add(lblToplam);
            Controls.Add(lblSiparisDetay);
            Controls.Add(lblMasaSecimi);
            Controls.Add(panelHesapUst);
            Font = new Font("Segoe UI", 11F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "HesapForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hesap Bölme ve Ödeme";
            panelHesapUst.ResumeLayout(false);
            panelHesapUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHesap).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKisi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHesapUst;
        private Label lblBaslik;
        private Label lblMasaSecimi;
        private Label lblSiparisDetay;
        private Label lblToplam;
        private Label lblHesapBolme;
        private Label lblKalan;
        private Label lblKisiSayisi;
        private ComboBox cmbMasa;
        private DataGridView dgvHesap;
        private NumericUpDown nudKisi;
        private ListBox lstBolme;
        private Button btnEsit;
        private Button btnUrun;
        private Button btnSifirla;
        private Button btnOdeme;
        private Button btnKapat;
    }
}