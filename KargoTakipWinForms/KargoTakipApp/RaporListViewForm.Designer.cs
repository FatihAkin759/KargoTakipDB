namespace KargoTakipApp
{
    partial class RaporListViewForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.ComboBox cmbIl;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblTutarAralik;
        private System.Windows.Forms.TextBox txtMinTutar;
        private System.Windows.Forms.Label lblTutarTire;
        private System.Windows.Forms.TextBox txtMaxTutar;
        private System.Windows.Forms.Button btnSorgula;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.ListView lstRapor;
        private System.Windows.Forms.GroupBox grpMetinAra;
        private System.Windows.Forms.TextBox txtRaporMetin;
        private System.Windows.Forms.Label lblArananKelime;
        private System.Windows.Forms.TextBox txtKelimeAra;
        private System.Windows.Forms.Button btnBastanBul;
        private System.Windows.Forms.Button btnSonrakiBul;
        private System.Windows.Forms.Button btnKapat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblIl = new System.Windows.Forms.Label();
            this.cmbIl = new System.Windows.Forms.ComboBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblTutarAralik = new System.Windows.Forms.Label();
            this.txtMinTutar = new System.Windows.Forms.TextBox();
            this.lblTutarTire = new System.Windows.Forms.Label();
            this.txtMaxTutar = new System.Windows.Forms.TextBox();
            this.btnSorgula = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lstRapor = new System.Windows.Forms.ListView();
            this.grpMetinAra = new System.Windows.Forms.GroupBox();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnSonrakiBul = new System.Windows.Forms.Button();
            this.btnBastanBul = new System.Windows.Forms.Button();
            this.txtKelimeAra = new System.Windows.Forms.TextBox();
            this.lblArananKelime = new System.Windows.Forms.Label();
            this.txtRaporMetin = new System.Windows.Forms.TextBox();

            this.grpMetinAra.SuspendLayout();
            this.SuspendLayout();

            this.lblIl.AutoSize = true;
            this.lblIl.Location = new System.Drawing.Point(12, 16);
            this.lblIl.Text = "Çıkış İli:";

            this.cmbIl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIl.Location = new System.Drawing.Point(72, 12);
            this.cmbIl.Name = "cmbIl";
            this.cmbIl.Size = new System.Drawing.Size(140, 24);

            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(224, 16);
            this.lblDurum.Text = "Durum:";

            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(278, 12);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(140, 24);

            this.lblTutarAralik.AutoSize = true;
            this.lblTutarAralik.Location = new System.Drawing.Point(430, 16);
            this.lblTutarAralik.Text = "Tutar Aralığı (TL):";

            this.txtMinTutar.Location = new System.Drawing.Point(548, 13);
            this.txtMinTutar.Name = "txtMinTutar";
            this.txtMinTutar.Size = new System.Drawing.Size(65, 22);
            this.txtMinTutar.Text = "0";

            this.lblTutarTire.AutoSize = true;
            this.lblTutarTire.Location = new System.Drawing.Point(618, 16);
            this.lblTutarTire.Text = "-";

            this.txtMaxTutar.Location = new System.Drawing.Point(630, 13);
            this.txtMaxTutar.Name = "txtMaxTutar";
            this.txtMaxTutar.Size = new System.Drawing.Size(65, 22);
            this.txtMaxTutar.Text = "5000";

            this.btnSorgula.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSorgula.ForeColor = System.Drawing.Color.White;
            this.btnSorgula.Location = new System.Drawing.Point(708, 10);
            this.btnSorgula.Name = "btnSorgula";
            this.btnSorgula.Size = new System.Drawing.Size(110, 27);
            this.btnSorgula.Text = "Filtrele / Getir";
            this.btnSorgula.UseVisualStyleBackColor = false;
            this.btnSorgula.Click += new System.EventHandler(this.btnSorgula_Click);

            this.btnSifirla.Location = new System.Drawing.Point(826, 10);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(86, 27);
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = true;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.lstRapor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstRapor.FullRowSelect = true;
            this.lstRapor.GridLines = true;
            this.lstRapor.Location = new System.Drawing.Point(12, 46);
            this.lstRapor.Name = "lstRapor";
            this.lstRapor.Size = new System.Drawing.Size(900, 278);
            this.lstRapor.UseCompatibleStateImageBehavior = false;
            this.lstRapor.View = System.Windows.Forms.View.Details;
            this.lstRapor.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.lstRapor_ColumnClick);

            this.grpMetinAra.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpMetinAra.Controls.Add(this.btnKapat);
            this.grpMetinAra.Controls.Add(this.btnSonrakiBul);
            this.grpMetinAra.Controls.Add(this.btnBastanBul);
            this.grpMetinAra.Controls.Add(this.txtKelimeAra);
            this.grpMetinAra.Controls.Add(this.lblArananKelime);
            this.grpMetinAra.Controls.Add(this.txtRaporMetin);
            this.grpMetinAra.Location = new System.Drawing.Point(12, 332);
            this.grpMetinAra.Name = "grpMetinAra";
            this.grpMetinAra.Size = new System.Drawing.Size(900, 198);
            this.grpMetinAra.TabStop = false;
            this.grpMetinAra.Text = "Rapor Özeti ve IndexOf ile Metin Arama (Sıralama için sütun başlıklarına tıklayınız)";

            this.txtRaporMetin.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRaporMetin.BackColor = System.Drawing.Color.White;
            this.txtRaporMetin.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtRaporMetin.HideSelection = false;
            this.txtRaporMetin.Location = new System.Drawing.Point(12, 24);
            this.txtRaporMetin.Multiline = true;
            this.txtRaporMetin.Name = "txtRaporMetin";
            this.txtRaporMetin.ReadOnly = true;
            this.txtRaporMetin.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRaporMetin.Size = new System.Drawing.Size(874, 126);

            this.lblArananKelime.AutoSize = true;
            this.lblArananKelime.Location = new System.Drawing.Point(12, 162);
            this.lblArananKelime.Text = "Metinde Ara:";

            this.txtKelimeAra.Location = new System.Drawing.Point(104, 159);
            this.txtKelimeAra.Name = "txtKelimeAra";
            this.txtKelimeAra.Size = new System.Drawing.Size(220, 22);

            this.btnBastanBul.Location = new System.Drawing.Point(334, 156);
            this.btnBastanBul.Name = "btnBastanBul";
            this.btnBastanBul.Size = new System.Drawing.Size(105, 28);
            this.btnBastanBul.Text = "Baştan Bul";
            this.btnBastanBul.UseVisualStyleBackColor = true;
            this.btnBastanBul.Click += new System.EventHandler(this.btnBastanBul_Click);

            this.btnSonrakiBul.Location = new System.Drawing.Point(446, 156);
            this.btnSonrakiBul.Name = "btnSonrakiBul";
            this.btnSonrakiBul.Size = new System.Drawing.Size(115, 28);
            this.btnSonrakiBul.Text = "Sonrakini Bul";
            this.btnSonrakiBul.UseVisualStyleBackColor = true;
            this.btnSonrakiBul.Click += new System.EventHandler(this.btnSonrakiBul_Click);

            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(746, 156);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(140, 28);
            this.btnKapat.Text = "Ana Menüye Dön";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 542);
            this.Controls.Add(this.grpMetinAra);
            this.Controls.Add(this.lstRapor);
            this.Controls.Add(this.btnSifirla);
            this.Controls.Add(this.btnSorgula);
            this.Controls.Add(this.txtMaxTutar);
            this.Controls.Add(this.lblTutarTire);
            this.Controls.Add(this.txtMinTutar);
            this.Controls.Add(this.lblTutarAralik);
            this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.cmbIl);
            this.Controls.Add(this.lblIl);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.Name = "RaporListViewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gelişmiş ListView Raporu ve Metin Arama";
            this.Load += new System.EventHandler(this.RaporListViewForm_Load);

            this.grpMetinAra.ResumeLayout(false);
            this.grpMetinAra.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
