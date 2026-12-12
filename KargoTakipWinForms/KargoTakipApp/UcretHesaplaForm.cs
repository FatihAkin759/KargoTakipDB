using System;
using System.Globalization;
using System.Windows.Forms;

namespace KargoTakipApp
{
    public partial class UcretHesaplaForm : Form
    {
        public decimal SecilenAgirlik { get; private set; }
        public decimal SecilenDesi { get; private set; }
        public int SecilenMesafe { get; private set; }
        public string SecilenGonderiTipi { get; private set; }

        public UcretHesaplaForm(string agirlikText, string desiText, string mesafeText, string gonderiTipi)
        {
            InitializeComponent();

            txtAgirlik.Text = string.IsNullOrWhiteSpace(agirlikText) ? "5" : agirlikText;
            txtMesafe.Text = string.IsNullOrWhiteSpace(mesafeText) ? "350" : mesafeText;
            SecilenDesi = KargoHesaplayici.OndalikCevir(desiText, 8m);

            if (gonderiTipi == "Ekspres") rdbEkspres.Checked = true;
            else if (gonderiTipi == "Kırılabilir") rdbKirilabilir.Checked = true;
            else if (gonderiTipi == "Soğuk Zincir") rdbSoguk.Checked = true;
            else rdbStandart.Checked = true;

            rdbStandart.CheckedChanged += SecenekDegisti;
            rdbEkspres.CheckedChanged += SecenekDegisti;
            rdbKirilabilir.CheckedChanged += SecenekDegisti;
            rdbSoguk.CheckedChanged += SecenekDegisti;
            chkSigorta.CheckedChanged += SecenekDegisti;
            chkAdrestenAlim.CheckedChanged += SecenekDegisti;
            chkKapidaOdeme.CheckedChanged += SecenekDegisti;
        }

        private void UcretHesaplaForm_Load(object sender, EventArgs e)
        {
            HesaplaVeGoster();
        }

        private void SecenekDegisti(object sender, EventArgs e)
        {
            HesaplaVeGoster();
        }

        string SeciliGonderiTipiniBul()
        {
            foreach (Control ctrl in grpGonderiTipi.Controls)
            {
                RadioButton rdb = ctrl as RadioButton;
                if (rdb != null && rdb.Checked)
                    return rdb.Text;
            }
            return "Standart";
        }

        void HesaplaVeGoster()
        {
            decimal desi = KargoHesaplayici.DesiHesapla(txtEn, txtBoy, txtYukseklik);
            decimal agirlik = KargoHesaplayici.OndalikCevir(txtAgirlik.Text, 5m);
            int mesafe;
            if (!int.TryParse(txtMesafe.Text.Trim(), out mesafe) || mesafe <= 0)
                mesafe = 350;

            string gonderiTipi = SeciliGonderiTipiniBul();

            int seciliEkHizmetSayisi = 0;
            foreach (CheckBox chk in grpEkHizmet.Controls)
            {
                if (chk.Checked) seciliEkHizmetSayisi++;
            }

            decimal tabanUcret = KargoHesaplayici.TabanUcretHesapla(
                agirlik, desi, mesafe, gonderiTipi,
                chkSigorta.Checked, chkAdrestenAlim.Checked, chkKapidaOdeme.Checked);
            decimal kdvDahil = KargoHesaplayici.KdvDahilHesapla(tabanUcret, 20m);

            SecilenAgirlik = agirlik;
            SecilenDesi = desi > 0 ? desi : 1m;
            SecilenMesafe = mesafe;
            SecilenGonderiTipi = gonderiTipi;

            CultureInfo tr = CultureInfo.GetCultureInfo("tr-TR");
            lblSonucDetay.Text =
                "Hesaplanan Desi: " + desi.ToString("N2", tr) +
                "   |   Esas Alınan Ağırlık/Desi: " + Math.Max(agirlik, desi).ToString("N2", tr) +
                "   |   Ek Hizmet: " + seciliEkHizmetSayisi + " adet\n" +
                "Taban Ücret: " + tabanUcret.ToString("N2", tr) + " TL" +
                "   |   KDV (%20) Dahil Toplam: " + kdvDahil.ToString("N2", tr) + " TL";
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            HesaplaVeGoster();
        }

        private void btnAktar_Click(object sender, EventArgs e)
        {
            HesaplaVeGoster();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
