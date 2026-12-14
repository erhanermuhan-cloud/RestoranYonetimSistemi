namespace RestoranYonetimSistemi
{
    partial class RezervasyonListesiForm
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
            panelListeUst = new Panel();
            lblListeBaslik = new Label();
            dgvRezervasyonlar = new DataGridView();
            btnSil = new Button();
            btnKapat = new Button();
            panelListeUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlar).BeginInit();
            SuspendLayout();
            // 
            // panelListeUst
            // 
            panelListeUst.BackColor = Color.Maroon;
            panelListeUst.Controls.Add(lblListeBaslik);
            panelListeUst.Dock = DockStyle.Top;
            panelListeUst.Location = new Point(0, 0);
            panelListeUst.Name = "panelListeUst";
            panelListeUst.Size = new Size(1050, 70);
            panelListeUst.TabIndex = 0;
            // 
            // lblListeBaslik
            // 
            lblListeBaslik.AutoSize = true;
            lblListeBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblListeBaslik.ForeColor = Color.Gold;
            lblListeBaslik.Location = new Point(25, 15);
            lblListeBaslik.Name = "lblListeBaslik";
            lblListeBaslik.Size = new Size(303, 37);
            lblListeBaslik.TabIndex = 1;
            lblListeBaslik.Text = "REZERVASYON LİSTESİ";
            // 
            // dgvRezervasyonlar
            // 
            dgvRezervasyonlar.AllowUserToAddRows = false;
            dgvRezervasyonlar.AllowUserToDeleteRows = false;
            dgvRezervasyonlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRezervasyonlar.BackgroundColor = Color.White;
            dgvRezervasyonlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRezervasyonlar.Location = new Point(25, 100);
            dgvRezervasyonlar.MultiSelect = false;
            dgvRezervasyonlar.Name = "dgvRezervasyonlar";
            dgvRezervasyonlar.ReadOnly = true;
            dgvRezervasyonlar.RowHeadersVisible = false;
            dgvRezervasyonlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRezervasyonlar.Size = new Size(1000, 350);
            dgvRezervasyonlar.TabIndex = 1;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Maroon;
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(25, 480);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(260, 50);
            btnSil.TabIndex = 2;
            btnSil.Text = "Rezervasyonu İptal Et";
            btnSil.UseVisualStyleBackColor = false;
            // 
            // btnKapat
            // 
            btnKapat.BackColor = Color.DimGray;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnKapat.ForeColor = Color.White;
            btnKapat.Location = new Point(765, 480);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(260, 50);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            // 
            // RezervasyonListesiForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1050, 646);
            Controls.Add(btnKapat);
            Controls.Add(btnSil);
            Controls.Add(dgvRezervasyonlar);
            Controls.Add(panelListeUst);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RezervasyonListesiForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Rezervasyon Listesi";
            panelListeUst.ResumeLayout(false);
            panelListeUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelListeUst;
        private Label lblListeBaslik;
        private Button btnSil;
        private Button btnKapat;
        private DataGridView dgvRezervasyonlar;
    }
}