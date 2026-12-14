namespace RestoranYonetimSistemi
{
    partial class RezervasyonForm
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
            panelRezervasyonUst = new Panel();
            lblRezervasyonBaslik = new Label();
            lblMusteriAdi = new Label();
            lblSaat = new Label();
            lblTelefon = new Label();
            lblNotlar = new Label();
            lblKisiSayisi = new Label();
            lblTarih = new Label();
            lblMasaSecimi = new Label();
            txtMusteriAdi = new TextBox();
            txtTelefon = new TextBox();
            dtpTarih = new DateTimePicker();
            dtpSaat = new DateTimePicker();
            nudKisiSayisi = new NumericUpDown();
            cmbMasa = new ComboBox();
            txtNotlar = new TextBox();
            btnRezervasyonOlustur = new Button();
            btnIptal = new Button();
            panelRezervasyonUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisiSayisi).BeginInit();
            SuspendLayout();
            // 
            // panelRezervasyonUst
            // 
            panelRezervasyonUst.BackColor = Color.Maroon;
            panelRezervasyonUst.Controls.Add(lblRezervasyonBaslik);
            panelRezervasyonUst.Dock = DockStyle.Top;
            panelRezervasyonUst.Location = new Point(0, 0);
            panelRezervasyonUst.Name = "panelRezervasyonUst";
            panelRezervasyonUst.Size = new Size(734, 70);
            panelRezervasyonUst.TabIndex = 0;
            // 
            // lblRezervasyonBaslik
            // 
            lblRezervasyonBaslik.AutoSize = true;
            lblRezervasyonBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblRezervasyonBaslik.ForeColor = Color.Gold;
            lblRezervasyonBaslik.Location = new Point(25, 15);
            lblRezervasyonBaslik.Name = "lblRezervasyonBaslik";
            lblRezervasyonBaslik.Size = new Size(310, 37);
            lblRezervasyonBaslik.TabIndex = 0;
            lblRezervasyonBaslik.Text = "MASA REZERVASYONU";
            // 
            // lblMusteriAdi
            // 
            lblMusteriAdi.AutoSize = true;
            lblMusteriAdi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblMusteriAdi.ForeColor = Color.Maroon;
            lblMusteriAdi.Location = new Point(30, 90);
            lblMusteriAdi.Name = "lblMusteriAdi";
            lblMusteriAdi.Size = new Size(154, 21);
            lblMusteriAdi.TabIndex = 1;
            lblMusteriAdi.Text = "Müşteri Adı Soyadı";
            // 
            // lblSaat
            // 
            lblSaat.AutoSize = true;
            lblSaat.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblSaat.ForeColor = Color.Maroon;
            lblSaat.Location = new Point(380, 170);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(149, 21);
            lblSaat.TabIndex = 2;
            lblSaat.Text = "Rezervasyon Saati";
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTelefon.ForeColor = Color.Maroon;
            lblTelefon.Location = new Point(380, 90);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(145, 21);
            lblTelefon.TabIndex = 3;
            lblTelefon.Text = "Telefon Numarası";
            // 
            // lblNotlar
            // 
            lblNotlar.AutoSize = true;
            lblNotlar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblNotlar.ForeColor = Color.Maroon;
            lblNotlar.Location = new Point(30, 330);
            lblNotlar.Name = "lblNotlar";
            lblNotlar.Size = new Size(97, 21);
            lblNotlar.TabIndex = 4;
            lblNotlar.Text = "Özel Notlar";
            // 
            // lblKisiSayisi
            // 
            lblKisiSayisi.AutoSize = true;
            lblKisiSayisi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblKisiSayisi.ForeColor = Color.Maroon;
            lblKisiSayisi.Location = new Point(30, 250);
            lblKisiSayisi.Name = "lblKisiSayisi";
            lblKisiSayisi.Size = new Size(85, 21);
            lblKisiSayisi.TabIndex = 5;
            lblKisiSayisi.Text = "Kişi Sayısı";
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTarih.ForeColor = Color.Maroon;
            lblTarih.Location = new Point(30, 170);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(154, 21);
            lblTarih.TabIndex = 6;
            lblTarih.Text = "Rezervasyon Tarihi";
            // 
            // lblMasaSecimi
            // 
            lblMasaSecimi.AutoSize = true;
            lblMasaSecimi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblMasaSecimi.ForeColor = Color.Maroon;
            lblMasaSecimi.Location = new Point(380, 250);
            lblMasaSecimi.Name = "lblMasaSecimi";
            lblMasaSecimi.Size = new Size(105, 21);
            lblMasaSecimi.TabIndex = 7;
            lblMasaSecimi.Text = "Masa Seçimi";
            // 
            // txtMusteriAdi
            // 
            txtMusteriAdi.Font = new Font("Segoe UI", 12F);
            txtMusteriAdi.Location = new Point(30, 120);
            txtMusteriAdi.Name = "txtMusteriAdi";
            txtMusteriAdi.Size = new Size(310, 29);
            txtMusteriAdi.TabIndex = 8;
            // 
            // txtTelefon
            // 
            txtTelefon.Font = new Font("Segoe UI", 12F);
            txtTelefon.Location = new Point(380, 120);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(310, 29);
            txtTelefon.TabIndex = 9;
            // 
            // dtpTarih
            // 
            dtpTarih.Font = new Font("Segoe UI", 12F);
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(30, 200);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(310, 29);
            dtpTarih.TabIndex = 10;
            // 
            // dtpSaat
            // 
            dtpSaat.CalendarFont = new Font("Segoe UI", 10F);
            dtpSaat.CustomFormat = "HH:mm";
            dtpSaat.Font = new Font("Segoe UI", 12F);
            dtpSaat.Format = DateTimePickerFormat.Custom;
            dtpSaat.Location = new Point(380, 200);
            dtpSaat.Name = "dtpSaat";
            dtpSaat.ShowUpDown = true;
            dtpSaat.Size = new Size(310, 29);
            dtpSaat.TabIndex = 11;
            // 
            // nudKisiSayisi
            // 
            nudKisiSayisi.Font = new Font("Segoe UI", 12F);
            nudKisiSayisi.Location = new Point(30, 280);
            nudKisiSayisi.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            nudKisiSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKisiSayisi.Name = "nudKisiSayisi";
            nudKisiSayisi.Size = new Size(310, 29);
            nudKisiSayisi.TabIndex = 12;
            nudKisiSayisi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.Font = new Font("Segoe UI", 12F);
            cmbMasa.FormattingEnabled = true;
            cmbMasa.Location = new Point(380, 280);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(310, 29);
            cmbMasa.TabIndex = 13;
            // 
            // txtNotlar
            // 
            txtNotlar.Font = new Font("Segoe UI", 12F);
            txtNotlar.Location = new Point(30, 360);
            txtNotlar.Multiline = true;
            txtNotlar.Name = "txtNotlar";
            txtNotlar.Size = new Size(660, 65);
            txtNotlar.TabIndex = 14;
            // 
            // btnRezervasyonOlustur
            // 
            btnRezervasyonOlustur.BackColor = Color.Maroon;
            btnRezervasyonOlustur.Cursor = Cursors.Hand;
            btnRezervasyonOlustur.FlatAppearance.BorderSize = 0;
            btnRezervasyonOlustur.FlatStyle = FlatStyle.Flat;
            btnRezervasyonOlustur.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRezervasyonOlustur.ForeColor = Color.White;
            btnRezervasyonOlustur.Location = new Point(30, 450);
            btnRezervasyonOlustur.Name = "btnRezervasyonOlustur";
            btnRezervasyonOlustur.Size = new Size(310, 50);
            btnRezervasyonOlustur.TabIndex = 15;
            btnRezervasyonOlustur.Text = "Rezervasyon Oluştur";
            btnRezervasyonOlustur.UseVisualStyleBackColor = false;
            // 
            // btnIptal
            // 
            btnIptal.BackColor = Color.DimGray;
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnIptal.ForeColor = Color.White;
            btnIptal.Location = new Point(380, 450);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(310, 50);
            btnIptal.TabIndex = 16;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            // 
            // RezervasyonForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(734, 692);
            Controls.Add(btnIptal);
            Controls.Add(btnRezervasyonOlustur);
            Controls.Add(txtNotlar);
            Controls.Add(cmbMasa);
            Controls.Add(nudKisiSayisi);
            Controls.Add(dtpSaat);
            Controls.Add(dtpTarih);
            Controls.Add(txtTelefon);
            Controls.Add(txtMusteriAdi);
            Controls.Add(lblMasaSecimi);
            Controls.Add(lblTarih);
            Controls.Add(lblKisiSayisi);
            Controls.Add(lblNotlar);
            Controls.Add(lblTelefon);
            Controls.Add(lblSaat);
            Controls.Add(lblMusteriAdi);
            Controls.Add(panelRezervasyonUst);
            Font = new Font("Segoe UI", 10F);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RezervasyonForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Masa Rezervasyonu";
            panelRezervasyonUst.ResumeLayout(false);
            panelRezervasyonUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisiSayisi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelRezervasyonUst;
        private Label lblRezervasyonBaslik;
        private Label lblMusteriAdi;
        private Label lblSaat;
        private Label lblTelefon;
        private Label lblNotlar;
        private Label lblKisiSayisi;
        private Label lblTarih;
        private Label lblMasaSecimi;
        private TextBox txtMusteriAdi;
        private TextBox txtTelefon;
        private DateTimePicker dtpTarih;
        private DateTimePicker dtpSaat;
        private NumericUpDown nudKisiSayisi;
        private ComboBox cmbMasa;
        private TextBox txtNotlar;
        private Button btnRezervasyonOlustur;
        private Button btnIptal;
    }
}