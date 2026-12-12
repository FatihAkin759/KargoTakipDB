namespace KargoTakipApp
{
    partial class UcretHesaplaForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpOlculer;
        private System.Windows.Forms.Label lblEn;
        private System.Windows.Forms.TextBox txtEn;
        private System.Windows.Forms.Label lblBoy;
        private System.Windows.Forms.TextBox txtBoy;
        private System.Windows.Forms.Label lblYukseklik;
        private System.Windows.Forms.TextBox txtYukseklik;
        private System.Windows.Forms.Label lblAgirlik;
        private System.Windows.Forms.TextBox txtAgirlik;
        private System.Windows.Forms.Label lblMesafe;
        private System.Windows.Forms.TextBox txtMesafe;
        private System.Windows.Forms.GroupBox grpGonderiTipi;
        private System.Windows.Forms.RadioButton rdbStandart;
        private System.Windows.Forms.RadioButton rdbEkspres;
        private System.Windows.Forms.RadioButton rdbKirilabilir;
        private System.Windows.Forms.RadioButton rdbSoguk;
        private System.Windows.Forms.GroupBox grpEkHizmet;
        private System.Windows.Forms.CheckBox chkSigorta;
        private System.Windows.Forms.CheckBox chkAdrestenAlim;
        private System.Windows.Forms.CheckBox chkKapidaOdeme;
        private System.Windows.Forms.Panel pnlSonuc;
        private System.Windows.Forms.Label lblSonucDetay;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Button btnAktar;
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
            this.grpOlculer = new System.Windows.Forms.GroupBox();
            this.txtMesafe = new System.Windows.Forms.TextBox();
            this.lblMesafe = new System.Windows.Forms.Label();
            this.txtAgirlik = new System.Windows.Forms.TextBox();
            this.lblAgirlik = new System.Windows.Forms.Label();
            this.txtYukseklik = new System.Windows.Forms.TextBox();
            this.lblYukseklik = new System.Windows.Forms.Label();
            this.txtBoy = new System.Windows.Forms.TextBox();
            this.lblBoy = new System.Windows.Forms.Label();
            this.txtEn = new System.Windows.Forms.TextBox();
            this.lblEn = new System.Windows.Forms.Label();
            this.grpGonderiTipi = new System.Windows.Forms.GroupBox();
            this.rdbSoguk = new System.Windows.Forms.RadioButton();
            this.rdbKirilabilir = new System.Windows.Forms.RadioButton();
            this.rdbEkspres = new System.Windows.Forms.RadioButton();
            this.rdbStandart = new System.Windows.Forms.RadioButton();
            this.grpEkHizmet = new System.Windows.Forms.GroupBox();
            this.chkKapidaOdeme = new System.Windows.Forms.CheckBox();
            this.chkAdrestenAlim = new System.Windows.Forms.CheckBox();
            this.chkSigorta = new System.Windows.Forms.CheckBox();
            this.pnlSonuc = new System.Windows.Forms.Panel();
            this.lblSonucDetay = new System.Windows.Forms.Label();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.btnAktar = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();

            this.grpOlculer.SuspendLayout();
            this.grpGonderiTipi.SuspendLayout();
            this.grpEkHizmet.SuspendLayout();
            this.pnlSonuc.SuspendLayout();
            this.SuspendLayout();

            this.grpOlculer.Controls.Add(this.txtMesafe);
            this.grpOlculer.Controls.Add(this.lblMesafe);
            this.grpOlculer.Controls.Add(this.txtAgirlik);
            this.grpOlculer.Controls.Add(this.lblAgirlik);
            this.grpOlculer.Controls.Add(this.txtYukseklik);
            this.grpOlculer.Controls.Add(this.lblYukseklik);
            this.grpOlculer.Controls.Add(this.txtBoy);
            this.grpOlculer.Controls.Add(this.lblBoy);
            this.grpOlculer.Controls.Add(this.txtEn);
            this.grpOlculer.Controls.Add(this.lblEn);
            this.grpOlculer.Location = new System.Drawing.Point(14, 14);
            this.grpOlculer.Name = "grpOlculer";
            this.grpOlculer.Size = new System.Drawing.Size(556, 118);
            this.grpOlculer.TabIndex = 0;
            this.grpOlculer.TabStop = false;
            this.grpOlculer.Text = "Kargo Boyut ve Mesafe Bilgileri";

            this.lblEn.AutoSize = true;
            this.lblEn.Location = new System.Drawing.Point(14, 28);
            this.lblEn.Text = "En (cm):";
            this.txtEn.Location = new System.Drawing.Point(14, 48);
            this.txtEn.Name = "txtEn";
            this.txtEn.Size = new System.Drawing.Size(90, 22);
            this.txtEn.Text = "30";

            this.lblBoy.AutoSize = true;
            this.lblBoy.Location = new System.Drawing.Point(118, 28);
            this.lblBoy.Text = "Boy (cm):";
            this.txtBoy.Location = new System.Drawing.Point(118, 48);
            this.txtBoy.Name = "txtBoy";
            this.txtBoy.Size = new System.Drawing.Size(90, 22);
            this.txtBoy.Text = "40";

            this.lblYukseklik.AutoSize = true;
            this.lblYukseklik.Location = new System.Drawing.Point(222, 28);
            this.lblYukseklik.Text = "Yükseklik (cm):";
            this.txtYukseklik.Location = new System.Drawing.Point(222, 48);
            this.txtYukseklik.Name = "txtYukseklik";
            this.txtYukseklik.Size = new System.Drawing.Size(100, 22);
            this.txtYukseklik.Text = "20";

            this.lblAgirlik.AutoSize = true;
            this.lblAgirlik.Location = new System.Drawing.Point(338, 28);
            this.lblAgirlik.Text = "Ağırlık (kg):";
            this.txtAgirlik.Location = new System.Drawing.Point(338, 48);
            this.txtAgirlik.Name = "txtAgirlik";
            this.txtAgirlik.Size = new System.Drawing.Size(95, 22);
            this.txtAgirlik.Text = "5";

            this.lblMesafe.AutoSize = true;
            this.lblMesafe.Location = new System.Drawing.Point(446, 28);
            this.lblMesafe.Text = "Mesafe (km):";
            this.txtMesafe.Location = new System.Drawing.Point(446, 48);
            this.txtMesafe.Name = "txtMesafe";
            this.txtMesafe.Size = new System.Drawing.Size(95, 22);
            this.txtMesafe.Text = "350";

            this.grpGonderiTipi.Controls.Add(this.rdbSoguk);
            this.grpGonderiTipi.Controls.Add(this.rdbKirilabilir);
            this.grpGonderiTipi.Controls.Add(this.rdbEkspres);
            this.grpGonderiTipi.Controls.Add(this.rdbStandart);
            this.grpGonderiTipi.Location = new System.Drawing.Point(14, 142);
            this.grpGonderiTipi.Name = "grpGonderiTipi";
            this.grpGonderiTipi.Size = new System.Drawing.Size(270, 130);
            this.grpGonderiTipi.TabIndex = 1;
            this.grpGonderiTipi.TabStop = false;
            this.grpGonderiTipi.Text = "Gönderi Tipi";

            this.rdbStandart.AutoSize = true;
            this.rdbStandart.Checked = true;
            this.rdbStandart.Location = new System.Drawing.Point(16, 26);
            this.rdbStandart.Name = "rdbStandart";
            this.rdbStandart.TabStop = true;
            this.rdbStandart.Text = "Standart";

            this.rdbEkspres.AutoSize = true;
            this.rdbEkspres.Location = new System.Drawing.Point(16, 52);
            this.rdbEkspres.Name = "rdbEkspres";
            this.rdbEkspres.Text = "Ekspres";

            this.rdbKirilabilir.AutoSize = true;
            this.rdbKirilabilir.Location = new System.Drawing.Point(16, 78);
            this.rdbKirilabilir.Name = "rdbKirilabilir";
            this.rdbKirilabilir.Text = "Kırılabilir";

            this.rdbSoguk.AutoSize = true;
            this.rdbSoguk.Location = new System.Drawing.Point(16, 104);
            this.rdbSoguk.Name = "rdbSoguk";
            this.rdbSoguk.Text = "Soğuk Zincir";

            this.grpEkHizmet.Controls.Add(this.chkKapidaOdeme);
            this.grpEkHizmet.Controls.Add(this.chkAdrestenAlim);
            this.grpEkHizmet.Controls.Add(this.chkSigorta);
            this.grpEkHizmet.Location = new System.Drawing.Point(296, 142);
            this.grpEkHizmet.Name = "grpEkHizmet";
            this.grpEkHizmet.Size = new System.Drawing.Size(274, 130);
            this.grpEkHizmet.TabIndex = 2;
            this.grpEkHizmet.TabStop = false;
            this.grpEkHizmet.Text = "Ek Hizmetler";

            this.chkSigorta.AutoSize = true;
            this.chkSigorta.Location = new System.Drawing.Point(16, 28);
            this.chkSigorta.Name = "chkSigorta";
            this.chkSigorta.Text = "Sigortalı Gönderim (+25 TL)";

            this.chkAdrestenAlim.AutoSize = true;
            this.chkAdrestenAlim.Location = new System.Drawing.Point(16, 58);
            this.chkAdrestenAlim.Name = "chkAdrestenAlim";
            this.chkAdrestenAlim.Text = "Adresten Alım (+20 TL)";

            this.chkKapidaOdeme.AutoSize = true;
            this.chkKapidaOdeme.Location = new System.Drawing.Point(16, 88);
            this.chkKapidaOdeme.Name = "chkKapidaOdeme";
            this.chkKapidaOdeme.Text = "Kapıda Ödeme Hizmeti (+15 TL)";

            this.pnlSonuc.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlSonuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSonuc.Controls.Add(this.lblSonucDetay);
            this.pnlSonuc.Location = new System.Drawing.Point(14, 282);
            this.pnlSonuc.Name = "pnlSonuc";
            this.pnlSonuc.Size = new System.Drawing.Size(556, 86);
            this.pnlSonuc.TabIndex = 3;

            this.lblSonucDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSonucDetay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblSonucDetay.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblSonucDetay.Location = new System.Drawing.Point(0, 0);
            this.lblSonucDetay.Name = "lblSonucDetay";
            this.lblSonucDetay.Padding = new System.Windows.Forms.Padding(10);
            this.lblSonucDetay.Size = new System.Drawing.Size(554, 84);
            this.lblSonucDetay.Text = "Hesaplamak için 'Hesapla' butonuna basınız.";

            this.btnHesapla.BackColor = System.Drawing.Color.SteelBlue;
            this.btnHesapla.ForeColor = System.Drawing.Color.White;
            this.btnHesapla.Location = new System.Drawing.Point(14, 380);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(140, 34);
            this.btnHesapla.TabIndex = 4;
            this.btnHesapla.Text = "Hesapla";
            this.btnHesapla.UseVisualStyleBackColor = false;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);

            this.btnAktar.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnAktar.ForeColor = System.Drawing.Color.White;
            this.btnAktar.Location = new System.Drawing.Point(166, 380);
            this.btnAktar.Name = "btnAktar";
            this.btnAktar.Size = new System.Drawing.Size(210, 34);
            this.btnAktar.TabIndex = 5;
            this.btnAktar.Text = "Değerleri Ana Forma Aktar";
            this.btnAktar.UseVisualStyleBackColor = false;
            this.btnAktar.Click += new System.EventHandler(this.btnAktar_Click);

            this.btnKapat.Location = new System.Drawing.Point(450, 380);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(120, 34);
            this.btnKapat.TabIndex = 6;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 428);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnAktar);
            this.Controls.Add(this.btnHesapla);
            this.Controls.Add(this.pnlSonuc);
            this.Controls.Add(this.grpEkHizmet);
            this.Controls.Add(this.grpGonderiTipi);
            this.Controls.Add(this.grpOlculer);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "UcretHesaplaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kargo Ücret ve Desi Hesaplayıcı";
            this.Load += new System.EventHandler(this.UcretHesaplaForm_Load);

            this.grpOlculer.ResumeLayout(false);
            this.grpOlculer.PerformLayout();
            this.grpGonderiTipi.ResumeLayout(false);
            this.grpGonderiTipi.PerformLayout();
            this.grpEkHizmet.ResumeLayout(false);
            this.grpEkHizmet.PerformLayout();
            this.pnlSonuc.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
