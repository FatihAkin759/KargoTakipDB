namespace KargoTakipApp
{
    partial class KuryeAracForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblSubeFiltre;
        private System.Windows.Forms.ComboBox cmbSubeFiltre;
        private System.Windows.Forms.Label lblSirala;
        private System.Windows.Forms.ComboBox cmbSirala;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Button btnIlk;
        private System.Windows.Forms.Button btnOnceki;
        private System.Windows.Forms.Label lblSayac;
        private System.Windows.Forms.Button btnSonraki;
        private System.Windows.Forms.Button btnSon;
        private System.Windows.Forms.DataGridView dgvKuryeler;
        private System.Windows.Forms.GroupBox grpKuryeBilgi;
        private System.Windows.Forms.Label lblSicil;
        private System.Windows.Forms.TextBox txtSicilNo;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblMaas;
        private System.Windows.Forms.TextBox txtMaas;
        private System.Windows.Forms.Label lblSube;
        private System.Windows.Forms.ComboBox cmbSube;
        private System.Windows.Forms.Label lblGiris;
        private System.Windows.Forms.DateTimePicker dtpIseGiris;
        private System.Windows.Forms.GroupBox grpCalismaTipi;
        private System.Windows.Forms.RadioButton rdbAracli;
        private System.Windows.Forms.RadioButton rdbYaya;
        private System.Windows.Forms.Panel pnlAracSecim;
        private System.Windows.Forms.Label lblArac;
        private System.Windows.Forms.ComboBox cmbArac;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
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
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblSubeFiltre = new System.Windows.Forms.Label();
            this.cmbSubeFiltre = new System.Windows.Forms.ComboBox();
            this.lblSirala = new System.Windows.Forms.Label();
            this.cmbSirala = new System.Windows.Forms.ComboBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.btnIlk = new System.Windows.Forms.Button();
            this.btnOnceki = new System.Windows.Forms.Button();
            this.lblSayac = new System.Windows.Forms.Label();
            this.btnSonraki = new System.Windows.Forms.Button();
            this.btnSon = new System.Windows.Forms.Button();
            this.dgvKuryeler = new System.Windows.Forms.DataGridView();
            this.grpKuryeBilgi = new System.Windows.Forms.GroupBox();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.pnlAracSecim = new System.Windows.Forms.Panel();
            this.cmbArac = new System.Windows.Forms.ComboBox();
            this.lblArac = new System.Windows.Forms.Label();
            this.grpCalismaTipi = new System.Windows.Forms.GroupBox();
            this.rdbYaya = new System.Windows.Forms.RadioButton();
            this.rdbAracli = new System.Windows.Forms.RadioButton();
            this.dtpIseGiris = new System.Windows.Forms.DateTimePicker();
            this.lblGiris = new System.Windows.Forms.Label();
            this.cmbSube = new System.Windows.Forms.ComboBox();
            this.lblSube = new System.Windows.Forms.Label();
            this.txtMaas = new System.Windows.Forms.TextBox();
            this.lblMaas = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTel = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtSicilNo = new System.Windows.Forms.TextBox();
            this.lblSicil = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvKuryeler)).BeginInit();
            this.grpKuryeBilgi.SuspendLayout();
            this.pnlAracSecim.SuspendLayout();
            this.grpCalismaTipi.SuspendLayout();
            this.SuspendLayout();

            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(12, 16);
            this.lblAra.Name = "lblAra";
            this.lblAra.Text = "Sicil / Ad Ara:";

            this.txtAra.Location = new System.Drawing.Point(104, 13);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(150, 22);
            this.txtAra.TabIndex = 0;

            this.lblSubeFiltre.AutoSize = true;
            this.lblSubeFiltre.Location = new System.Drawing.Point(264, 16);
            this.lblSubeFiltre.Name = "lblSubeFiltre";
            this.lblSubeFiltre.Text = "Şube:";

            this.cmbSubeFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubeFiltre.Location = new System.Drawing.Point(308, 12);
            this.cmbSubeFiltre.Name = "cmbSubeFiltre";
            this.cmbSubeFiltre.Size = new System.Drawing.Size(175, 24);
            this.cmbSubeFiltre.TabIndex = 1;

            this.lblSirala.AutoSize = true;
            this.lblSirala.Location = new System.Drawing.Point(494, 16);
            this.lblSirala.Name = "lblSirala";
            this.lblSirala.Text = "Sırala:";

            this.cmbSirala.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSirala.Location = new System.Drawing.Point(542, 12);
            this.cmbSirala.Name = "cmbSirala";
            this.cmbSirala.Size = new System.Drawing.Size(160, 24);
            this.cmbSirala.TabIndex = 2;

            this.btnAra.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(712, 10);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(96, 28);
            this.btnAra.TabIndex = 3;
            this.btnAra.Text = "Ara / Listele";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);

            this.btnSifirla.Location = new System.Drawing.Point(814, 10);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(88, 28);
            this.btnSifirla.TabIndex = 4;
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = true;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.btnIlk.Location = new System.Drawing.Point(552, 44);
            this.btnIlk.Name = "btnIlk";
            this.btnIlk.Size = new System.Drawing.Size(64, 25);
            this.btnIlk.TabIndex = 5;
            this.btnIlk.Text = "|< İlk";
            this.btnIlk.UseVisualStyleBackColor = true;
            this.btnIlk.Click += new System.EventHandler(this.btnIlk_Click);

            this.btnOnceki.Location = new System.Drawing.Point(620, 44);
            this.btnOnceki.Name = "btnOnceki";
            this.btnOnceki.Size = new System.Drawing.Size(78, 25);
            this.btnOnceki.TabIndex = 6;
            this.btnOnceki.Text = "< Önceki";
            this.btnOnceki.UseVisualStyleBackColor = true;
            this.btnOnceki.Click += new System.EventHandler(this.btnOnceki_Click);

            this.lblSayac.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblSayac.Location = new System.Drawing.Point(700, 48);
            this.lblSayac.Name = "lblSayac";
            this.lblSayac.Size = new System.Drawing.Size(56, 18);
            this.lblSayac.Text = "0 / 0";
            this.lblSayac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnSonraki.Location = new System.Drawing.Point(758, 44);
            this.btnSonraki.Name = "btnSonraki";
            this.btnSonraki.Size = new System.Drawing.Size(78, 25);
            this.btnSonraki.TabIndex = 7;
            this.btnSonraki.Text = "Sonraki >";
            this.btnSonraki.UseVisualStyleBackColor = true;
            this.btnSonraki.Click += new System.EventHandler(this.btnSonraki_Click);

            this.btnSon.Location = new System.Drawing.Point(840, 44);
            this.btnSon.Name = "btnSon";
            this.btnSon.Size = new System.Drawing.Size(64, 25);
            this.btnSon.TabIndex = 8;
            this.btnSon.Text = "Son >|";
            this.btnSon.UseVisualStyleBackColor = true;
            this.btnSon.Click += new System.EventHandler(this.btnSon_Click);

            this.dgvKuryeler.AllowUserToAddRows = false;
            this.dgvKuryeler.AllowUserToDeleteRows = false;
            this.dgvKuryeler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKuryeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKuryeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKuryeler.Location = new System.Drawing.Point(12, 74);
            this.dgvKuryeler.MultiSelect = false;
            this.dgvKuryeler.Name = "dgvKuryeler";
            this.dgvKuryeler.ReadOnly = true;
            this.dgvKuryeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKuryeler.Size = new System.Drawing.Size(900, 260);
            this.dgvKuryeler.TabIndex = 9;
            this.dgvKuryeler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKuryeler_CellClick);

            this.grpKuryeBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpKuryeBilgi.Controls.Add(this.btnKapat);
            this.grpKuryeBilgi.Controls.Add(this.btnTemizle);
            this.grpKuryeBilgi.Controls.Add(this.btnSil);
            this.grpKuryeBilgi.Controls.Add(this.btnGuncelle);
            this.grpKuryeBilgi.Controls.Add(this.btnEkle);
            this.grpKuryeBilgi.Controls.Add(this.pnlAracSecim);
            this.grpKuryeBilgi.Controls.Add(this.grpCalismaTipi);
            this.grpKuryeBilgi.Controls.Add(this.dtpIseGiris);
            this.grpKuryeBilgi.Controls.Add(this.lblGiris);
            this.grpKuryeBilgi.Controls.Add(this.cmbSube);
            this.grpKuryeBilgi.Controls.Add(this.lblSube);
            this.grpKuryeBilgi.Controls.Add(this.txtMaas);
            this.grpKuryeBilgi.Controls.Add(this.lblMaas);
            this.grpKuryeBilgi.Controls.Add(this.txtTelefon);
            this.grpKuryeBilgi.Controls.Add(this.lblTel);
            this.grpKuryeBilgi.Controls.Add(this.txtSoyad);
            this.grpKuryeBilgi.Controls.Add(this.lblSoyad);
            this.grpKuryeBilgi.Controls.Add(this.txtAd);
            this.grpKuryeBilgi.Controls.Add(this.lblAd);
            this.grpKuryeBilgi.Controls.Add(this.txtSicilNo);
            this.grpKuryeBilgi.Controls.Add(this.lblSicil);
            this.grpKuryeBilgi.Location = new System.Drawing.Point(12, 342);
            this.grpKuryeBilgi.Name = "grpKuryeBilgi";
            this.grpKuryeBilgi.Size = new System.Drawing.Size(900, 198);
            this.grpKuryeBilgi.TabIndex = 10;
            this.grpKuryeBilgi.TabStop = false;
            this.grpKuryeBilgi.Text = "Kurye ve Araç Atama Bilgileri";

            this.lblSicil.AutoSize = true;
            this.lblSicil.Location = new System.Drawing.Point(12, 26);
            this.lblSicil.Name = "lblSicil";
            this.lblSicil.Text = "Sicil No:";

            this.txtSicilNo.Location = new System.Drawing.Point(12, 46);
            this.txtSicilNo.Name = "txtSicilNo";
            this.txtSicilNo.Size = new System.Drawing.Size(110, 22);
            this.txtSicilNo.TabIndex = 0;

            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(132, 26);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Ad:";

            this.txtAd.Location = new System.Drawing.Point(132, 46);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(120, 22);
            this.txtAd.TabIndex = 1;

            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(262, 26);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Text = "Soyad:";

            this.txtSoyad.Location = new System.Drawing.Point(262, 46);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(125, 22);
            this.txtSoyad.TabIndex = 2;

            this.lblTel.AutoSize = true;
            this.lblTel.Location = new System.Drawing.Point(398, 26);
            this.lblTel.Name = "lblTel";
            this.lblTel.Text = "Telefon:";

            this.txtTelefon.Location = new System.Drawing.Point(398, 46);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(125, 22);
            this.txtTelefon.TabIndex = 3;

            this.lblMaas.AutoSize = true;
            this.lblMaas.Location = new System.Drawing.Point(534, 26);
            this.lblMaas.Name = "lblMaas";
            this.lblMaas.Text = "Maaş (TL):";

            this.txtMaas.Location = new System.Drawing.Point(534, 46);
            this.txtMaas.Name = "txtMaas";
            this.txtMaas.Size = new System.Drawing.Size(95, 22);
            this.txtMaas.Text = "26000";
            this.txtMaas.TabIndex = 4;

            this.lblSube.AutoSize = true;
            this.lblSube.Location = new System.Drawing.Point(640, 26);
            this.lblSube.Name = "lblSube";
            this.lblSube.Text = "Bağlı Şube:";

            this.cmbSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSube.Location = new System.Drawing.Point(640, 46);
            this.cmbSube.Name = "cmbSube";
            this.cmbSube.Size = new System.Drawing.Size(244, 24);
            this.cmbSube.TabIndex = 5;

            this.lblGiris.AutoSize = true;
            this.lblGiris.Location = new System.Drawing.Point(12, 82);
            this.lblGiris.Name = "lblGiris";
            this.lblGiris.Text = "İşe Giriş:";

            this.dtpIseGiris.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpIseGiris.Location = new System.Drawing.Point(12, 102);
            this.dtpIseGiris.Name = "dtpIseGiris";
            this.dtpIseGiris.Size = new System.Drawing.Size(115, 22);
            this.dtpIseGiris.TabIndex = 6;

            this.grpCalismaTipi.Controls.Add(this.rdbYaya);
            this.grpCalismaTipi.Controls.Add(this.rdbAracli);
            this.grpCalismaTipi.Location = new System.Drawing.Point(140, 78);
            this.grpCalismaTipi.Name = "grpCalismaTipi";
            this.grpCalismaTipi.Size = new System.Drawing.Size(248, 56);
            this.grpCalismaTipi.TabIndex = 7;
            this.grpCalismaTipi.TabStop = false;
            this.grpCalismaTipi.Text = "Görev Türü";

            this.rdbAracli.AutoSize = true;
            this.rdbAracli.Checked = true;
            this.rdbAracli.Location = new System.Drawing.Point(12, 22);
            this.rdbAracli.Name = "rdbAracli";
            this.rdbAracli.TabIndex = 0;
            this.rdbAracli.TabStop = true;
            this.rdbAracli.Text = "Araçlı Kurye";
            this.rdbAracli.UseVisualStyleBackColor = true;
            this.rdbAracli.CheckedChanged += new System.EventHandler(this.rdbCalismaTipi_CheckedChanged);

            this.rdbYaya.AutoSize = true;
            this.rdbYaya.Location = new System.Drawing.Point(130, 22);
            this.rdbYaya.Name = "rdbYaya";
            this.rdbYaya.TabIndex = 1;
            this.rdbYaya.Text = "Yaya Kurye";
            this.rdbYaya.UseVisualStyleBackColor = true;
            this.rdbYaya.CheckedChanged += new System.EventHandler(this.rdbCalismaTipi_CheckedChanged);

            this.pnlAracSecim.Controls.Add(this.cmbArac);
            this.pnlAracSecim.Controls.Add(this.lblArac);
            this.pnlAracSecim.Location = new System.Drawing.Point(400, 78);
            this.pnlAracSecim.Name = "pnlAracSecim";
            this.pnlAracSecim.Size = new System.Drawing.Size(484, 56);
            this.pnlAracSecim.TabIndex = 8;

            this.lblArac.AutoSize = true;
            this.lblArac.Location = new System.Drawing.Point(4, 4);
            this.lblArac.Name = "lblArac";
            this.lblArac.Text = "Zimmetli Araç (Plaka ve Tip):";

            this.cmbArac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArac.Location = new System.Drawing.Point(4, 24);
            this.cmbArac.Name = "cmbArac";
            this.cmbArac.Size = new System.Drawing.Size(470, 24);
            this.cmbArac.TabIndex = 0;

            this.btnEkle.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(12, 150);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(120, 32);
            this.btnEkle.TabIndex = 9;
            this.btnEkle.Text = "Kurye Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(142, 150);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(120, 32);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.BackColor = System.Drawing.Color.IndianRed;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(272, 150);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 32);
            this.btnSil.TabIndex = 11;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.Location = new System.Drawing.Point(392, 150);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(140, 32);
            this.btnTemizle.TabIndex = 12;
            this.btnTemizle.Text = "Yeni Kayıt / Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(744, 150);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(140, 32);
            this.btnKapat.TabIndex = 13;
            this.btnKapat.Text = "Ana Menüye Dön";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 552);
            this.Controls.Add(this.grpKuryeBilgi);
            this.Controls.Add(this.dgvKuryeler);
            this.Controls.Add(this.btnSon);
            this.Controls.Add(this.btnSonraki);
            this.Controls.Add(this.lblSayac);
            this.Controls.Add(this.btnOnceki);
            this.Controls.Add(this.btnIlk);
            this.Controls.Add(this.btnSifirla);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.cmbSirala);
            this.Controls.Add(this.lblSirala);
            this.Controls.Add(this.cmbSubeFiltre);
            this.Controls.Add(this.lblSubeFiltre);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAra);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.Name = "KuryeAracForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kurye ve Araç Yönetimi";
            this.Load += new System.EventHandler(this.KuryeAracForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvKuryeler)).EndInit();
            this.grpKuryeBilgi.ResumeLayout(false);
            this.grpKuryeBilgi.PerformLayout();
            this.pnlAracSecim.ResumeLayout(false);
            this.pnlAracSecim.PerformLayout();
            this.grpCalismaTipi.ResumeLayout(false);
            this.grpCalismaTipi.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
