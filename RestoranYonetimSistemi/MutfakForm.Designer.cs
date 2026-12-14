namespace RestoranYonetimSistemi
{
    partial class MutfakForm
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
            panelMutfakUst = new Panel();
            lblBaslik = new Label();
            panelSiparisler = new FlowLayoutPanel();
            btnYenile = new Button();
            btnKapat = new Button();
            panelMutfakUst.SuspendLayout();
            SuspendLayout();
            // 
            // panelMutfakUst
            // 
            panelMutfakUst.BackColor = Color.Maroon;
            panelMutfakUst.Controls.Add(lblBaslik);
            panelMutfakUst.Dock = DockStyle.Top;
            panelMutfakUst.Location = new Point(0, 0);
            panelMutfakUst.Name = "panelMutfakUst";
            panelMutfakUst.Size = new Size(1150, 75);
            panelMutfakUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.Gold;
            lblBaslik.Location = new Point(25, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(259, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "MUTFAK EKRANI";
            // 
            // panelSiparisler
            // 
            panelSiparisler.AutoScroll = true;
            panelSiparisler.Location = new Point(20, 100);
            panelSiparisler.Name = "panelSiparisler";
            panelSiparisler.Size = new Size(1110, 570);
            panelSiparisler.TabIndex = 1;
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.Maroon;
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnYenile.ForeColor = Color.White;
            btnYenile.Location = new Point(25, 690);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(200, 45);
            btnYenile.TabIndex = 2;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            // 
            // btnKapat
            // 
            btnKapat.BackColor = Color.DimGray;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnKapat.ForeColor = Color.White;
            btnKapat.Location = new Point(925, 690);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(200, 45);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            // 
            // MutfakForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1150, 850);
            Controls.Add(btnKapat);
            Controls.Add(btnYenile);
            Controls.Add(panelSiparisler);
            Controls.Add(panelMutfakUst);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MutfakForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mutfak Ekranı";
            panelMutfakUst.ResumeLayout(false);
            panelMutfakUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMutfakUst;
        private Label lblBaslik;
        private FlowLayoutPanel panelSiparisler;
        private Button btnYenile;
        private Button btnKapat;
    }
}