namespace RestoranYonetimSistemi
{
    partial class MenuForm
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
            panelMenuUst = new Panel();
            lblBaslik = new Label();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            lblArama = new Label();
            txtArama = new TextBox();
            panelUrunler = new FlowLayoutPanel();
            btnKapat = new Button();
            panelMenuUst.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenuUst
            // 
            panelMenuUst.BackColor = Color.Maroon;
            panelMenuUst.Controls.Add(lblBaslik);
            panelMenuUst.Dock = DockStyle.Top;
            panelMenuUst.Location = new Point(0, 0);
            panelMenuUst.Name = "panelMenuUst";
            panelMenuUst.Size = new Size(1100, 75);
            panelMenuUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.Gold;
            lblBaslik.Location = new Point(25, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(314, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "RESTORAN MENÜSÜ";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblKategori.ForeColor = Color.Maroon;
            lblKategori.Location = new Point(25, 105);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(79, 21);
            lblKategori.TabIndex = 1;
            lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            cmbKategori.BackColor = Color.White;
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Font = new Font("Segoe UI", 12F);
            cmbKategori.ForeColor = Color.Black;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(125, 100);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(220, 29);
            cmbKategori.TabIndex = 2;
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblArama.ForeColor = Color.Maroon;
            lblArama.Location = new Point(390, 105);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(82, 21);
            lblArama.TabIndex = 3;
            lblArama.Text = "Ürün Ara:";
            // 
            // txtArama
            // 
            txtArama.BackColor = Color.White;
            txtArama.Font = new Font("Segoe UI", 12F);
            txtArama.ForeColor = Color.Black;
            txtArama.Location = new Point(495, 100);
            txtArama.Name = "txtArama";
            txtArama.PlaceholderText = "Ürün adı giriniz...";
            txtArama.Size = new Size(350, 29);
            txtArama.TabIndex = 4;
            // 
            // panelUrunler
            // 
            panelUrunler.AutoScroll = true;
            panelUrunler.Location = new Point(20, 155);
            panelUrunler.Name = "panelUrunler";
            panelUrunler.Size = new Size(1060, 480);
            panelUrunler.TabIndex = 5;
            // 
            // btnKapat
            // 
            btnKapat.BackColor = Color.Maroon;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnKapat.ForeColor = Color.White;
            btnKapat.Location = new Point(855, 655);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(220, 45);
            btnKapat.TabIndex = 6;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1100, 816);
            Controls.Add(btnKapat);
            Controls.Add(panelUrunler);
            Controls.Add(txtArama);
            Controls.Add(lblArama);
            Controls.Add(cmbKategori);
            Controls.Add(lblKategori);
            Controls.Add(panelMenuUst);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Restoran Menüsü";
            panelMenuUst.ResumeLayout(false);
            panelMenuUst.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelMenuUst;
        private Label lblBaslik;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblArama;
        private TextBox txtArama;
        private FlowLayoutPanel panelUrunler;
        private Button btnKapat;
    }
}