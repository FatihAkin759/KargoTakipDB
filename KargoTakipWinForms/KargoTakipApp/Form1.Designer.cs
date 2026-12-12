namespace KargoTakipApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuAnaSayfa;
        private System.Windows.Forms.ToolStripMenuItem mnuHareketler;
        private System.Windows.Forms.ToolStripMenuItem mnuMusteriler;
        private System.Windows.Forms.ToolStripMenuItem mnuIstatistikler;
        private System.Windows.Forms.ToolStripMenuItem mnuModuller;
        private System.Windows.Forms.ToolStripMenuItem mnuKuryeArac;
        private System.Windows.Forms.ToolStripMenuItem mnuUcretHesapla;
        private System.Windows.Forms.ToolStripMenuItem mnuListViewRapor;
        private System.Windows.Forms.ToolStripMenuItem mnuHakkinda;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabKargolar;
        private System.Windows.Forms.TabPage tabHareketler;
        private System.Windows.Forms.TabPage tabListeler;
        private System.Windows.Forms.TabPage tabSorgular;
        private System.Windows.Forms.TabPage tabIstatistikler;

        // Tab 1: Kargo İşlemleri
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbAramaTuru;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbDurumAra;
        private System.Windows.Forms.Label lblTipAra;
        private System.Windows.Forms.ComboBox cmbTipAra;
        private System.Windows.Forms.Label lblSirala;
        private System.Windows.Forms.ComboBox cmbSirala;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.CheckBox chkKgAralik;
        private System.Windows.Forms.TextBox txtMinKg;
        private System.Windows.Forms.Label lblKgTire;
        private System.Windows.Forms.TextBox txtMaxKg;
        private System.Windows.Forms.CheckBox chkTarihAralik;
        private System.Windows.Forms.DateTimePicker dtpBasTarih;
        private System.Windows.Forms.Label lblTarihTire;
        private System.Windows.Forms.DateTimePicker dtpBitTarih;
        private System.Windows.Forms.Button btnIlkKayit;
        private System.Windows.Forms.Button btnOncekiKayit;
        private System.Windows.Forms.Label lblKayitSayac;
        private System.Windows.Forms.Button btnSonrakiKayit;
        private System.Windows.Forms.Button btnSonKayit;
        private System.Windows.Forms.DataGridView dgvKargolar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnUcretHesaplaForm;
        private System.Windows.Forms.Button btnKuryeFormAc;
        private System.Windows.Forms.Button btnRaporFormAc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTakipNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbGonderici;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbAlici;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbCikisSube;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbVarisSube;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbGonderiTipi;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtAgirlik;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtDesi;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtMesafe;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpTahminiTeslim;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;

        // Tab 2: Kargo Hareketleri
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cmbHareketKargo;
        private System.Windows.Forms.Button btnHareketGetir;
        private System.Windows.Forms.Label lblHareketTakipAra;
        private System.Windows.Forms.TextBox txtHareketTakipAra;
        private System.Windows.Forms.Button btnHareketTakipAra;
        private System.Windows.Forms.Panel pnlHareketOzet;
        private System.Windows.Forms.Label lblHareketOzet;
        private System.Windows.Forms.DataGridView dgvHareketler;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cmbHareketSube;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cmbHareketKurye;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox cmbHareketDurum;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtHareketAciklama;
        private System.Windows.Forms.CheckBox chkDurumGuncelle;
        private System.Windows.Forms.Button btnHareketEkle;

        // Tab 3: Müşteri ve Şubeler
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox cmbTabloSec;
        private System.Windows.Forms.Button btnTabloGetir;
        private System.Windows.Forms.DataGridView dgvTablo;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtMusAd;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtMusSoyad;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.ComboBox cmbMusTip;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtMusEposta;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtMusTel;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtMusIl;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtMusAdres;
        private System.Windows.Forms.Button btnMusEkle;
        private System.Windows.Forms.Button btnMusGuncelle;
        private System.Windows.Forms.Button btnMusTemizle;

        // Tab 4: Örnek Sorgular
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.ComboBox cmbSorguSec;
        private System.Windows.Forms.Button btnSorguCalistir;
        private System.Windows.Forms.TextBox txtSqlKod;
        private System.Windows.Forms.DataGridView dgvSorgu;

        // Tab 5: İstatistikler (Dashboard)
        private System.Windows.Forms.Label lblIstatistikBaslik;
        private System.Windows.Forms.Label lblSonGuncelleme;
        private System.Windows.Forms.Button btnIstatistikYenile;
        private System.Windows.Forms.TableLayoutPanel tlpKartlar;
        private System.Windows.Forms.Panel pnlKartToplamKargo;
        private System.Windows.Forms.Panel pnlSerit1;
        private System.Windows.Forms.Label lblKartToplamKargoBaslik;
        private System.Windows.Forms.Label lblKartToplamKargoDeger;
        private System.Windows.Forms.Label lblKartToplamKargoAlt;
        private System.Windows.Forms.Panel pnlKartYolda;
        private System.Windows.Forms.Panel pnlSerit2;
        private System.Windows.Forms.Label lblKartYoldaBaslik;
        private System.Windows.Forms.Label lblKartYoldaDeger;
        private System.Windows.Forms.Label lblKartYoldaAlt;
        private System.Windows.Forms.Panel pnlKartTeslim;
        private System.Windows.Forms.Panel pnlSerit3;
        private System.Windows.Forms.Label lblKartTeslimBaslik;
        private System.Windows.Forms.Label lblKartTeslimDeger;
        private System.Windows.Forms.Label lblKartTeslimAlt;
        private System.Windows.Forms.Panel pnlKartMusteri;
        private System.Windows.Forms.Panel pnlSerit4;
        private System.Windows.Forms.Label lblKartMusteriBaslik;
        private System.Windows.Forms.Label lblKartMusteriDeger;
        private System.Windows.Forms.Label lblKartMusteriAlt;
        private System.Windows.Forms.Panel pnlKartCiro;
        private System.Windows.Forms.Panel pnlSerit5;
        private System.Windows.Forms.Label lblKartCiroBaslik;
        private System.Windows.Forms.Label lblKartCiroDeger;
        private System.Windows.Forms.Label lblKartCiroAlt;
        private System.Windows.Forms.TableLayoutPanel tlpRaporlar;
        private System.Windows.Forms.GroupBox grpIlRapor;
        private System.Windows.Forms.DataGridView dgvIlIstatistik;
        private System.Windows.Forms.GroupBox grpSubeRapor;
        private System.Windows.Forms.DataGridView dgvSubeIstatistik;

        // Alt Bilgi
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;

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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuAnaSayfa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHareketler = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMusteriler = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuIstatistikler = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuModuller = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKuryeArac = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUcretHesapla = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuListViewRapor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHakkinda = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabKargolar = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnRaporFormAc = new System.Windows.Forms.Button();
            this.btnKuryeFormAc = new System.Windows.Forms.Button();
            this.btnUcretHesaplaForm = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpTahminiTeslim = new System.Windows.Forms.DateTimePicker();
            this.label12 = new System.Windows.Forms.Label();
            this.txtMesafe = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtDesi = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtAgirlik = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbGonderiTipi = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbVarisSube = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbCikisSube = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbAlici = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbGonderici = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTakipNo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvKargolar = new System.Windows.Forms.DataGridView();
            this.btnSonKayit = new System.Windows.Forms.Button();
            this.btnSonrakiKayit = new System.Windows.Forms.Button();
            this.lblKayitSayac = new System.Windows.Forms.Label();
            this.btnOncekiKayit = new System.Windows.Forms.Button();
            this.btnIlkKayit = new System.Windows.Forms.Button();
            this.dtpBitTarih = new System.Windows.Forms.DateTimePicker();
            this.lblTarihTire = new System.Windows.Forms.Label();
            this.dtpBasTarih = new System.Windows.Forms.DateTimePicker();
            this.chkTarihAralik = new System.Windows.Forms.CheckBox();
            this.txtMaxKg = new System.Windows.Forms.TextBox();
            this.lblKgTire = new System.Windows.Forms.Label();
            this.txtMinKg = new System.Windows.Forms.TextBox();
            this.chkKgAralik = new System.Windows.Forms.CheckBox();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.cmbSirala = new System.Windows.Forms.ComboBox();
            this.lblSirala = new System.Windows.Forms.Label();
            this.cmbTipAra = new System.Windows.Forms.ComboBox();
            this.lblTipAra = new System.Windows.Forms.Label();
            this.cmbDurumAra = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.cmbAramaTuru = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabHareketler = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnHareketEkle = new System.Windows.Forms.Button();
            this.chkDurumGuncelle = new System.Windows.Forms.CheckBox();
            this.txtHareketAciklama = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbHareketDurum = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.cmbHareketKurye = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.cmbHareketSube = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.dgvHareketler = new System.Windows.Forms.DataGridView();
            this.btnHareketGetir = new System.Windows.Forms.Button();
            this.lblHareketTakipAra = new System.Windows.Forms.Label();
            this.txtHareketTakipAra = new System.Windows.Forms.TextBox();
            this.btnHareketTakipAra = new System.Windows.Forms.Button();
            this.pnlHareketOzet = new System.Windows.Forms.Panel();
            this.lblHareketOzet = new System.Windows.Forms.Label();
            this.cmbHareketKargo = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tabListeler = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnMusTemizle = new System.Windows.Forms.Button();
            this.btnMusGuncelle = new System.Windows.Forms.Button();
            this.btnMusEkle = new System.Windows.Forms.Button();
            this.txtMusAdres = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.txtMusIl = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtMusTel = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.txtMusEposta = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.cmbMusTip = new System.Windows.Forms.ComboBox();
            this.label22 = new System.Windows.Forms.Label();
            this.txtMusSoyad = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtMusAd = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.dgvTablo = new System.Windows.Forms.DataGridView();
            this.btnTabloGetir = new System.Windows.Forms.Button();
            this.cmbTabloSec = new System.Windows.Forms.ComboBox();
            this.label19 = new System.Windows.Forms.Label();
            this.tabSorgular = new System.Windows.Forms.TabPage();
            this.dgvSorgu = new System.Windows.Forms.DataGridView();
            this.txtSqlKod = new System.Windows.Forms.TextBox();
            this.btnSorguCalistir = new System.Windows.Forms.Button();
            this.cmbSorguSec = new System.Windows.Forms.ComboBox();
            this.label27 = new System.Windows.Forms.Label();
            this.tabIstatistikler = new System.Windows.Forms.TabPage();
            this.lblIstatistikBaslik = new System.Windows.Forms.Label();
            this.lblSonGuncelleme = new System.Windows.Forms.Label();
            this.btnIstatistikYenile = new System.Windows.Forms.Button();
            this.tlpKartlar = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKartToplamKargo = new System.Windows.Forms.Panel();
            this.pnlSerit1 = new System.Windows.Forms.Panel();
            this.lblKartToplamKargoBaslik = new System.Windows.Forms.Label();
            this.lblKartToplamKargoDeger = new System.Windows.Forms.Label();
            this.lblKartToplamKargoAlt = new System.Windows.Forms.Label();
            this.pnlKartYolda = new System.Windows.Forms.Panel();
            this.pnlSerit2 = new System.Windows.Forms.Panel();
            this.lblKartYoldaBaslik = new System.Windows.Forms.Label();
            this.lblKartYoldaDeger = new System.Windows.Forms.Label();
            this.lblKartYoldaAlt = new System.Windows.Forms.Label();
            this.pnlKartTeslim = new System.Windows.Forms.Panel();
            this.pnlSerit3 = new System.Windows.Forms.Panel();
            this.lblKartTeslimBaslik = new System.Windows.Forms.Label();
            this.lblKartTeslimDeger = new System.Windows.Forms.Label();
            this.lblKartTeslimAlt = new System.Windows.Forms.Label();
            this.pnlKartMusteri = new System.Windows.Forms.Panel();
            this.pnlSerit4 = new System.Windows.Forms.Panel();
            this.lblKartMusteriBaslik = new System.Windows.Forms.Label();
            this.lblKartMusteriDeger = new System.Windows.Forms.Label();
            this.lblKartMusteriAlt = new System.Windows.Forms.Label();
            this.pnlKartCiro = new System.Windows.Forms.Panel();
            this.pnlSerit5 = new System.Windows.Forms.Panel();
            this.lblKartCiroBaslik = new System.Windows.Forms.Label();
            this.lblKartCiroDeger = new System.Windows.Forms.Label();
            this.lblKartCiroAlt = new System.Windows.Forms.Label();
            this.tlpRaporlar = new System.Windows.Forms.TableLayoutPanel();
            this.grpIlRapor = new System.Windows.Forms.GroupBox();
            this.dgvIlIstatistik = new System.Windows.Forms.DataGridView();
            this.grpSubeRapor = new System.Windows.Forms.GroupBox();
            this.dgvSubeIstatistik = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();

            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabKargolar.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKargolar)).BeginInit();
            this.tabHareketler.SuspendLayout();
            this.pnlHareketOzet.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHareketler)).BeginInit();
            this.tabListeler.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablo)).BeginInit();
            this.tabSorgular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSorgu)).BeginInit();
            this.tabIstatistikler.SuspendLayout();
            this.tlpKartlar.SuspendLayout();
            this.pnlKartToplamKargo.SuspendLayout();
            this.pnlKartYolda.SuspendLayout();
            this.pnlKartTeslim.SuspendLayout();
            this.pnlKartMusteri.SuspendLayout();
            this.pnlKartCiro.SuspendLayout();
            this.tlpRaporlar.SuspendLayout();
            this.grpIlRapor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIlIstatistik)).BeginInit();
            this.grpSubeRapor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubeIstatistik)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(238, 242, 247);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAnaSayfa,
            this.mnuHareketler,
            this.mnuMusteriler,
            this.mnuIstatistikler,
            this.mnuModuller,
            this.mnuHakkinda});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1160, 25);
            this.menuStrip1.TabIndex = 2;

            this.mnuAnaSayfa.Name = "mnuAnaSayfa";
            this.mnuAnaSayfa.Text = "Ana Menü (Kargolar)";
            this.mnuAnaSayfa.Click += new System.EventHandler(this.mnuAnaSayfa_Click);

            this.mnuHareketler.Name = "mnuHareketler";
            this.mnuHareketler.Text = "Kargo Hareketleri";
            this.mnuHareketler.Click += new System.EventHandler(this.mnuHareketler_Click);

            this.mnuMusteriler.Name = "mnuMusteriler";
            this.mnuMusteriler.Text = "Müşteri ve Şubeler";
            this.mnuMusteriler.Click += new System.EventHandler(this.mnuMusteriler_Click);

            this.mnuIstatistikler.Name = "mnuIstatistikler";
            this.mnuIstatistikler.Text = "İstatistikler (Dashboard)";
            this.mnuIstatistikler.Click += new System.EventHandler(this.mnuIstatistikler_Click);

            this.mnuModuller.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKuryeArac,
            this.mnuUcretHesapla,
            this.mnuListViewRapor});
            this.mnuModuller.Name = "mnuModuller";
            this.mnuModuller.Text = "Ek Modüller (Formlar)";

            this.mnuKuryeArac.Name = "mnuKuryeArac";
            this.mnuKuryeArac.Text = "Kurye ve Araç Yönetimi...";
            this.mnuKuryeArac.Click += new System.EventHandler(this.mnuKuryeArac_Click);

            this.mnuUcretHesapla.Name = "mnuUcretHesapla";
            this.mnuUcretHesapla.Text = "Kargo Ücret ve Desi Hesaplayıcı...";
            this.mnuUcretHesapla.Click += new System.EventHandler(this.mnuUcretHesapla_Click);

            this.mnuListViewRapor.Name = "mnuListViewRapor";
            this.mnuListViewRapor.Text = "Gelişmiş ListView Raporu...";
            this.mnuListViewRapor.Click += new System.EventHandler(this.mnuListViewRapor_Click);

            this.mnuHakkinda.Name = "mnuHakkinda";
            this.mnuHakkinda.Text = "Proje Hakkında";
            this.mnuHakkinda.Click += new System.EventHandler(this.mnuHakkinda_Click);

            // tabControl1
            this.tabControl1.Controls.Add(this.tabKargolar);
            this.tabControl1.Controls.Add(this.tabHareketler);
            this.tabControl1.Controls.Add(this.tabListeler);
            this.tabControl1.Controls.Add(this.tabSorgular);
            this.tabControl1.Controls.Add(this.tabIstatistikler);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.tabControl1.Location = new System.Drawing.Point(0, 25);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1160, 673);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);

            // ==================== TAB 1: KARGO İŞLEMLERİ ====================
            this.tabKargolar.BackColor = System.Drawing.SystemColors.Control;
            this.tabKargolar.Controls.Add(this.groupBox1);
            this.tabKargolar.Controls.Add(this.dgvKargolar);
            this.tabKargolar.Controls.Add(this.btnSonKayit);
            this.tabKargolar.Controls.Add(this.btnSonrakiKayit);
            this.tabKargolar.Controls.Add(this.lblKayitSayac);
            this.tabKargolar.Controls.Add(this.btnOncekiKayit);
            this.tabKargolar.Controls.Add(this.btnIlkKayit);
            this.tabKargolar.Controls.Add(this.dtpBitTarih);
            this.tabKargolar.Controls.Add(this.lblTarihTire);
            this.tabKargolar.Controls.Add(this.dtpBasTarih);
            this.tabKargolar.Controls.Add(this.chkTarihAralik);
            this.tabKargolar.Controls.Add(this.txtMaxKg);
            this.tabKargolar.Controls.Add(this.lblKgTire);
            this.tabKargolar.Controls.Add(this.txtMinKg);
            this.tabKargolar.Controls.Add(this.chkKgAralik);
            this.tabKargolar.Controls.Add(this.btnYenile);
            this.tabKargolar.Controls.Add(this.btnAra);
            this.tabKargolar.Controls.Add(this.cmbSirala);
            this.tabKargolar.Controls.Add(this.lblSirala);
            this.tabKargolar.Controls.Add(this.cmbTipAra);
            this.tabKargolar.Controls.Add(this.lblTipAra);
            this.tabKargolar.Controls.Add(this.cmbDurumAra);
            this.tabKargolar.Controls.Add(this.label2);
            this.tabKargolar.Controls.Add(this.txtAra);
            this.tabKargolar.Controls.Add(this.cmbAramaTuru);
            this.tabKargolar.Controls.Add(this.label1);
            this.tabKargolar.Location = new System.Drawing.Point(4, 25);
            this.tabKargolar.Name = "tabKargolar";
            this.tabKargolar.Padding = new System.Windows.Forms.Padding(3);
            this.tabKargolar.Size = new System.Drawing.Size(1152, 644);
            this.tabKargolar.TabIndex = 0;
            this.tabKargolar.Text = "Kargo İşlemleri";

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 14);
            this.label1.Name = "label1";
            this.label1.Text = "Arama:";

            this.cmbAramaTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAramaTuru.Location = new System.Drawing.Point(64, 10);
            this.cmbAramaTuru.Name = "cmbAramaTuru";
            this.cmbAramaTuru.Size = new System.Drawing.Size(128, 24);
            this.cmbAramaTuru.TabIndex = 0;

            this.txtAra.Location = new System.Drawing.Point(198, 11);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(152, 22);
            this.txtAra.TabIndex = 1;

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(358, 14);
            this.label2.Name = "label2";
            this.label2.Text = "Durum:";

            this.cmbDurumAra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurumAra.Location = new System.Drawing.Point(410, 10);
            this.cmbDurumAra.Name = "cmbDurumAra";
            this.cmbDurumAra.Size = new System.Drawing.Size(112, 24);
            this.cmbDurumAra.TabIndex = 2;

            this.lblTipAra.AutoSize = true;
            this.lblTipAra.Location = new System.Drawing.Point(530, 14);
            this.lblTipAra.Name = "lblTipAra";
            this.lblTipAra.Text = "Tip:";

            this.cmbTipAra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipAra.Location = new System.Drawing.Point(562, 10);
            this.cmbTipAra.Name = "cmbTipAra";
            this.cmbTipAra.Size = new System.Drawing.Size(106, 24);
            this.cmbTipAra.TabIndex = 3;

            this.lblSirala.AutoSize = true;
            this.lblSirala.Location = new System.Drawing.Point(676, 14);
            this.lblSirala.Name = "lblSirala";
            this.lblSirala.Text = "Sırala:";

            this.cmbSirala.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSirala.Location = new System.Drawing.Point(722, 10);
            this.cmbSirala.Name = "cmbSirala";
            this.cmbSirala.Size = new System.Drawing.Size(166, 24);
            this.cmbSirala.TabIndex = 4;

            this.btnAra.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAra.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(896, 8);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(118, 27);
            this.btnAra.TabIndex = 5;
            this.btnAra.Text = "Ara / Filtrele";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);

            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.Location = new System.Drawing.Point(1022, 8);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(118, 27);
            this.btnYenile.TabIndex = 6;
            this.btnYenile.Text = "Tümünü Göster";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.chkKgAralik.AutoSize = true;
            this.chkKgAralik.Location = new System.Drawing.Point(12, 44);
            this.chkKgAralik.Name = "chkKgAralik";
            this.chkKgAralik.Text = "Kg Aralığı:";
            this.chkKgAralik.TabIndex = 7;

            this.txtMinKg.Location = new System.Drawing.Point(102, 41);
            this.txtMinKg.Name = "txtMinKg";
            this.txtMinKg.Size = new System.Drawing.Size(44, 22);
            this.txtMinKg.Text = "0";
            this.txtMinKg.TabIndex = 8;

            this.lblKgTire.AutoSize = true;
            this.lblKgTire.Location = new System.Drawing.Point(150, 44);
            this.lblKgTire.Name = "lblKgTire";
            this.lblKgTire.Text = "-";

            this.txtMaxKg.Location = new System.Drawing.Point(162, 41);
            this.txtMaxKg.Name = "txtMaxKg";
            this.txtMaxKg.Size = new System.Drawing.Size(48, 22);
            this.txtMaxKg.Text = "50";
            this.txtMaxKg.TabIndex = 9;

            this.chkTarihAralik.AutoSize = true;
            this.chkTarihAralik.Location = new System.Drawing.Point(224, 44);
            this.chkTarihAralik.Name = "chkTarihAralik";
            this.chkTarihAralik.Text = "Gönderim Tarihi:";
            this.chkTarihAralik.TabIndex = 10;

            this.dtpBasTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBasTarih.Location = new System.Drawing.Point(348, 41);
            this.dtpBasTarih.Name = "dtpBasTarih";
            this.dtpBasTarih.Size = new System.Drawing.Size(102, 22);
            this.dtpBasTarih.TabIndex = 11;

            this.lblTarihTire.AutoSize = true;
            this.lblTarihTire.Location = new System.Drawing.Point(454, 44);
            this.lblTarihTire.Name = "lblTarihTire";
            this.lblTarihTire.Text = "-";

            this.dtpBitTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitTarih.Location = new System.Drawing.Point(466, 41);
            this.dtpBitTarih.Name = "dtpBitTarih";
            this.dtpBitTarih.Size = new System.Drawing.Size(102, 22);
            this.dtpBitTarih.TabIndex = 12;

            this.btnIlkKayit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIlkKayit.Location = new System.Drawing.Point(710, 39);
            this.btnIlkKayit.Name = "btnIlkKayit";
            this.btnIlkKayit.Size = new System.Drawing.Size(74, 26);
            this.btnIlkKayit.TabIndex = 13;
            this.btnIlkKayit.Text = "|< İlk";
            this.btnIlkKayit.UseVisualStyleBackColor = true;
            this.btnIlkKayit.Click += new System.EventHandler(this.btnIlkKayit_Click);

            this.btnOncekiKayit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOncekiKayit.Location = new System.Drawing.Point(788, 39);
            this.btnOncekiKayit.Name = "btnOncekiKayit";
            this.btnOncekiKayit.Size = new System.Drawing.Size(90, 26);
            this.btnOncekiKayit.TabIndex = 14;
            this.btnOncekiKayit.Text = "< Önceki";
            this.btnOncekiKayit.UseVisualStyleBackColor = true;
            this.btnOncekiKayit.Click += new System.EventHandler(this.btnOncekiKayit_Click);

            this.lblKayitSayac.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayac.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblKayitSayac.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblKayitSayac.Location = new System.Drawing.Point(882, 43);
            this.lblKayitSayac.Name = "lblKayitSayac";
            this.lblKayitSayac.Size = new System.Drawing.Size(80, 18);
            this.lblKayitSayac.Text = "0 / 0";
            this.lblKayitSayac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnSonrakiKayit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSonrakiKayit.Location = new System.Drawing.Point(966, 39);
            this.btnSonrakiKayit.Name = "btnSonrakiKayit";
            this.btnSonrakiKayit.Size = new System.Drawing.Size(94, 26);
            this.btnSonrakiKayit.TabIndex = 15;
            this.btnSonrakiKayit.Text = "Sonraki >";
            this.btnSonrakiKayit.UseVisualStyleBackColor = true;
            this.btnSonrakiKayit.Click += new System.EventHandler(this.btnSonrakiKayit_Click);

            this.btnSonKayit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSonKayit.Location = new System.Drawing.Point(1064, 39);
            this.btnSonKayit.Name = "btnSonKayit";
            this.btnSonKayit.Size = new System.Drawing.Size(76, 26);
            this.btnSonKayit.TabIndex = 16;
            this.btnSonKayit.Text = "Son >|";
            this.btnSonKayit.UseVisualStyleBackColor = true;
            this.btnSonKayit.Click += new System.EventHandler(this.btnSonKayit_Click);

            this.dgvKargolar.AllowUserToAddRows = false;
            this.dgvKargolar.AllowUserToDeleteRows = false;
            this.dgvKargolar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKargolar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKargolar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKargolar.Location = new System.Drawing.Point(12, 72);
            this.dgvKargolar.MultiSelect = false;
            this.dgvKargolar.Name = "dgvKargolar";
            this.dgvKargolar.ReadOnly = true;
            this.dgvKargolar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKargolar.Size = new System.Drawing.Size(1128, 365);
            this.dgvKargolar.TabIndex = 17;
            this.dgvKargolar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKargolar_CellClick);

            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.btnRaporFormAc);
            this.groupBox1.Controls.Add(this.btnKuryeFormAc);
            this.groupBox1.Controls.Add(this.btnUcretHesaplaForm);
            this.groupBox1.Controls.Add(this.btnTemizle);
            this.groupBox1.Controls.Add(this.btnSil);
            this.groupBox1.Controls.Add(this.btnGuncelle);
            this.groupBox1.Controls.Add(this.btnEkle);
            this.groupBox1.Controls.Add(this.cmbDurum);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.dtpTahminiTeslim);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txtMesafe);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtDesi);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txtAgirlik);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.cmbGonderiTipi);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.cmbVarisSube);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cmbCikisSube);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.cmbAlici);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cmbGonderici);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtTakipNo);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(12, 443);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1128, 192);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kargo Bilgileri";

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 26);
            this.label3.Name = "label3";
            this.label3.Text = "Takip No (Oto):";

            this.txtTakipNo.Location = new System.Drawing.Point(12, 46);
            this.txtTakipNo.Name = "txtTakipNo";
            this.txtTakipNo.Size = new System.Drawing.Size(120, 22);
            this.txtTakipNo.TabIndex = 0;

            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(144, 26);
            this.label4.Name = "label4";
            this.label4.Text = "Gönderici:";

            this.cmbGonderici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGonderici.Location = new System.Drawing.Point(144, 46);
            this.cmbGonderici.Name = "cmbGonderici";
            this.cmbGonderici.Size = new System.Drawing.Size(185, 24);
            this.cmbGonderici.TabIndex = 1;

            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(340, 26);
            this.label5.Name = "label5";
            this.label5.Text = "Alıcı:";

            this.cmbAlici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlici.Location = new System.Drawing.Point(340, 46);
            this.cmbAlici.Name = "cmbAlici";
            this.cmbAlici.Size = new System.Drawing.Size(185, 24);
            this.cmbAlici.TabIndex = 2;

            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(536, 26);
            this.label6.Name = "label6";
            this.label6.Text = "Çıkış Şubesi:";

            this.cmbCikisSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCikisSube.Location = new System.Drawing.Point(536, 46);
            this.cmbCikisSube.Name = "cmbCikisSube";
            this.cmbCikisSube.Size = new System.Drawing.Size(185, 24);
            this.cmbCikisSube.TabIndex = 3;

            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(732, 26);
            this.label7.Name = "label7";
            this.label7.Text = "Varış Şubesi:";

            this.cmbVarisSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVarisSube.Location = new System.Drawing.Point(732, 46);
            this.cmbVarisSube.Name = "cmbVarisSube";
            this.cmbVarisSube.Size = new System.Drawing.Size(185, 24);
            this.cmbVarisSube.TabIndex = 4;

            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(928, 26);
            this.label8.Name = "label8";
            this.label8.Text = "Gönderi Tipi:";

            this.cmbGonderiTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGonderiTipi.Location = new System.Drawing.Point(928, 46);
            this.cmbGonderiTipi.Name = "cmbGonderiTipi";
            this.cmbGonderiTipi.Size = new System.Drawing.Size(112, 24);
            this.cmbGonderiTipi.TabIndex = 5;

            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 84);
            this.label9.Name = "label9";
            this.label9.Text = "Ağırlık (kg):";

            this.txtAgirlik.Location = new System.Drawing.Point(12, 104);
            this.txtAgirlik.Name = "txtAgirlik";
            this.txtAgirlik.Size = new System.Drawing.Size(95, 22);
            this.txtAgirlik.TabIndex = 6;
            this.txtAgirlik.Text = "5";

            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(120, 84);
            this.label10.Name = "label10";
            this.label10.Text = "Desi:";

            this.txtDesi.Location = new System.Drawing.Point(120, 104);
            this.txtDesi.Name = "txtDesi";
            this.txtDesi.Size = new System.Drawing.Size(95, 22);
            this.txtDesi.TabIndex = 7;
            this.txtDesi.Text = "8";

            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(228, 84);
            this.label11.Name = "label11";
            this.label11.Text = "Mesafe (km):";

            this.txtMesafe.Location = new System.Drawing.Point(228, 104);
            this.txtMesafe.Name = "txtMesafe";
            this.txtMesafe.Size = new System.Drawing.Size(95, 22);
            this.txtMesafe.TabIndex = 8;
            this.txtMesafe.Text = "350";

            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(336, 84);
            this.label12.Name = "label12";
            this.label12.Text = "Tahmini Teslim:";

            this.dtpTahminiTeslim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTahminiTeslim.Location = new System.Drawing.Point(336, 104);
            this.dtpTahminiTeslim.Name = "dtpTahminiTeslim";
            this.dtpTahminiTeslim.Size = new System.Drawing.Size(135, 22);
            this.dtpTahminiTeslim.TabIndex = 9;

            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(484, 84);
            this.label13.Name = "label13";
            this.label13.Text = "Durum:";

            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(484, 104);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(150, 24);
            this.cmbDurum.TabIndex = 10;

            this.btnEkle.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(12, 144);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(120, 32);
            this.btnEkle.TabIndex = 11;
            this.btnEkle.Text = "Kargo Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(142, 144);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(120, 32);
            this.btnGuncelle.TabIndex = 12;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.BackColor = System.Drawing.Color.IndianRed;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(272, 144);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 32);
            this.btnSil.TabIndex = 13;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.Location = new System.Drawing.Point(392, 144);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(148, 32);
            this.btnTemizle.TabIndex = 14;
            this.btnTemizle.Text = "Yeni Kayıt / Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.btnUcretHesaplaForm.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnUcretHesaplaForm.ForeColor = System.Drawing.Color.White;
            this.btnUcretHesaplaForm.Location = new System.Drawing.Point(552, 144);
            this.btnUcretHesaplaForm.Name = "btnUcretHesaplaForm";
            this.btnUcretHesaplaForm.Size = new System.Drawing.Size(176, 32);
            this.btnUcretHesaplaForm.TabIndex = 15;
            this.btnUcretHesaplaForm.Text = "Ücret ve Desi Hesapla";
            this.btnUcretHesaplaForm.UseVisualStyleBackColor = false;
            this.btnUcretHesaplaForm.Click += new System.EventHandler(this.mnuUcretHesapla_Click);

            this.btnKuryeFormAc.Location = new System.Drawing.Point(738, 144);
            this.btnKuryeFormAc.Name = "btnKuryeFormAc";
            this.btnKuryeFormAc.Size = new System.Drawing.Size(180, 32);
            this.btnKuryeFormAc.TabIndex = 16;
            this.btnKuryeFormAc.Text = "Kurye ve Araç Yönetimi";
            this.btnKuryeFormAc.UseVisualStyleBackColor = true;
            this.btnKuryeFormAc.Click += new System.EventHandler(this.mnuKuryeArac_Click);

            this.btnRaporFormAc.Location = new System.Drawing.Point(928, 144);
            this.btnRaporFormAc.Name = "btnRaporFormAc";
            this.btnRaporFormAc.Size = new System.Drawing.Size(186, 32);
            this.btnRaporFormAc.TabIndex = 17;
            this.btnRaporFormAc.Text = "Gelişmiş ListView Raporu";
            this.btnRaporFormAc.UseVisualStyleBackColor = true;
            this.btnRaporFormAc.Click += new System.EventHandler(this.mnuListViewRapor_Click);

            // ==================== TAB 2: KARGO HAREKETLERİ ====================
            this.tabHareketler.BackColor = System.Drawing.SystemColors.Control;
            this.tabHareketler.Controls.Add(this.groupBox2);
            this.tabHareketler.Controls.Add(this.dgvHareketler);
            this.tabHareketler.Controls.Add(this.pnlHareketOzet);
            this.tabHareketler.Controls.Add(this.btnHareketTakipAra);
            this.tabHareketler.Controls.Add(this.txtHareketTakipAra);
            this.tabHareketler.Controls.Add(this.lblHareketTakipAra);
            this.tabHareketler.Controls.Add(this.btnHareketGetir);
            this.tabHareketler.Controls.Add(this.cmbHareketKargo);
            this.tabHareketler.Controls.Add(this.label14);
            this.tabHareketler.Location = new System.Drawing.Point(4, 25);
            this.tabHareketler.Name = "tabHareketler";
            this.tabHareketler.Padding = new System.Windows.Forms.Padding(3);
            this.tabHareketler.Size = new System.Drawing.Size(1152, 644);
            this.tabHareketler.TabIndex = 1;
            this.tabHareketler.Text = "Kargo Hareketleri";

            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(12, 16);
            this.label14.Name = "label14";
            this.label14.Text = "Kargo Seçin:";

            this.cmbHareketKargo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHareketKargo.Location = new System.Drawing.Point(102, 13);
            this.cmbHareketKargo.Name = "cmbHareketKargo";
            this.cmbHareketKargo.Size = new System.Drawing.Size(340, 24);
            this.cmbHareketKargo.TabIndex = 0;
            this.cmbHareketKargo.SelectedIndexChanged += new System.EventHandler(this.cmbHareketKargo_SelectedIndexChanged);

            this.btnHareketGetir.Location = new System.Drawing.Point(450, 11);
            this.btnHareketGetir.Name = "btnHareketGetir";
            this.btnHareketGetir.Size = new System.Drawing.Size(128, 27);
            this.btnHareketGetir.TabIndex = 1;
            this.btnHareketGetir.Text = "Hareketleri Listele";
            this.btnHareketGetir.UseVisualStyleBackColor = true;
            this.btnHareketGetir.Click += new System.EventHandler(this.btnHareketGetir_Click);

            this.lblHareketTakipAra.AutoSize = true;
            this.lblHareketTakipAra.Location = new System.Drawing.Point(592, 16);
            this.lblHareketTakipAra.Name = "lblHareketTakipAra";
            this.lblHareketTakipAra.Text = "Takip No / ID:";

            this.txtHareketTakipAra.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHareketTakipAra.Location = new System.Drawing.Point(688, 13);
            this.txtHareketTakipAra.Name = "txtHareketTakipAra";
            this.txtHareketTakipAra.Size = new System.Drawing.Size(282, 22);
            this.txtHareketTakipAra.TabIndex = 2;
            this.txtHareketTakipAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtHareketTakipAra_KeyDown);

            this.btnHareketTakipAra.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHareketTakipAra.BackColor = System.Drawing.Color.SteelBlue;
            this.btnHareketTakipAra.ForeColor = System.Drawing.Color.White;
            this.btnHareketTakipAra.Location = new System.Drawing.Point(978, 11);
            this.btnHareketTakipAra.Name = "btnHareketTakipAra";
            this.btnHareketTakipAra.Size = new System.Drawing.Size(162, 27);
            this.btnHareketTakipAra.TabIndex = 3;
            this.btnHareketTakipAra.Text = "Takip No ile Ara";
            this.btnHareketTakipAra.UseVisualStyleBackColor = false;
            this.btnHareketTakipAra.Click += new System.EventHandler(this.btnHareketTakipAra_Click);

            this.pnlHareketOzet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHareketOzet.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlHareketOzet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHareketOzet.Controls.Add(this.lblHareketOzet);
            this.pnlHareketOzet.Location = new System.Drawing.Point(12, 44);
            this.pnlHareketOzet.Name = "pnlHareketOzet";
            this.pnlHareketOzet.Size = new System.Drawing.Size(1128, 28);
            this.pnlHareketOzet.TabIndex = 4;

            this.lblHareketOzet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHareketOzet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblHareketOzet.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblHareketOzet.Location = new System.Drawing.Point(0, 0);
            this.lblHareketOzet.Name = "lblHareketOzet";
            this.lblHareketOzet.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHareketOzet.Size = new System.Drawing.Size(1126, 26);
            this.lblHareketOzet.TabIndex = 0;
            this.lblHareketOzet.Text = "Kargo seçin veya takip numarası / Kargo ID (ör. KRG-2026-00012 veya 12) ile arayın.";
            this.lblHareketOzet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dgvHareketler.AllowUserToAddRows = false;
            this.dgvHareketler.AllowUserToDeleteRows = false;
            this.dgvHareketler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHareketler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHareketler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHareketler.Location = new System.Drawing.Point(12, 78);
            this.dgvHareketler.Name = "dgvHareketler";
            this.dgvHareketler.ReadOnly = true;
            this.dgvHareketler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHareketler.Size = new System.Drawing.Size(1128, 407);
            this.dgvHareketler.TabIndex = 5;

            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.btnHareketEkle);
            this.groupBox2.Controls.Add(this.chkDurumGuncelle);
            this.groupBox2.Controls.Add(this.txtHareketAciklama);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.cmbHareketDurum);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.cmbHareketKurye);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.cmbHareketSube);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Location = new System.Drawing.Point(12, 492);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1128, 142);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Yeni Hareket Ekle";

            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(12, 26);
            this.label15.Name = "label15";
            this.label15.Text = "Şube:";

            this.cmbHareketSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHareketSube.Location = new System.Drawing.Point(12, 46);
            this.cmbHareketSube.Name = "cmbHareketSube";
            this.cmbHareketSube.Size = new System.Drawing.Size(220, 24);
            this.cmbHareketSube.TabIndex = 0;

            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(244, 26);
            this.label16.Name = "label16";
            this.label16.Text = "Kurye:";

            this.cmbHareketKurye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHareketKurye.Location = new System.Drawing.Point(244, 46);
            this.cmbHareketKurye.Name = "cmbHareketKurye";
            this.cmbHareketKurye.Size = new System.Drawing.Size(220, 24);
            this.cmbHareketKurye.TabIndex = 1;

            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(476, 26);
            this.label17.Name = "label17";
            this.label17.Text = "Durum:";

            this.cmbHareketDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHareketDurum.Location = new System.Drawing.Point(476, 46);
            this.cmbHareketDurum.Name = "cmbHareketDurum";
            this.cmbHareketDurum.Size = new System.Drawing.Size(155, 24);
            this.cmbHareketDurum.TabIndex = 2;

            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(644, 26);
            this.label18.Name = "label18";
            this.label18.Text = "Açıklama:";

            this.txtHareketAciklama.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHareketAciklama.Location = new System.Drawing.Point(644, 46);
            this.txtHareketAciklama.Name = "txtHareketAciklama";
            this.txtHareketAciklama.Size = new System.Drawing.Size(468, 22);
            this.txtHareketAciklama.TabIndex = 3;

            this.chkDurumGuncelle.AutoSize = true;
            this.chkDurumGuncelle.Checked = true;
            this.chkDurumGuncelle.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDurumGuncelle.Location = new System.Drawing.Point(12, 92);
            this.chkDurumGuncelle.Name = "chkDurumGuncelle";
            this.chkDurumGuncelle.Text = "Kargonun ana tablodaki güncel durumunu da değiştir";
            this.chkDurumGuncelle.TabIndex = 4;

            this.btnHareketEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHareketEkle.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnHareketEkle.ForeColor = System.Drawing.Color.White;
            this.btnHareketEkle.Location = new System.Drawing.Point(962, 86);
            this.btnHareketEkle.Name = "btnHareketEkle";
            this.btnHareketEkle.Size = new System.Drawing.Size(150, 34);
            this.btnHareketEkle.TabIndex = 5;
            this.btnHareketEkle.Text = "Hareket Ekle";
            this.btnHareketEkle.UseVisualStyleBackColor = false;
            this.btnHareketEkle.Click += new System.EventHandler(this.btnHareketEkle_Click);

            // ==================== TAB 3: MÜŞTERİ VE ŞUBELER ====================
            this.tabListeler.BackColor = System.Drawing.SystemColors.Control;
            this.tabListeler.Controls.Add(this.groupBox3);
            this.tabListeler.Controls.Add(this.dgvTablo);
            this.tabListeler.Controls.Add(this.btnTabloGetir);
            this.tabListeler.Controls.Add(this.cmbTabloSec);
            this.tabListeler.Controls.Add(this.label19);
            this.tabListeler.Location = new System.Drawing.Point(4, 25);
            this.tabListeler.Name = "tabListeler";
            this.tabListeler.Padding = new System.Windows.Forms.Padding(3);
            this.tabListeler.Size = new System.Drawing.Size(1152, 644);
            this.tabListeler.TabIndex = 2;
            this.tabListeler.Text = "Müşteri ve Şubeler";

            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(12, 16);
            this.label19.Name = "label19";
            this.label19.Text = "Tablo Seçin:";

            this.cmbTabloSec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTabloSec.Location = new System.Drawing.Point(108, 13);
            this.cmbTabloSec.Name = "cmbTabloSec";
            this.cmbTabloSec.Size = new System.Drawing.Size(210, 24);
            this.cmbTabloSec.TabIndex = 0;
            this.cmbTabloSec.SelectedIndexChanged += new System.EventHandler(this.cmbTabloSec_SelectedIndexChanged);

            this.btnTabloGetir.Location = new System.Drawing.Point(330, 11);
            this.btnTabloGetir.Name = "btnTabloGetir";
            this.btnTabloGetir.Size = new System.Drawing.Size(100, 27);
            this.btnTabloGetir.TabIndex = 1;
            this.btnTabloGetir.Text = "Listele";
            this.btnTabloGetir.UseVisualStyleBackColor = true;
            this.btnTabloGetir.Click += new System.EventHandler(this.btnTabloGetir_Click);

            this.dgvTablo.AllowUserToAddRows = false;
            this.dgvTablo.AllowUserToDeleteRows = false;
            this.dgvTablo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTablo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTablo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTablo.Location = new System.Drawing.Point(12, 46);
            this.dgvTablo.Name = "dgvTablo";
            this.dgvTablo.ReadOnly = true;
            this.dgvTablo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTablo.Size = new System.Drawing.Size(1128, 439);
            this.dgvTablo.TabIndex = 2;
            this.dgvTablo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTablo_CellClick);

            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.btnMusTemizle);
            this.groupBox3.Controls.Add(this.btnMusGuncelle);
            this.groupBox3.Controls.Add(this.btnMusEkle);
            this.groupBox3.Controls.Add(this.txtMusAdres);
            this.groupBox3.Controls.Add(this.label26);
            this.groupBox3.Controls.Add(this.txtMusIl);
            this.groupBox3.Controls.Add(this.label25);
            this.groupBox3.Controls.Add(this.txtMusTel);
            this.groupBox3.Controls.Add(this.label24);
            this.groupBox3.Controls.Add(this.txtMusEposta);
            this.groupBox3.Controls.Add(this.label23);
            this.groupBox3.Controls.Add(this.cmbMusTip);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Controls.Add(this.txtMusSoyad);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.txtMusAd);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Location = new System.Drawing.Point(12, 492);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1128, 142);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Müşteri Ekle / Güncelle";

            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(12, 24);
            this.label20.Name = "label20";
            this.label20.Text = "Ad:";

            this.txtMusAd.Location = new System.Drawing.Point(12, 44);
            this.txtMusAd.Name = "txtMusAd";
            this.txtMusAd.Size = new System.Drawing.Size(120, 22);
            this.txtMusAd.TabIndex = 0;

            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(142, 24);
            this.label21.Name = "label21";
            this.label21.Text = "Soyad:";

            this.txtMusSoyad.Location = new System.Drawing.Point(142, 44);
            this.txtMusSoyad.Name = "txtMusSoyad";
            this.txtMusSoyad.Size = new System.Drawing.Size(130, 22);
            this.txtMusSoyad.TabIndex = 1;

            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(282, 24);
            this.label22.Name = "label22";
            this.label22.Text = "Tip:";

            this.cmbMusTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusTip.Location = new System.Drawing.Point(282, 44);
            this.cmbMusTip.Name = "cmbMusTip";
            this.cmbMusTip.Size = new System.Drawing.Size(105, 24);
            this.cmbMusTip.TabIndex = 2;

            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(398, 24);
            this.label23.Name = "label23";
            this.label23.Text = "E-Posta:";

            this.txtMusEposta.Location = new System.Drawing.Point(398, 44);
            this.txtMusEposta.Name = "txtMusEposta";
            this.txtMusEposta.Size = new System.Drawing.Size(185, 22);
            this.txtMusEposta.TabIndex = 3;

            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(594, 24);
            this.label24.Name = "label24";
            this.label24.Text = "Telefon:";

            this.txtMusTel.Location = new System.Drawing.Point(594, 44);
            this.txtMusTel.Name = "txtMusTel";
            this.txtMusTel.Size = new System.Drawing.Size(115, 22);
            this.txtMusTel.TabIndex = 4;

            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(720, 24);
            this.label25.Name = "label25";
            this.label25.Text = "İl:";

            this.txtMusIl.Location = new System.Drawing.Point(720, 44);
            this.txtMusIl.Name = "txtMusIl";
            this.txtMusIl.Size = new System.Drawing.Size(100, 22);
            this.txtMusIl.TabIndex = 5;

            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(830, 24);
            this.label26.Name = "label26";
            this.label26.Text = "Adres:";

            this.txtMusAdres.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMusAdres.Location = new System.Drawing.Point(830, 44);
            this.txtMusAdres.Name = "txtMusAdres";
            this.txtMusAdres.Size = new System.Drawing.Size(284, 22);
            this.txtMusAdres.TabIndex = 6;

            this.btnMusEkle.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnMusEkle.ForeColor = System.Drawing.Color.White;
            this.btnMusEkle.Location = new System.Drawing.Point(12, 88);
            this.btnMusEkle.Name = "btnMusEkle";
            this.btnMusEkle.Size = new System.Drawing.Size(130, 32);
            this.btnMusEkle.TabIndex = 7;
            this.btnMusEkle.Text = "Müşteri Ekle";
            this.btnMusEkle.UseVisualStyleBackColor = false;
            this.btnMusEkle.Click += new System.EventHandler(this.btnMusEkle_Click);

            this.btnMusGuncelle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMusGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnMusGuncelle.Location = new System.Drawing.Point(152, 88);
            this.btnMusGuncelle.Name = "btnMusGuncelle";
            this.btnMusGuncelle.Size = new System.Drawing.Size(130, 32);
            this.btnMusGuncelle.TabIndex = 8;
            this.btnMusGuncelle.Text = "Güncelle";
            this.btnMusGuncelle.UseVisualStyleBackColor = false;
            this.btnMusGuncelle.Click += new System.EventHandler(this.btnMusGuncelle_Click);

            this.btnMusTemizle.Location = new System.Drawing.Point(292, 88);
            this.btnMusTemizle.Name = "btnMusTemizle";
            this.btnMusTemizle.Size = new System.Drawing.Size(110, 32);
            this.btnMusTemizle.TabIndex = 9;
            this.btnMusTemizle.Text = "Temizle";
            this.btnMusTemizle.UseVisualStyleBackColor = true;
            this.btnMusTemizle.Click += new System.EventHandler(this.btnMusTemizle_Click);

            // ==================== TAB 4: ÖDEV SORGULARI ====================
            this.tabSorgular.BackColor = System.Drawing.SystemColors.Control;
            this.tabSorgular.Controls.Add(this.dgvSorgu);
            this.tabSorgular.Controls.Add(this.txtSqlKod);
            this.tabSorgular.Controls.Add(this.btnSorguCalistir);
            this.tabSorgular.Controls.Add(this.cmbSorguSec);
            this.tabSorgular.Controls.Add(this.label27);
            this.tabSorgular.Location = new System.Drawing.Point(4, 25);
            this.tabSorgular.Name = "tabSorgular";
            this.tabSorgular.Padding = new System.Windows.Forms.Padding(3);
            this.tabSorgular.Size = new System.Drawing.Size(1152, 644);
            this.tabSorgular.TabIndex = 3;
            this.tabSorgular.Text = "Ödev Sorguları";

            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(12, 16);
            this.label27.Name = "label27";
            this.label27.Text = "Sorgu Seçin:";

            this.cmbSorguSec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSorguSec.Location = new System.Drawing.Point(108, 13);
            this.cmbSorguSec.Name = "cmbSorguSec";
            this.cmbSorguSec.Size = new System.Drawing.Size(580, 24);
            this.cmbSorguSec.TabIndex = 0;
            this.cmbSorguSec.SelectedIndexChanged += new System.EventHandler(this.cmbSorguSec_SelectedIndexChanged);

            this.btnSorguCalistir.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSorguCalistir.ForeColor = System.Drawing.Color.White;
            this.btnSorguCalistir.Location = new System.Drawing.Point(702, 11);
            this.btnSorguCalistir.Name = "btnSorguCalistir";
            this.btnSorguCalistir.Size = new System.Drawing.Size(140, 28);
            this.btnSorguCalistir.TabIndex = 1;
            this.btnSorguCalistir.Text = "Sorguyu Çalıştır";
            this.btnSorguCalistir.UseVisualStyleBackColor = false;
            this.btnSorguCalistir.Click += new System.EventHandler(this.btnSorguCalistir_Click);

            this.txtSqlKod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSqlKod.BackColor = System.Drawing.Color.White;
            this.txtSqlKod.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtSqlKod.Location = new System.Drawing.Point(12, 48);
            this.txtSqlKod.Multiline = true;
            this.txtSqlKod.Name = "txtSqlKod";
            this.txtSqlKod.ReadOnly = true;
            this.txtSqlKod.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSqlKod.Size = new System.Drawing.Size(1128, 95);
            this.txtSqlKod.TabIndex = 2;

            this.dgvSorgu.AllowUserToAddRows = false;
            this.dgvSorgu.AllowUserToDeleteRows = false;
            this.dgvSorgu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSorgu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSorgu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSorgu.Location = new System.Drawing.Point(12, 152);
            this.dgvSorgu.Name = "dgvSorgu";
            this.dgvSorgu.ReadOnly = true;
            this.dgvSorgu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSorgu.Size = new System.Drawing.Size(1128, 482);
            this.dgvSorgu.TabIndex = 3;

            // ==================== TAB 5: İSTATİSTİKLER (DASHBOARD) ====================
            this.tabIstatistikler.BackColor = System.Drawing.SystemColors.Control;
            this.tabIstatistikler.Controls.Add(this.tlpRaporlar);
            this.tabIstatistikler.Controls.Add(this.tlpKartlar);
            this.tabIstatistikler.Controls.Add(this.btnIstatistikYenile);
            this.tabIstatistikler.Controls.Add(this.lblSonGuncelleme);
            this.tabIstatistikler.Controls.Add(this.lblIstatistikBaslik);
            this.tabIstatistikler.Location = new System.Drawing.Point(4, 25);
            this.tabIstatistikler.Name = "tabIstatistikler";
            this.tabIstatistikler.Padding = new System.Windows.Forms.Padding(3);
            this.tabIstatistikler.Size = new System.Drawing.Size(1152, 644);
            this.tabIstatistikler.TabIndex = 4;
            this.tabIstatistikler.Text = "İstatistikler";

            this.lblIstatistikBaslik.AutoSize = true;
            this.lblIstatistikBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblIstatistikBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblIstatistikBaslik.Location = new System.Drawing.Point(14, 15);
            this.lblIstatistikBaslik.Name = "lblIstatistikBaslik";
            this.lblIstatistikBaslik.Text = "Kargo Takip Genel Durum ve İstatistik Paneli";

            this.lblSonGuncelleme.AutoSize = true;
            this.lblSonGuncelleme.ForeColor = System.Drawing.Color.DimGray;
            this.lblSonGuncelleme.Location = new System.Drawing.Point(375, 17);
            this.lblSonGuncelleme.Name = "lblSonGuncelleme";
            this.lblSonGuncelleme.Text = "Son Güncelleme: -";

            this.btnIstatistikYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIstatistikYenile.BackColor = System.Drawing.Color.SteelBlue;
            this.btnIstatistikYenile.ForeColor = System.Drawing.Color.White;
            this.btnIstatistikYenile.Location = new System.Drawing.Point(1016, 10);
            this.btnIstatistikYenile.Name = "btnIstatistikYenile";
            this.btnIstatistikYenile.Size = new System.Drawing.Size(124, 30);
            this.btnIstatistikYenile.TabIndex = 0;
            this.btnIstatistikYenile.Text = "Yenile";
            this.btnIstatistikYenile.UseVisualStyleBackColor = false;
            this.btnIstatistikYenile.Click += new System.EventHandler(this.btnIstatistikYenile_Click);

            this.tlpKartlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpKartlar.ColumnCount = 5;
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKartlar.Controls.Add(this.pnlKartToplamKargo, 0, 0);
            this.tlpKartlar.Controls.Add(this.pnlKartYolda, 1, 0);
            this.tlpKartlar.Controls.Add(this.pnlKartTeslim, 2, 0);
            this.tlpKartlar.Controls.Add(this.pnlKartMusteri, 3, 0);
            this.tlpKartlar.Controls.Add(this.pnlKartCiro, 4, 0);
            this.tlpKartlar.Location = new System.Drawing.Point(10, 48);
            this.tlpKartlar.Name = "tlpKartlar";
            this.tlpKartlar.RowCount = 1;
            this.tlpKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKartlar.Size = new System.Drawing.Size(1132, 112);
            this.tlpKartlar.TabIndex = 1;

            // Kart 1: Toplam Kargo
            this.pnlKartToplamKargo.BackColor = System.Drawing.Color.White;
            this.pnlKartToplamKargo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartToplamKargo.Controls.Add(this.lblKartToplamKargoAlt);
            this.pnlKartToplamKargo.Controls.Add(this.lblKartToplamKargoDeger);
            this.pnlKartToplamKargo.Controls.Add(this.lblKartToplamKargoBaslik);
            this.pnlKartToplamKargo.Controls.Add(this.pnlSerit1);
            this.pnlKartToplamKargo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartToplamKargo.Margin = new System.Windows.Forms.Padding(4);
            this.pnlKartToplamKargo.Name = "pnlKartToplamKargo";

            this.pnlSerit1.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlSerit1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSerit1.Name = "pnlSerit1";
            this.pnlSerit1.Size = new System.Drawing.Size(212, 6);

            this.lblKartToplamKargoBaslik.AutoSize = true;
            this.lblKartToplamKargoBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKartToplamKargoBaslik.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblKartToplamKargoBaslik.Location = new System.Drawing.Point(10, 14);
            this.lblKartToplamKargoBaslik.Name = "lblKartToplamKargoBaslik";
            this.lblKartToplamKargoBaslik.Text = "Toplam Kargo Sayısı";

            this.lblKartToplamKargoDeger.AutoSize = true;
            this.lblKartToplamKargoDeger.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblKartToplamKargoDeger.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKartToplamKargoDeger.Location = new System.Drawing.Point(10, 38);
            this.lblKartToplamKargoDeger.Name = "lblKartToplamKargoDeger";
            this.lblKartToplamKargoDeger.Text = "0";

            this.lblKartToplamKargoAlt.AutoSize = true;
            this.lblKartToplamKargoAlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblKartToplamKargoAlt.ForeColor = System.Drawing.Color.DimGray;
            this.lblKartToplamKargoAlt.Location = new System.Drawing.Point(10, 78);
            this.lblKartToplamKargoAlt.Name = "lblKartToplamKargoAlt";
            this.lblKartToplamKargoAlt.Text = "Kayıtlı tüm gönderiler";

            // Kart 2: Yolda / Dağıtımda
            this.pnlKartYolda.BackColor = System.Drawing.Color.White;
            this.pnlKartYolda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartYolda.Controls.Add(this.lblKartYoldaAlt);
            this.pnlKartYolda.Controls.Add(this.lblKartYoldaDeger);
            this.pnlKartYolda.Controls.Add(this.lblKartYoldaBaslik);
            this.pnlKartYolda.Controls.Add(this.pnlSerit2);
            this.pnlKartYolda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartYolda.Margin = new System.Windows.Forms.Padding(4);
            this.pnlKartYolda.Name = "pnlKartYolda";

            this.pnlSerit2.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlSerit2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSerit2.Name = "pnlSerit2";
            this.pnlSerit2.Size = new System.Drawing.Size(212, 6);

            this.lblKartYoldaBaslik.AutoSize = true;
            this.lblKartYoldaBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKartYoldaBaslik.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblKartYoldaBaslik.Location = new System.Drawing.Point(10, 14);
            this.lblKartYoldaBaslik.Name = "lblKartYoldaBaslik";
            this.lblKartYoldaBaslik.Text = "Yolda / Dağıtımda";

            this.lblKartYoldaDeger.AutoSize = true;
            this.lblKartYoldaDeger.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblKartYoldaDeger.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKartYoldaDeger.Location = new System.Drawing.Point(10, 38);
            this.lblKartYoldaDeger.Name = "lblKartYoldaDeger";
            this.lblKartYoldaDeger.Text = "0";

            this.lblKartYoldaAlt.AutoSize = true;
            this.lblKartYoldaAlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblKartYoldaAlt.ForeColor = System.Drawing.Color.DimGray;
            this.lblKartYoldaAlt.Location = new System.Drawing.Point(10, 78);
            this.lblKartYoldaAlt.Name = "lblKartYoldaAlt";
            this.lblKartYoldaAlt.Text = "Transferde: 0 | Dağıtımda: 0";

            // Kart 3: Teslim Edilen
            this.pnlKartTeslim.BackColor = System.Drawing.Color.White;
            this.pnlKartTeslim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartTeslim.Controls.Add(this.lblKartTeslimAlt);
            this.pnlKartTeslim.Controls.Add(this.lblKartTeslimDeger);
            this.pnlKartTeslim.Controls.Add(this.lblKartTeslimBaslik);
            this.pnlKartTeslim.Controls.Add(this.pnlSerit3);
            this.pnlKartTeslim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartTeslim.Margin = new System.Windows.Forms.Padding(4);
            this.pnlKartTeslim.Name = "pnlKartTeslim";

            this.pnlSerit3.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.pnlSerit3.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSerit3.Name = "pnlSerit3";
            this.pnlSerit3.Size = new System.Drawing.Size(212, 6);

            this.lblKartTeslimBaslik.AutoSize = true;
            this.lblKartTeslimBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKartTeslimBaslik.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblKartTeslimBaslik.Location = new System.Drawing.Point(10, 14);
            this.lblKartTeslimBaslik.Name = "lblKartTeslimBaslik";
            this.lblKartTeslimBaslik.Text = "Teslim Edilen Kargo";

            this.lblKartTeslimDeger.AutoSize = true;
            this.lblKartTeslimDeger.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblKartTeslimDeger.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKartTeslimDeger.Location = new System.Drawing.Point(10, 38);
            this.lblKartTeslimDeger.Name = "lblKartTeslimDeger";
            this.lblKartTeslimDeger.Text = "0";

            this.lblKartTeslimAlt.AutoSize = true;
            this.lblKartTeslimAlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblKartTeslimAlt.ForeColor = System.Drawing.Color.DimGray;
            this.lblKartTeslimAlt.Location = new System.Drawing.Point(10, 78);
            this.lblKartTeslimAlt.Name = "lblKartTeslimAlt";
            this.lblKartTeslimAlt.Text = "Başarı: %0 | İade: 0";

            // Kart 4: Toplam Müşteri
            this.pnlKartMusteri.BackColor = System.Drawing.Color.White;
            this.pnlKartMusteri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartMusteri.Controls.Add(this.lblKartMusteriAlt);
            this.pnlKartMusteri.Controls.Add(this.lblKartMusteriDeger);
            this.pnlKartMusteri.Controls.Add(this.lblKartMusteriBaslik);
            this.pnlKartMusteri.Controls.Add(this.pnlSerit4);
            this.pnlKartMusteri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartMusteri.Margin = new System.Windows.Forms.Padding(4);
            this.pnlKartMusteri.Name = "pnlKartMusteri";

            this.pnlSerit4.BackColor = System.Drawing.Color.SlateBlue;
            this.pnlSerit4.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSerit4.Name = "pnlSerit4";
            this.pnlSerit4.Size = new System.Drawing.Size(212, 6);

            this.lblKartMusteriBaslik.AutoSize = true;
            this.lblKartMusteriBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKartMusteriBaslik.ForeColor = System.Drawing.Color.SlateBlue;
            this.lblKartMusteriBaslik.Location = new System.Drawing.Point(10, 14);
            this.lblKartMusteriBaslik.Name = "lblKartMusteriBaslik";
            this.lblKartMusteriBaslik.Text = "Toplam Müşteri";

            this.lblKartMusteriDeger.AutoSize = true;
            this.lblKartMusteriDeger.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblKartMusteriDeger.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKartMusteriDeger.Location = new System.Drawing.Point(10, 38);
            this.lblKartMusteriDeger.Name = "lblKartMusteriDeger";
            this.lblKartMusteriDeger.Text = "0";

            this.lblKartMusteriAlt.AutoSize = true;
            this.lblKartMusteriAlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblKartMusteriAlt.ForeColor = System.Drawing.Color.DimGray;
            this.lblKartMusteriAlt.Location = new System.Drawing.Point(10, 78);
            this.lblKartMusteriAlt.Name = "lblKartMusteriAlt";
            this.lblKartMusteriAlt.Text = "Bireysel: 0 | Kurumsal: 0";

            // Kart 5: Toplam Ciro
            this.pnlKartCiro.BackColor = System.Drawing.Color.White;
            this.pnlKartCiro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartCiro.Controls.Add(this.lblKartCiroAlt);
            this.pnlKartCiro.Controls.Add(this.lblKartCiroDeger);
            this.pnlKartCiro.Controls.Add(this.lblKartCiroBaslik);
            this.pnlKartCiro.Controls.Add(this.pnlSerit5);
            this.pnlKartCiro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartCiro.Margin = new System.Windows.Forms.Padding(4);
            this.pnlKartCiro.Name = "pnlKartCiro";

            this.pnlSerit5.BackColor = System.Drawing.Color.Teal;
            this.pnlSerit5.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSerit5.Name = "pnlSerit5";
            this.pnlSerit5.Size = new System.Drawing.Size(212, 6);

            this.lblKartCiroBaslik.AutoSize = true;
            this.lblKartCiroBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKartCiroBaslik.ForeColor = System.Drawing.Color.Teal;
            this.lblKartCiroBaslik.Location = new System.Drawing.Point(10, 14);
            this.lblKartCiroBaslik.Name = "lblKartCiroBaslik";
            this.lblKartCiroBaslik.Text = "Toplam Ciro";

            this.lblKartCiroDeger.AutoSize = true;
            this.lblKartCiroDeger.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold);
            this.lblKartCiroDeger.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKartCiroDeger.Location = new System.Drawing.Point(10, 41);
            this.lblKartCiroDeger.Name = "lblKartCiroDeger";
            this.lblKartCiroDeger.Text = "0,00 TL";

            this.lblKartCiroAlt.AutoSize = true;
            this.lblKartCiroAlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblKartCiroAlt.ForeColor = System.Drawing.Color.DimGray;
            this.lblKartCiroAlt.Location = new System.Drawing.Point(10, 78);
            this.lblKartCiroAlt.Name = "lblKartCiroAlt";
            this.lblKartCiroAlt.Text = "0 Ödeme Kaydı";

            // Alt Rapor Alanı (GROUP BY Gridleri)
            this.tlpRaporlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpRaporlar.ColumnCount = 2;
            this.tlpRaporlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRaporlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRaporlar.Controls.Add(this.grpIlRapor, 0, 0);
            this.tlpRaporlar.Controls.Add(this.grpSubeRapor, 1, 0);
            this.tlpRaporlar.Location = new System.Drawing.Point(10, 168);
            this.tlpRaporlar.Name = "tlpRaporlar";
            this.tlpRaporlar.RowCount = 1;
            this.tlpRaporlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRaporlar.Size = new System.Drawing.Size(1132, 466);
            this.tlpRaporlar.TabIndex = 2;

            this.grpIlRapor.Controls.Add(this.dgvIlIstatistik);
            this.grpIlRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpIlRapor.Margin = new System.Windows.Forms.Padding(4);
            this.grpIlRapor.Name = "grpIlRapor";
            this.grpIlRapor.Padding = new System.Windows.Forms.Padding(6);
            this.grpIlRapor.TabStop = false;
            this.grpIlRapor.Text = "En Çok Gönderim Yapılan İller";

            this.dgvIlIstatistik.AllowUserToAddRows = false;
            this.dgvIlIstatistik.AllowUserToDeleteRows = false;
            this.dgvIlIstatistik.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIlIstatistik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIlIstatistik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIlIstatistik.Name = "dgvIlIstatistik";
            this.dgvIlIstatistik.ReadOnly = true;
            this.dgvIlIstatistik.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.grpSubeRapor.Controls.Add(this.dgvSubeIstatistik);
            this.grpSubeRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSubeRapor.Margin = new System.Windows.Forms.Padding(4);
            this.grpSubeRapor.Name = "grpSubeRapor";
            this.grpSubeRapor.Padding = new System.Windows.Forms.Padding(6);
            this.grpSubeRapor.TabStop = false;
            this.grpSubeRapor.Text = "Şube Bazlı Kargo Sayıları";

            this.dgvSubeIstatistik.AllowUserToAddRows = false;
            this.dgvSubeIstatistik.AllowUserToDeleteRows = false;
            this.dgvSubeIstatistik.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSubeIstatistik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubeIstatistik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSubeIstatistik.Name = "dgvSubeIstatistik";
            this.dgvSubeIstatistik.ReadOnly = true;
            this.dgvSubeIstatistik.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // statusStrip1
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblDurum });
            this.statusStrip1.Location = new System.Drawing.Point(0, 698);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1160, 22);
            this.statusStrip1.TabIndex = 1;

            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(118, 17);
            this.lblDurum.Text = "Veritabanı: KargoTakipDB";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 720);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kargo Takip Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabKargolar.ResumeLayout(false);
            this.tabKargolar.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKargolar)).EndInit();
            this.tabHareketler.ResumeLayout(false);
            this.tabHareketler.PerformLayout();
            this.pnlHareketOzet.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHareketler)).EndInit();
            this.tabListeler.ResumeLayout(false);
            this.tabListeler.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablo)).EndInit();
            this.tabSorgular.ResumeLayout(false);
            this.tabSorgular.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSorgu)).EndInit();
            this.tabIstatistikler.ResumeLayout(false);
            this.tabIstatistikler.PerformLayout();
            this.tlpKartlar.ResumeLayout(false);
            this.pnlKartToplamKargo.ResumeLayout(false);
            this.pnlKartToplamKargo.PerformLayout();
            this.pnlKartYolda.ResumeLayout(false);
            this.pnlKartYolda.PerformLayout();
            this.pnlKartTeslim.ResumeLayout(false);
            this.pnlKartTeslim.PerformLayout();
            this.pnlKartMusteri.ResumeLayout(false);
            this.pnlKartMusteri.PerformLayout();
            this.pnlKartCiro.ResumeLayout(false);
            this.pnlKartCiro.PerformLayout();
            this.tlpRaporlar.ResumeLayout(false);
            this.grpIlRapor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIlIstatistik)).EndInit();
            this.grpSubeRapor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubeIstatistik)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
