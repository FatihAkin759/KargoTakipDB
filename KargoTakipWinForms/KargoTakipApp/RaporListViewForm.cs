using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace KargoTakipApp
{
    public partial class RaporListViewForm : Form
    {
        int yer = 0;
        int siraliKolon = -1;
        System.Windows.Forms.SortOrder siralamaYonu = System.Windows.Forms.SortOrder.Ascending;

        public RaporListViewForm()
        {
            InitializeComponent();
        }

        private void RaporListViewForm_Load(object sender, EventArgs e)
        {
            KolonlariOlustur();
            KargoHesaplayici.DurumComboDoldur(cmbDurum, true);
            IlleriDoldur();
            RaporuYukle();
        }

        void KolonlariOlustur()
        {
            lstRapor.Columns.Clear();
            lstRapor.Columns.Add("Takip No", 125, HorizontalAlignment.Left);
            lstRapor.Columns.Add("Gönderici", 135, HorizontalAlignment.Left);
            lstRapor.Columns.Add("Alıcı", 135, HorizontalAlignment.Left);
            lstRapor.Columns.Add("Çıkış İli", 95, HorizontalAlignment.Left);
            lstRapor.Columns.Add("Varış İli", 95, HorizontalAlignment.Left);
            lstRapor.Columns.Add("Ağırlık (Kg)", 90, HorizontalAlignment.Right);
            lstRapor.Columns.Add("Toplam (TL)", 100, HorizontalAlignment.Right);
            lstRapor.Columns.Add("Durum", 110, HorizontalAlignment.Left);
        }

        void IlleriDoldur()
        {
            cmbIl.Items.Clear();
            cmbIl.Items.Add("Tümü");
            using (SqlConnection baglanti = Baglanti.Baglan())
            {
                SqlCommand cmd = new SqlCommand("SELECT DISTINCT Il FROM Subeler ORDER BY Il ASC", baglanti);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        cmbIl.Items.Add(dr["Il"].ToString());
                    }
                }
            }
            cmbIl.SelectedIndex = 0;
        }

        void RaporuYukle()
        {
            lstRapor.Items.Clear();
            lstRapor.ListViewItemSorter = null;
            yer = 0;

            decimal minTutar = KargoHesaplayici.OndalikCevir(txtMinTutar.Text, 0);
            decimal maxTutar = KargoHesaplayici.OndalikCevir(txtMaxTutar.Text, 100000);
            StringBuilder ozet = new StringBuilder();
            CultureInfo tr = CultureInfo.GetCultureInfo("tr-TR");

            using (SqlConnection baglanti = Baglanti.Baglan())
            {
                string sql =
                    "SELECT k.TakipNo, g.Ad + ' ' + g.Soyad AS Gonderici, a.Ad + ' ' + a.Soyad AS Alici, " +
                    "cs.Il AS CikisIl, vs.Il AS VarisIl, k.AgirlikKg, ISNULL(o.ToplamTutar, 0) AS ToplamTutar, k.GuncelDurum " +
                    "FROM Kargolar k " +
                    "INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID " +
                    "INNER JOIN Musteriler a ON k.AliciID = a.MusteriID " +
                    "INNER JOIN Subeler cs ON k.CikisSubeID = cs.SubeID " +
                    "INNER JOIN Subeler vs ON k.VarisSubeID = vs.SubeID " +
                    "LEFT JOIN Odemeler o ON k.KargoID = o.KargoID " +
                    "WHERE ISNULL(o.ToplamTutar, 0) BETWEEN @minTutar AND @maxTutar ";

                if (cmbIl.SelectedItem != null && cmbIl.SelectedItem.ToString() != "Tümü")
                    sql += "AND cs.Il = @il ";
                if (cmbDurum.SelectedItem != null && cmbDurum.SelectedItem.ToString() != "Tümü")
                    sql += "AND k.GuncelDurum = @durum ";

                sql += "ORDER BY k.KargoID DESC;";

                SqlCommand cmd = new SqlCommand(sql, baglanti);
                cmd.Parameters.AddWithValue("@minTutar", minTutar);
                cmd.Parameters.AddWithValue("@maxTutar", maxTutar);
                if (cmbIl.SelectedItem != null && cmbIl.SelectedItem.ToString() != "Tümü")
                    cmd.Parameters.AddWithValue("@il", cmbIl.SelectedItem.ToString());
                if (cmbDurum.SelectedItem != null && cmbDurum.SelectedItem.ToString() != "Tümü")
                    cmd.Parameters.AddWithValue("@durum", cmbDurum.SelectedItem.ToString());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                decimal toplamCiro = 0;
                foreach (DataRow row in dt.Rows)
                {
                    decimal agirlik = Convert.ToDecimal(row["AgirlikKg"]);
                    decimal tutar = Convert.ToDecimal(row["ToplamTutar"]);
                    toplamCiro += tutar;

                    ListViewItem item = new ListViewItem(row["TakipNo"].ToString());
                    item.SubItems.Add(row["Gonderici"].ToString());
                    item.SubItems.Add(row["Alici"].ToString());
                    item.SubItems.Add(row["CikisIl"].ToString());
                    item.SubItems.Add(row["VarisIl"].ToString());
                    item.SubItems.Add(agirlik.ToString("N2", tr));
                    item.SubItems.Add(tutar.ToString("N2", tr));
                    item.SubItems.Add(row["GuncelDurum"].ToString());
                    lstRapor.Items.Add(item);

                    ozet.AppendLine(string.Format(
                        "{0} | {1} -> {2} | {3} -> {4} | {5} Kg | {6} TL | {7}",
                        row["TakipNo"], row["Gonderici"], row["Alici"],
                        row["CikisIl"], row["VarisIl"],
                        agirlik.ToString("N2", tr), tutar.ToString("N2", tr), row["GuncelDurum"]));
                }

                ozet.AppendLine("--------------------------------------------------------------------");
                ozet.AppendLine("Listelenen Kayıt Sayısı: " + dt.Rows.Count + "   |   Toplam Tutar: " + toplamCiro.ToString("N2", tr) + " TL");
                txtRaporMetin.Text = ozet.ToString();
            }
        }

        private void lstRapor_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == siraliKolon)
            {
                siralamaYonu = (siralamaYonu == System.Windows.Forms.SortOrder.Ascending)
                    ? System.Windows.Forms.SortOrder.Descending
                    : System.Windows.Forms.SortOrder.Ascending;
            }
            else
            {
                siraliKolon = e.Column;
                siralamaYonu = System.Windows.Forms.SortOrder.Ascending;
            }

            lstRapor.ListViewItemSorter = new ListViewKolonSirala(e.Column, siralamaYonu);
            lstRapor.Sort();
        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            RaporuYukle();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            cmbIl.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
            txtMinTutar.Text = "0";
            txtMaxTutar.Text = "5000";
            RaporuYukle();
        }

        private void btnBastanBul_Click(object sender, EventArgs e)
        {
            if (txtKelimeAra.Text.Trim() == "") return;

            yer = txtRaporMetin.Text.ToUpper().IndexOf(txtKelimeAra.Text.Trim().ToUpper());
            if (yer < 0)
            {
                MessageBox.Show("Aranan ifade raporda bulunamadı.", "Bilgi");
            }
            else
            {
                txtRaporMetin.SelectionStart = yer;
                txtRaporMetin.SelectionLength = txtKelimeAra.Text.Trim().Length;
                txtRaporMetin.ScrollToCaret();
            }
        }

        private void btnSonrakiBul_Click(object sender, EventArgs e)
        {
            if (txtKelimeAra.Text.Trim() == "") return;

            int baslangic = (yer >= 0) ? yer + 1 : 0;
            if (baslangic >= txtRaporMetin.Text.Length) baslangic = 0;

            yer = txtRaporMetin.Text.ToUpper().IndexOf(txtKelimeAra.Text.Trim().ToUpper(), baslangic);
            if (yer < 0)
            {
                MessageBox.Show("Sonraki eşleşme bulunamadı.", "Bilgi");
            }
            else
            {
                txtRaporMetin.SelectionStart = yer;
                txtRaporMetin.SelectionLength = txtKelimeAra.Text.Trim().Length;
                txtRaporMetin.ScrollToCaret();
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        class ListViewKolonSirala : IComparer
        {
            int kolon;
            System.Windows.Forms.SortOrder yon;

            public ListViewKolonSirala(int kolonIndeksi, System.Windows.Forms.SortOrder siralamaYonu)
            {
                kolon = kolonIndeksi;
                yon = siralamaYonu;
            }

            public int Compare(object x, object y)
            {
                string metin1 = ((ListViewItem)x).SubItems[kolon].Text;
                string metin2 = ((ListViewItem)y).SubItems[kolon].Text;

                decimal sayi1, sayi2;
                int sonuc;
                if (decimal.TryParse(metin1.Replace(".", "").Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out sayi1) &&
                    decimal.TryParse(metin2.Replace(".", "").Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out sayi2))
                {
                    sonuc = sayi1.CompareTo(sayi2);
                }
                else
                {
                    sonuc = string.Compare(metin1, metin2, StringComparison.CurrentCultureIgnoreCase);
                }

                return (yon == System.Windows.Forms.SortOrder.Descending) ? -sonuc : sonuc;
            }
        }
    }
}
