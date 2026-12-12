using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace KargoTakipApp
{
    public partial class Form1 : Form
    {
        int seciliKargoId = -1;
        int seciliMusteriId = -1;
        int seciliSatirIndex = -1;
        bool hareketComboDegisimiKilidi = false;
        List<string> sorguAdlari = new List<string>();
        List<string> sorguKodlari = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ListeleriDoldur();
            OrnekSorgulariHazirla();

            try
            {
                using (SqlConnection baglanti = Baglanti.Baglan())
                {
                    lblDurum.Text = "Bağlantı Başarılı: .\\SQLEXPRESS - KargoTakipDB";
                }

                MusterileriComboDoldur();
                SubeleriComboDoldur();
                KuryeleriComboDoldur();
                KargolariListele();
                HareketKargolariDoldur();
                SeciliTabloyuGetir();
                IstatistikleriYukle();
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Bağlantı Hatası!";
                MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        string DinamikTakipKoduOlustur(int kargoId, int yil)
        {
            return KargoHesaplayici.DinamikTakipKoduOlustur(kargoId, yil);
        }

        int? IdAyristir(string girdi)
        {
            return KargoHesaplayici.TakipNoIdAyristir(girdi);
        }

        void ListeleriDoldur()
        {
            cmbAramaTuru.Items.Clear();
            cmbAramaTuru.Items.Add("Tümü");
            cmbAramaTuru.Items.Add("Takip No / ID");
            cmbAramaTuru.Items.Add("Müşteri Adı");
            cmbAramaTuru.Items.Add("Şube / İl");
            cmbAramaTuru.SelectedIndex = 0;

            KargoHesaplayici.DurumComboDoldur(cmbDurumAra, true);
            KargoHesaplayici.DurumComboDoldur(cmbDurum, false);
            KargoHesaplayici.DurumComboDoldur(cmbHareketDurum, false);
            if (cmbHareketDurum.Items.Count > 1)
                cmbHareketDurum.SelectedIndex = 1;

            cmbTipAra.Items.Clear();
            cmbTipAra.Items.Add("Tümü");
            cmbTipAra.Items.Add("Standart");
            cmbTipAra.Items.Add("Ekspres");
            cmbTipAra.Items.Add("Kırılabilir");
            cmbTipAra.Items.Add("Soğuk Zincir");
            cmbTipAra.SelectedIndex = 0;

            cmbSirala.Items.Clear();
            cmbSirala.Items.Add("En Yeni (ID Azalan)");
            cmbSirala.Items.Add("Ağırlık (Artan)");
            cmbSirala.Items.Add("Ağırlık (Azalan)");
            cmbSirala.Items.Add("Mesafe (Azalan)");
            cmbSirala.Items.Add("Tahmini Teslim (Yakın)");
            cmbSirala.SelectedIndex = 0;

            dtpBasTarih.Value = new DateTime(2026, 1, 1);
            dtpBitTarih.Value = DateTime.Today.AddDays(1);

            cmbGonderiTipi.Items.Clear();
            cmbGonderiTipi.Items.Add("Standart");
            cmbGonderiTipi.Items.Add("Ekspres");
            cmbGonderiTipi.Items.Add("Kırılabilir");
            cmbGonderiTipi.Items.Add("Soğuk Zincir");
            cmbGonderiTipi.SelectedIndex = 0;

            cmbMusTip.Items.Clear();
            cmbMusTip.Items.Add("Bireysel");
            cmbMusTip.Items.Add("Kurumsal");
            cmbMusTip.SelectedIndex = 0;

            cmbTabloSec.Items.Clear();
            cmbTabloSec.Items.Add("Müşteriler");
            cmbTabloSec.Items.Add("Şubeler");
            cmbTabloSec.Items.Add("Kuryeler");
            cmbTabloSec.Items.Add("Araçlar");
            cmbTabloSec.Items.Add("Ödemeler");
            cmbTabloSec.SelectedIndex = 0;

            dtpTahminiTeslim.Value = DateTime.Today.AddDays(2);
        }

        void OrnekSorgulariHazirla()
        {
            EkleSorgu("1. Tüm Şubeleri Listele (SELECT)",
                "SELECT SubeKodu, SubeAdi, Il, Ilce, Telefon FROM Subeler;");

            EkleSorgu("2. Kargolar ve Müşteriler (INNER JOIN)",
                "SELECT k.TakipNo, g.Ad + ' ' + g.Soyad AS Gonderici, a.Ad + ' ' + a.Soyad AS Alici, cs.SubeAdi AS CikisSube, vs.SubeAdi AS VarisSube, k.GuncelDurum " +
                "FROM Kargolar k INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID INNER JOIN Musteriler a ON k.AliciID = a.MusteriID " +
                "INNER JOIN Subeler cs ON k.CikisSubeID = cs.SubeID INNER JOIN Subeler vs ON k.VarisSubeID = vs.SubeID;");

            EkleSorgu("3. Kuryeler ve Araçları (LEFT JOIN)",
                "SELECT kr.SicilNo, kr.Ad, kr.Soyad, s.SubeAdi, ar.Plaka, kr.Maas FROM Kuryeler kr " +
                "INNER JOIN Subeler s ON kr.SubeID = s.SubeID LEFT JOIN Araclar ar ON kr.AracID = ar.AracID;");

            EkleSorgu("4. Şubelere Göre Kargo Sayısı (GROUP BY)",
                "SELECT s.SubeAdi, COUNT(k.KargoID) AS KargoSayisi, SUM(k.AgirlikKg) AS ToplamAgirlik " +
                "FROM Kargolar k INNER JOIN Subeler s ON k.CikisSubeID = s.SubeID GROUP BY s.SubeAdi;");

            EkleSorgu("5. Ödeme Yöntemine Göre Toplam Tutar",
                "SELECT OdemeYontemi, COUNT(*) AS IslemSayisi, SUM(ToplamTutar) AS ToplamTutar FROM Odemeler GROUP BY OdemeYontemi;");

            EkleSorgu("6. WHERE (>) 10 Kg Üstü Kargolar (ORDER BY)",
                "SELECT TakipNo, GonderiTipi, AgirlikKg, Desi, GuncelDurum FROM Kargolar WHERE AgirlikKg > 10 ORDER BY AgirlikKg ASC;");

            EkleSorgu("7. WHERE (BETWEEN) 200-500 TL Ödemeler",
                "SELECT OdemeID, KargoID, OdemeTuru, OdemeYontemi, ToplamTutar FROM Odemeler WHERE ToplamTutar BETWEEN 200 AND 500 ORDER BY ToplamTutar DESC;");

            EkleSorgu("8. WHERE (IS NULL) Teslim Edilmeyen Kargolar",
                "SELECT TakipNo, GonderiTipi, GuncelDurum, TahminiTeslimTarihi FROM Kargolar WHERE TeslimTarihi IS NULL ORDER BY TahminiTeslimTarihi ASC;");

            EkleSorgu("9. Karakter: UPPER, LEN, SUBSTRING",
                "SELECT SubeKodu, UPPER(SubeAdi) AS BuyukAd, LEN(SubeAdi) AS Uzunluk FROM Subeler;");

            EkleSorgu("10. Karakter: CHARINDEX ve LOWER",
                "SELECT Ad, LOWER(Eposta) AS KucukEposta, CHARINDEX('@', Eposta) AS EtYeri FROM Musteriler;");

            EkleSorgu("11. Sayısal: ROUND, CEILING, FLOOR",
                "SELECT TakipNo, AgirlikKg, CEILING(AgirlikKg) AS UstTam, FLOOR(Desi) AS AltDesi FROM Kargolar;");

            EkleSorgu("12. Sayısal: SQRT ve POWER",
                "SELECT Plaka, KapasiteKg, ROUND(SQRT(KapasiteKg), 2) AS Karekok FROM Araclar;");

            EkleSorgu("13. Tarih: DATEDIFF (Teslim Süresi Gün)",
                "SELECT TakipNo, GonderimTarihi, TeslimTarihi, DATEDIFF(DAY, GonderimTarihi, TeslimTarihi) AS TeslimGunu FROM Kargolar WHERE TeslimTarihi IS NOT NULL;");

            EkleSorgu("14. Tarih: YEAR, MONTH, EOMONTH",
                "SELECT OdemeID, OdemeTarihi, YEAR(OdemeTarihi) AS Yil, MONTH(OdemeTarihi) AS Ay, EOMONTH(OdemeTarihi) AS AySonu FROM Odemeler;");

            EkleSorgu("15. Dönüşüm: CAST, CONVERT, FORMAT",
                "SELECT TakipNo, CONVERT(VARCHAR(10), GonderimTarihi, 104) AS TrTarih, CAST(AgirlikKg AS VARCHAR(10)) + ' kg' AS Agirlik FROM Kargolar;");

            cmbSorguSec.Items.Clear();
            for (int i = 0; i < sorguAdlari.Count; i++)
            {
                cmbSorguSec.Items.Add(sorguAdlari[i]);
            }
            if (cmbSorguSec.Items.Count > 0)
            {
                cmbSorguSec.SelectedIndex = 0;
            }
        }

        void EkleSorgu(string ad, string sql)
        {
            sorguAdlari.Add(ad);
            sorguKodlari.Add(sql);
        }

        void MusterileriComboDoldur()
        {
            SqlConnection baglanti = Baglanti.Baglan();
            SqlDataAdapter da = new SqlDataAdapter("SELECT MusteriID, Ad + ' ' + Soyad AS AdSoyad FROM Musteriler ORDER BY Ad", baglanti);
            DataTable dt1 = new DataTable();
            da.Fill(dt1);
            DataTable dt2 = dt1.Copy();
            baglanti.Close();

            cmbGonderici.DisplayMember = "AdSoyad";
            cmbGonderici.ValueMember = "MusteriID";
            cmbGonderici.DataSource = dt1;

            cmbAlici.DisplayMember = "AdSoyad";
            cmbAlici.ValueMember = "MusteriID";
            cmbAlici.DataSource = dt2;
            if (dt2.Rows.Count > 1) cmbAlici.SelectedIndex = 1;
        }

        void SubeleriComboDoldur()
        {
            SqlConnection baglanti = Baglanti.Baglan();
            SqlDataAdapter da = new SqlDataAdapter("SELECT SubeID, SubeAdi FROM Subeler ORDER BY SubeAdi", baglanti);
            DataTable dt1 = new DataTable();
            da.Fill(dt1);
            DataTable dt2 = dt1.Copy();
            DataTable dt3 = dt1.Copy();
            baglanti.Close();

            cmbCikisSube.DisplayMember = "SubeAdi";
            cmbCikisSube.ValueMember = "SubeID";
            cmbCikisSube.DataSource = dt1;

            cmbVarisSube.DisplayMember = "SubeAdi";
            cmbVarisSube.ValueMember = "SubeID";
            cmbVarisSube.DataSource = dt2;
            if (dt2.Rows.Count > 1) cmbVarisSube.SelectedIndex = 1;

            cmbHareketSube.DisplayMember = "SubeAdi";
            cmbHareketSube.ValueMember = "SubeID";
            cmbHareketSube.DataSource = dt3;
        }

        void KuryeleriComboDoldur()
        {
            SqlConnection baglanti = Baglanti.Baglan();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT NULL AS KuryeID, N'(Kurye Yok / Şube İşlemi)' AS AdSoyad UNION ALL " +
                "SELECT KuryeID, SicilNo + ' - ' + Ad + ' ' + Soyad AS AdSoyad FROM Kuryeler", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            baglanti.Close();

            cmbHareketKurye.DisplayMember = "AdSoyad";
            cmbHareketKurye.ValueMember = "KuryeID";
            cmbHareketKurye.DataSource = dt;
        }

        void KargolariListele()
        {
            using (SqlConnection baglanti = Baglanti.Baglan())
            {
                string sql = "SELECT k.KargoID, k.TakipNo, g.Ad + ' ' + g.Soyad AS Gonderici, a.Ad + ' ' + a.Soyad AS Alici, " +
                             "cs.SubeAdi AS CikisSube, vs.SubeAdi AS VarisSube, k.GonderiTipi, k.AgirlikKg, k.Desi, k.MesafeKm, " +
                             "k.GuncelDurum, k.TahminiTeslimTarihi, k.TeslimTarihi, " +
                             "k.GondericiID, k.AliciID, k.CikisSubeID, k.VarisSubeID " +
                             "FROM Kargolar k " +
                             "INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID " +
                             "INNER JOIN Musteriler a ON k.AliciID = a.MusteriID " +
                             "INNER JOIN Subeler cs ON k.CikisSubeID = cs.SubeID " +
                             "INNER JOIN Subeler vs ON k.VarisSubeID = vs.SubeID WHERE 1=1 ";

                string aranan = txtAra.Text.Trim();
                int? arananId = IdAyristir(aranan);
                string aramaTuru = cmbAramaTuru.SelectedItem != null ? cmbAramaTuru.SelectedItem.ToString() : "Tümü";

                if (aranan != "")
                {
                    if (aramaTuru == "Takip No / ID")
                    {
                        sql += "AND (k.TakipNo LIKE @ara";
                        if (arananId.HasValue) sql += " OR k.KargoID = @arananId";
                        sql += ") ";
                    }
                    else if (aramaTuru == "Müşteri Adı")
                    {
                        sql += "AND (g.Ad + ' ' + g.Soyad LIKE @ara OR a.Ad + ' ' + a.Soyad LIKE @ara) ";
                    }
                    else if (aramaTuru == "Şube / İl")
                    {
                        sql += "AND (cs.SubeAdi LIKE @ara OR vs.SubeAdi LIKE @ara OR cs.Il LIKE @ara OR vs.Il LIKE @ara) ";
                    }
                    else
                    {
                        sql += "AND (k.TakipNo LIKE @ara OR g.Ad + ' ' + g.Soyad LIKE @ara OR a.Ad + ' ' + a.Soyad LIKE @ara OR cs.SubeAdi LIKE @ara OR vs.SubeAdi LIKE @ara OR cs.Il LIKE @ara OR vs.Il LIKE @ara";
                        if (arananId.HasValue) sql += " OR k.KargoID = @arananId";
                        sql += ") ";
                    }
                }

                if (cmbDurumAra.SelectedItem != null && cmbDurumAra.SelectedItem.ToString() != "Tümü")
                {
                    sql += "AND k.GuncelDurum = @durum ";
                }
                if (cmbTipAra.SelectedItem != null && cmbTipAra.SelectedItem.ToString() != "Tümü")
                {
                    sql += "AND k.GonderiTipi = @tip ";
                }

                decimal minKg = 0;
                decimal maxKg = 10000;
                if (chkKgAralik.Checked)
                {
                    minKg = KargoHesaplayici.OndalikCevir(txtMinKg.Text, 0);
                    maxKg = KargoHesaplayici.OndalikCevir(txtMaxKg.Text, 10000);
                    sql += "AND k.AgirlikKg BETWEEN @minKg AND @maxKg ";
                }

                if (chkTarihAralik.Checked)
                {
                    sql += "AND CAST(k.GonderimTarihi AS DATE) BETWEEN @basTar AND @bitTar ";
                }

                string siralama = cmbSirala.SelectedItem != null ? cmbSirala.SelectedItem.ToString() : "En Yeni (ID Azalan)";
                if (siralama == "Ağırlık (Artan)")
                    sql += "ORDER BY k.AgirlikKg ASC";
                else if (siralama == "Ağırlık (Azalan)")
                    sql += "ORDER BY k.AgirlikKg DESC";
                else if (siralama == "Mesafe (Azalan)")
                    sql += "ORDER BY k.MesafeKm DESC";
                else if (siralama == "Tahmini Teslim (Yakın)")
                    sql += "ORDER BY k.TahminiTeslimTarihi ASC";
                else
                    sql += "ORDER BY k.KargoID DESC";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                if (aranan != "")
                {
                    komut.Parameters.AddWithValue("@ara", "%" + aranan + "%");
                    if (arananId.HasValue)
                    {
                        komut.Parameters.AddWithValue("@arananId", arananId.Value);
                    }
                }
                if (cmbDurumAra.SelectedItem != null && cmbDurumAra.SelectedItem.ToString() != "Tümü")
                {
                    komut.Parameters.AddWithValue("@durum", cmbDurumAra.SelectedItem.ToString());
                }
                if (cmbTipAra.SelectedItem != null && cmbTipAra.SelectedItem.ToString() != "Tümü")
                {
                    komut.Parameters.AddWithValue("@tip", cmbTipAra.SelectedItem.ToString());
                }
                if (chkKgAralik.Checked)
                {
                    komut.Parameters.AddWithValue("@minKg", minKg);
                    komut.Parameters.AddWithValue("@maxKg", maxKg);
                }
                if (chkTarihAralik.Checked)
                {
                    komut.Parameters.AddWithValue("@basTar", dtpBasTarih.Value.Date);
                    komut.Parameters.AddWithValue("@bitTar", dtpBitTarih.Value.Date);
                }

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKargolar.DataSource = dt;
                dgvKargolar.Columns["KargoID"].Visible = false;
                dgvKargolar.Columns["GondericiID"].Visible = false;
                dgvKargolar.Columns["AliciID"].Visible = false;
                dgvKargolar.Columns["CikisSubeID"].Visible = false;
                dgvKargolar.Columns["VarisSubeID"].Visible = false;

                KargoKolonlariniAyarla();

                if (dgvKargolar.Rows.Count > 0)
                {
                    seciliSatirIndex = 0;
                    lblKayitSayac.Text = "1 / " + dgvKargolar.Rows.Count;
                }
                else
                {
                    seciliSatirIndex = -1;
                    lblKayitSayac.Text = "0 / 0";
                }
            }
        }

        void KargoKolonlariniAyarla()
        {
            if (dgvKargolar.Columns.Contains("TakipNo"))
            {
                dgvKargolar.Columns["TakipNo"].HeaderText = "Takip No";
                dgvKargolar.Columns["TakipNo"].FillWeight = 115;
            }
            if (dgvKargolar.Columns.Contains("Gonderici"))
            {
                dgvKargolar.Columns["Gonderici"].HeaderText = "Gönderici";
                dgvKargolar.Columns["Gonderici"].FillWeight = 115;
            }
            if (dgvKargolar.Columns.Contains("Alici"))
            {
                dgvKargolar.Columns["Alici"].HeaderText = "Alıcı";
                dgvKargolar.Columns["Alici"].FillWeight = 115;
            }
            if (dgvKargolar.Columns.Contains("CikisSube"))
            {
                dgvKargolar.Columns["CikisSube"].HeaderText = "Çıkış Şube";
                dgvKargolar.Columns["CikisSube"].FillWeight = 115;
            }
            if (dgvKargolar.Columns.Contains("VarisSube"))
            {
                dgvKargolar.Columns["VarisSube"].HeaderText = "Varış Şube";
                dgvKargolar.Columns["VarisSube"].FillWeight = 115;
            }
            if (dgvKargolar.Columns.Contains("GonderiTipi"))
            {
                dgvKargolar.Columns["GonderiTipi"].HeaderText = "Tip";
                dgvKargolar.Columns["GonderiTipi"].FillWeight = 75;
            }
            if (dgvKargolar.Columns.Contains("AgirlikKg"))
            {
                dgvKargolar.Columns["AgirlikKg"].HeaderText = "Kg";
                dgvKargolar.Columns["AgirlikKg"].FillWeight = 55;
            }
            if (dgvKargolar.Columns.Contains("Desi"))
            {
                dgvKargolar.Columns["Desi"].HeaderText = "Desi";
                dgvKargolar.Columns["Desi"].FillWeight = 55;
            }
            if (dgvKargolar.Columns.Contains("MesafeKm"))
            {
                dgvKargolar.Columns["MesafeKm"].HeaderText = "Km";
                dgvKargolar.Columns["MesafeKm"].FillWeight = 55;
            }
            if (dgvKargolar.Columns.Contains("GuncelDurum"))
            {
                dgvKargolar.Columns["GuncelDurum"].HeaderText = "Durum";
                dgvKargolar.Columns["GuncelDurum"].FillWeight = 95;
            }
            if (dgvKargolar.Columns.Contains("TahminiTeslimTarihi"))
            {
                dgvKargolar.Columns["TahminiTeslimTarihi"].HeaderText = "Tahmini Teslim";
                dgvKargolar.Columns["TahminiTeslimTarihi"].FillWeight = 95;
            }
            if (dgvKargolar.Columns.Contains("TeslimTarihi"))
            {
                dgvKargolar.Columns["TeslimTarihi"].HeaderText = "Teslim Tarihi";
                dgvKargolar.Columns["TeslimTarihi"].FillWeight = 95;
            }
        }

        void HareketKargolariDoldur()
        {
            hareketComboDegisimiKilidi = true;
            using (SqlConnection baglanti = Baglanti.Baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT k.KargoID, k.TakipNo + ' - ' + g.Ad + ' ' + g.Soyad + ' -> ' + a.Ad + ' ' + a.Soyad AS Bilgi " +
                    "FROM Kargolar k INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID " +
                    "INNER JOIN Musteriler a ON k.AliciID = a.MusteriID " +
                    "ORDER BY (SELECT COUNT(*) FROM KargoHareketleri h WHERE h.KargoID = k.KargoID) DESC, k.KargoID ASC", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbHareketKargo.DisplayMember = "Bilgi";
                cmbHareketKargo.ValueMember = "KargoID";
                cmbHareketKargo.DataSource = dt;
            }
            hareketComboDegisimiKilidi = false;

            if (cmbHareketKargo.SelectedValue != null && !(cmbHareketKargo.SelectedValue is DataRowView))
            {
                KargoHareketDetayYukle(Convert.ToInt32(cmbHareketKargo.SelectedValue), false);
            }
        }

        void HareketleriListele()
        {
            if (cmbHareketKargo.SelectedValue == null || cmbHareketKargo.SelectedValue is DataRowView)
                return;

            int kargoId = Convert.ToInt32(cmbHareketKargo.SelectedValue);
            KargoHareketDetayYukle(kargoId, false);
        }

        void KargoHareketDetayYukle(int kargoId, bool bulunamazsaUyar)
        {
            using (SqlConnection baglanti = Baglanti.Baglan())
            {
                SqlCommand cmdOzet = new SqlCommand(
                    "SELECT k.KargoID, k.TakipNo, " +
                    "'KRG-' + CAST(YEAR(k.GonderimTarihi) AS VARCHAR(4)) + '-' + RIGHT('00000' + CAST(k.KargoID AS VARCHAR(10)), 5) AS SistemKodu, " +
                    "g.Ad + ' ' + g.Soyad AS Gonderici, a.Ad + ' ' + a.Soyad AS Alici, " +
                    "cs.SubeAdi AS CikisSube, vs.SubeAdi AS VarisSube, k.GuncelDurum " +
                    "FROM Kargolar k " +
                    "INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID " +
                    "INNER JOIN Musteriler a ON k.AliciID = a.MusteriID " +
                    "INNER JOIN Subeler cs ON k.CikisSubeID = cs.SubeID " +
                    "INNER JOIN Subeler vs ON k.VarisSubeID = vs.SubeID " +
                    "WHERE k.KargoID = @id", baglanti);
                cmdOzet.Parameters.AddWithValue("@id", kargoId);

                SqlDataAdapter daOzet = new SqlDataAdapter(cmdOzet);
                DataTable dtOzet = new DataTable();
                daOzet.Fill(dtOzet);

                if (dtOzet.Rows.Count == 0)
                {
                    lblHareketOzet.Text = "Aranan kargo kaydı bulunamadı.";
                    dgvHareketler.DataSource = null;
                    if (bulunamazsaUyar)
                    {
                        MessageBox.Show("Girilen takip numarasına veya Kargo ID'ye ait kayıt bulunamadı.", "Kayıt Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                DataRow ozet = dtOzet.Rows[0];
                SqlCommand komut = new SqlCommand(
                    "SELECT h.HareketID, k.TakipNo, " +
                    "'KRG-' + CAST(YEAR(k.GonderimTarihi) AS VARCHAR(4)) + '-' + RIGHT('00000' + CAST(k.KargoID AS VARCHAR(10)), 5) AS SistemKodu, " +
                    "g.Ad + ' ' + g.Soyad AS Gonderici, a.Ad + ' ' + a.Soyad AS Alici, k.GuncelDurum, " +
                    "ISNULL(s.SubeAdi, N'-') AS Sube, " +
                    "ISNULL(kr.Ad + ' ' + kr.Soyad, CASE WHEN h.HareketID IS NULL THEN N'-' ELSE N'Şube İşlemi' END) AS Kurye, " +
                    "ISNULL(h.IslemDurumu, N'Hareket Yok') AS IslemDurumu, " +
                    "h.IslemTarihi, " +
                    "ISNULL(h.Aciklama, N'Henüz hareket kaydı girilmedi') AS Aciklama " +
                    "FROM Kargolar k " +
                    "INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID " +
                    "INNER JOIN Musteriler a ON k.AliciID = a.MusteriID " +
                    "LEFT JOIN KargoHareketleri h ON k.KargoID = h.KargoID " +
                    "LEFT JOIN Subeler s ON h.SubeID = s.SubeID " +
                    "LEFT JOIN Kuryeler kr ON h.KuryeID = kr.KuryeID " +
                    "WHERE k.KargoID = @id " +
                    "ORDER BY h.IslemTarihi ASC, h.HareketID ASC", baglanti);
                komut.Parameters.AddWithValue("@id", kargoId);

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lblHareketOzet.Text = string.Format(
                    "Takip No: {0}  (Kod: {1})   |   Gönderici: {2}   ->   Alıcı: {3}   |   Durum: {4}",
                    ozet["TakipNo"], ozet["SistemKodu"], ozet["Gonderici"], ozet["Alici"], ozet["GuncelDurum"]);

                dgvHareketler.DataSource = dt;
                if (dgvHareketler.Columns.Contains("HareketID"))
                    dgvHareketler.Columns["HareketID"].Visible = false;

                HareketKolonlariniAyarla();
            }
        }

        void HareketKolonlariniAyarla()
        {
            if (dgvHareketler.Columns.Contains("TakipNo"))
            {
                dgvHareketler.Columns["TakipNo"].HeaderText = "Takip No";
                dgvHareketler.Columns["TakipNo"].FillWeight = 105;
            }
            if (dgvHareketler.Columns.Contains("SistemKodu"))
            {
                dgvHareketler.Columns["SistemKodu"].HeaderText = "Sistem Kodu";
                dgvHareketler.Columns["SistemKodu"].FillWeight = 125;
            }
            if (dgvHareketler.Columns.Contains("Gonderici"))
            {
                dgvHareketler.Columns["Gonderici"].HeaderText = "Gönderici";
                dgvHareketler.Columns["Gonderici"].FillWeight = 95;
            }
            if (dgvHareketler.Columns.Contains("Alici"))
            {
                dgvHareketler.Columns["Alici"].HeaderText = "Alıcı";
                dgvHareketler.Columns["Alici"].FillWeight = 95;
            }
            if (dgvHareketler.Columns.Contains("GuncelDurum"))
            {
                dgvHareketler.Columns["GuncelDurum"].HeaderText = "Güncel Durum";
                dgvHareketler.Columns["GuncelDurum"].FillWeight = 85;
            }
            if (dgvHareketler.Columns.Contains("Sube"))
            {
                dgvHareketler.Columns["Sube"].HeaderText = "İşlem Şubesi";
                dgvHareketler.Columns["Sube"].FillWeight = 105;
            }
            if (dgvHareketler.Columns.Contains("Kurye"))
            {
                dgvHareketler.Columns["Kurye"].HeaderText = "Kurye";
                dgvHareketler.Columns["Kurye"].FillWeight = 85;
            }
            if (dgvHareketler.Columns.Contains("IslemDurumu"))
            {
                dgvHareketler.Columns["IslemDurumu"].HeaderText = "Hareket Durumu";
                dgvHareketler.Columns["IslemDurumu"].FillWeight = 85;
            }
            if (dgvHareketler.Columns.Contains("IslemTarihi"))
            {
                dgvHareketler.Columns["IslemTarihi"].HeaderText = "İşlem Tarihi";
                dgvHareketler.Columns["IslemTarihi"].FillWeight = 100;
            }
            if (dgvHareketler.Columns.Contains("Aciklama"))
            {
                dgvHareketler.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvHareketler.Columns["Aciklama"].FillWeight = 120;
            }
        }

        void TakipNoIleAra()
        {
            string aranan = txtHareketTakipAra.Text.Trim();
            if (aranan == "")
            {
                MessageBox.Show("Lütfen aramak için Takip No (ör. KRG-2026-00012) veya Kargo ID (ör. 12) giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHareketTakipAra.Focus();
                return;
            }

            int? ayristirilanId = IdAyristir(aranan);
            int bulunanId = -1;

            try
            {
                using (SqlConnection baglanti = Baglanti.Baglan())
                {
                    string sql = "SELECT TOP 1 k.KargoID FROM Kargolar k " +
                                 "WHERE UPPER(k.TakipNo) = UPPER(@arama) ";
                    if (ayristirilanId.HasValue)
                    {
                        sql += "OR k.KargoID = @kargoId ";
                    }
                    sql += "ORDER BY CASE WHEN UPPER(k.TakipNo) = UPPER(@arama) THEN 0 ELSE 1 END;";

                    SqlCommand cmd = new SqlCommand(sql, baglanti);
                    cmd.Parameters.AddWithValue("@arama", aranan);
                    if (ayristirilanId.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@kargoId", ayristirilanId.Value);
                    }

                    object sonuc = cmd.ExecuteScalar();
                    if (sonuc != null && sonuc != DBNull.Value)
                    {
                        bulunanId = Convert.ToInt32(sonuc);
                    }
                }

                if (bulunanId == -1)
                {
                    lblHareketOzet.Text = "Aranan takip numarasına veya ID'ye ait kargo kaydı bulunamadı.";
                    dgvHareketler.DataSource = null;
                    MessageBox.Show("'" + aranan + "' takip numarasına veya ID'ye ait kargo bulunamadı.", "Kayıt Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                hareketComboDegisimiKilidi = true;
                cmbHareketKargo.SelectedValue = bulunanId;
                hareketComboDegisimiKilidi = false;

                KargoHareketDetayYukle(bulunanId, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void SeciliTabloyuGetir()
        {
            string secim = cmbTabloSec.SelectedItem.ToString();
            string sql = "SELECT * FROM Musteriler";

            if (secim == "Müşteriler")
                sql = "SELECT MusteriID, Ad, Soyad, MusteriTipi, Eposta, Telefon, Il, Adres, KayitTarihi FROM Musteriler ORDER BY MusteriID DESC";
            else if (secim == "Şubeler")
                sql = "SELECT SubeID, SubeKodu, SubeAdi, Il, Ilce, Telefon, SubeEposta, AktifMi FROM Subeler";
            else if (secim == "Kuryeler")
                sql = "SELECT kr.KuryeID, kr.SicilNo, kr.Ad, kr.Soyad, s.SubeAdi, ar.Plaka, kr.Telefon, kr.Maas FROM Kuryeler kr INNER JOIN Subeler s ON kr.SubeID = s.SubeID LEFT JOIN Araclar ar ON kr.AracID = ar.AracID";
            else if (secim == "Araçlar")
                sql = "SELECT a.AracID, a.Plaka, a.AracTipi, a.KapasiteKg, a.ModelYili, s.SubeAdi FROM Araclar a INNER JOIN Subeler s ON a.SubeID = s.SubeID";
            else if (secim == "Ödemeler")
                sql = "SELECT o.OdemeID, k.TakipNo, o.OdemeTuru, o.OdemeYontemi, o.TabanUcret, o.IndirimTutari, o.KdvOrani, o.ToplamTutar, o.OdemeTarihi FROM Odemeler o INNER JOIN Kargolar k ON o.KargoID = k.KargoID ORDER BY o.OdemeID DESC";

            SqlConnection baglanti = Baglanti.Baglan();
            SqlDataAdapter da = new SqlDataAdapter(sql, baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            baglanti.Close();

            dgvTablo.DataSource = dt;
            groupBox3.Enabled = (secim == "Müşteriler");
        }

        void Temizle()
        {
            seciliKargoId = -1;
            txtTakipNo.ReadOnly = false;
            txtTakipNo.Clear();
            txtAgirlik.Text = "5";
            txtDesi.Text = "8";
            txtMesafe.Text = "350";
            cmbGonderiTipi.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
            dtpTahminiTeslim.Value = DateTime.Today.AddDays(2);
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            KargolariListele();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            cmbAramaTuru.SelectedIndex = 0;
            cmbDurumAra.SelectedIndex = 0;
            cmbTipAra.SelectedIndex = 0;
            cmbSirala.SelectedIndex = 0;
            chkKgAralik.Checked = false;
            chkTarihAralik.Checked = false;
            KargolariListele();
        }

        void KaydaGit(int satirIndeksi)
        {
            if (dgvKargolar.Rows.Count == 0)
            {
                lblKayitSayac.Text = "0 / 0";
                return;
            }

            if (satirIndeksi < 0) satirIndeksi = 0;
            if (satirIndeksi >= dgvKargolar.Rows.Count) satirIndeksi = dgvKargolar.Rows.Count - 1;

            seciliSatirIndex = satirIndeksi;
            dgvKargolar.ClearSelection();
            dgvKargolar.Rows[seciliSatirIndex].Selected = true;
            if (dgvKargolar.Columns.Contains("TakipNo"))
            {
                dgvKargolar.CurrentCell = dgvKargolar.Rows[seciliSatirIndex].Cells["TakipNo"];
            }
            SatiriFormaYukle(seciliSatirIndex);
            lblKayitSayac.Text = (seciliSatirIndex + 1) + " / " + dgvKargolar.Rows.Count;
        }

        void SatiriFormaYukle(int satirIndeksi)
        {
            if (satirIndeksi < 0 || satirIndeksi >= dgvKargolar.Rows.Count) return;

            DataGridViewRow satir = dgvKargolar.Rows[satirIndeksi];
            seciliKargoId = Convert.ToInt32(satir.Cells["KargoID"].Value);
            txtTakipNo.Text = satir.Cells["TakipNo"].Value.ToString();
            txtTakipNo.ReadOnly = true;
            cmbGonderici.SelectedValue = Convert.ToInt32(satir.Cells["GondericiID"].Value);
            cmbAlici.SelectedValue = Convert.ToInt32(satir.Cells["AliciID"].Value);
            cmbCikisSube.SelectedValue = Convert.ToInt32(satir.Cells["CikisSubeID"].Value);
            cmbVarisSube.SelectedValue = Convert.ToInt32(satir.Cells["VarisSubeID"].Value);
            cmbGonderiTipi.SelectedItem = satir.Cells["GonderiTipi"].Value.ToString();
            txtAgirlik.Text = satir.Cells["AgirlikKg"].Value.ToString();
            txtDesi.Text = satir.Cells["Desi"].Value.ToString();
            txtMesafe.Text = satir.Cells["MesafeKm"].Value.ToString();
            cmbDurum.SelectedItem = satir.Cells["GuncelDurum"].Value.ToString();
            dtpTahminiTeslim.Value = Convert.ToDateTime(satir.Cells["TahminiTeslimTarihi"].Value);
        }

        private void btnIlkKayit_Click(object sender, EventArgs e)
        {
            KaydaGit(0);
        }

        private void btnOncekiKayit_Click(object sender, EventArgs e)
        {
            KaydaGit(seciliSatirIndex - 1);
        }

        private void btnSonrakiKayit_Click(object sender, EventArgs e)
        {
            KaydaGit(seciliSatirIndex + 1);
        }

        private void btnSonKayit_Click(object sender, EventArgs e)
        {
            KaydaGit(dgvKargolar.Rows.Count - 1);
        }

        private void dgvKargolar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            seciliSatirIndex = e.RowIndex;
            SatiriFormaYukle(seciliSatirIndex);
            lblKayitSayac.Text = (seciliSatirIndex + 1) + " / " + dgvKargolar.Rows.Count;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbGonderici.SelectedValue.ToString() == cmbAlici.SelectedValue.ToString())
            {
                MessageBox.Show("Gönderici ve alıcı aynı müşteri olamaz.");
                return;
            }

            try
            {
                decimal agirlik = KargoHesaplayici.OndalikCevir(txtAgirlik.Text, 0);
                decimal desi = KargoHesaplayici.OndalikCevir(txtDesi.Text, 0);
                int mesafe = Convert.ToInt32(txtMesafe.Text);
                if (agirlik <= 0 || desi <= 0 || mesafe <= 0)
                {
                    MessageBox.Show("Ağırlık, desi ve mesafe 0'dan büyük olmalıdır.");
                    return;
                }
                string durum = cmbDurum.SelectedItem.ToString();
                string girilenTakip = txtTakipNo.Text.Trim();
                bool otomatikTakip = (girilenTakip == "");

                int yeniId = 0;
                string kesinTakipNo = girilenTakip;

                using (SqlConnection baglanti = Baglanti.Baglan())
                using (SqlTransaction islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        string ilkTakipDegeri = otomatikTakip
                            ? "TMP-" + Guid.NewGuid().ToString("N").Substring(0, 15)
                            : girilenTakip;

                        string sql = "INSERT INTO Kargolar (TakipNo, GondericiID, AliciID, CikisSubeID, VarisSubeID, GonderiTipi, AgirlikKg, Desi, MesafeKm, TahminiTeslimTarihi, TeslimTarihi, GuncelDurum) " +
                                     "VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12); SELECT SCOPE_IDENTITY();";

                        SqlCommand komut = new SqlCommand(sql, baglanti, islem);
                        komut.Parameters.AddWithValue("@p1", ilkTakipDegeri);
                        komut.Parameters.AddWithValue("@p2", cmbGonderici.SelectedValue);
                        komut.Parameters.AddWithValue("@p3", cmbAlici.SelectedValue);
                        komut.Parameters.AddWithValue("@p4", cmbCikisSube.SelectedValue);
                        komut.Parameters.AddWithValue("@p5", cmbVarisSube.SelectedValue);
                        komut.Parameters.AddWithValue("@p6", cmbGonderiTipi.SelectedItem.ToString());
                        komut.Parameters.AddWithValue("@p7", agirlik);
                        komut.Parameters.AddWithValue("@p8", desi);
                        komut.Parameters.AddWithValue("@p9", mesafe);
                        komut.Parameters.AddWithValue("@p10", dtpTahminiTeslim.Value.Date);
                        if (durum == "Teslim Edildi")
                            komut.Parameters.AddWithValue("@p11", DateTime.Now);
                        else
                            komut.Parameters.AddWithValue("@p11", DBNull.Value);
                        komut.Parameters.AddWithValue("@p12", durum);

                        yeniId = Convert.ToInt32(komut.ExecuteScalar());

                        if (otomatikTakip)
                        {
                            kesinTakipNo = DinamikTakipKoduOlustur(yeniId, DateTime.Now.Year);
                            SqlCommand cmdTakipGuncelle = new SqlCommand(
                                "UPDATE Kargolar SET TakipNo = @takip WHERE KargoID = @id", baglanti, islem);
                            cmdTakipGuncelle.Parameters.AddWithValue("@takip", kesinTakipNo);
                            cmdTakipGuncelle.Parameters.AddWithValue("@id", yeniId);
                            cmdTakipGuncelle.ExecuteNonQuery();
                        }

                        // Ödeme tablosuna da varsayılan kayıt ekle
                        decimal tabanUcret = KargoHesaplayici.TabanUcretHesapla(
                            agirlik, desi, mesafe, cmbGonderiTipi.SelectedItem.ToString(), false, false, false);
                        decimal toplam = KargoHesaplayici.KdvDahilHesapla(tabanUcret, 20m);
                        SqlCommand cmdOdeme = new SqlCommand(
                            "INSERT INTO Odemeler (KargoID, OdemeTuru, OdemeYontemi, TabanUcret, ToplamTutar) VALUES (@id, N'Gönderici Ödemeli', N'Nakit', @taban, @toplam)", baglanti, islem);
                        cmdOdeme.Parameters.AddWithValue("@id", yeniId);
                        cmdOdeme.Parameters.AddWithValue("@taban", tabanUcret);
                        cmdOdeme.Parameters.AddWithValue("@toplam", toplam);
                        cmdOdeme.ExecuteNonQuery();

                        islem.Commit();
                    }
                    catch
                    {
                        islem.Rollback();
                        throw;
                    }
                }

                string sistemKodu = DinamikTakipKoduOlustur(yeniId, DateTime.Now.Year);
                string bilgiMesaji = "Kargo başarıyla eklendi.\nKargo ID: " + yeniId + "\nTakip Numarası: " + kesinTakipNo;
                if (!otomatikTakip && !string.Equals(kesinTakipNo, sistemKodu, StringComparison.OrdinalIgnoreCase))
                {
                    bilgiMesaji += "\nSistem ID Kodu: " + sistemKodu;
                }

                MessageBox.Show(bilgiMesaji, "Kargo Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                KargolariListele();
                HareketKargolariDoldur();
                IstatistikleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKargoId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir kargo seçin.");
                return;
            }
            if (cmbGonderici.SelectedValue.ToString() == cmbAlici.SelectedValue.ToString())
            {
                MessageBox.Show("Gönderici ve alıcı aynı müşteri olamaz.");
                return;
            }

            try
            {
                decimal agirlik = KargoHesaplayici.OndalikCevir(txtAgirlik.Text, 0);
                decimal desi = KargoHesaplayici.OndalikCevir(txtDesi.Text, 0);
                int mesafe = Convert.ToInt32(txtMesafe.Text);
                if (agirlik <= 0 || desi <= 0 || mesafe <= 0)
                {
                    MessageBox.Show("Ağırlık, desi ve mesafe 0'dan büyük olmalıdır.");
                    return;
                }
                string durum = cmbDurum.SelectedItem.ToString();

                SqlConnection baglanti = Baglanti.Baglan();
                string sql = "UPDATE Kargolar SET GondericiID=@p1, AliciID=@p2, CikisSubeID=@p3, VarisSubeID=@p4, " +
                             "GonderiTipi=@p5, AgirlikKg=@p6, Desi=@p7, MesafeKm=@p8, TahminiTeslimTarihi=@p9, GuncelDurum=@p10, " +
                             "TeslimTarihi = CASE WHEN @p10 = N'Teslim Edildi' THEN GETDATE() ELSE NULL END " +
                             "WHERE KargoID=@id";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@p1", cmbGonderici.SelectedValue);
                komut.Parameters.AddWithValue("@p2", cmbAlici.SelectedValue);
                komut.Parameters.AddWithValue("@p3", cmbCikisSube.SelectedValue);
                komut.Parameters.AddWithValue("@p4", cmbVarisSube.SelectedValue);
                komut.Parameters.AddWithValue("@p5", cmbGonderiTipi.SelectedItem.ToString());
                komut.Parameters.AddWithValue("@p6", agirlik);
                komut.Parameters.AddWithValue("@p7", desi);
                komut.Parameters.AddWithValue("@p8", mesafe);
                komut.Parameters.AddWithValue("@p9", dtpTahminiTeslim.Value.Date);
                komut.Parameters.AddWithValue("@p10", durum);
                komut.Parameters.AddWithValue("@id", seciliKargoId);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Kargo bilgileri güncellendi.");
                Temizle();
                KargolariListele();
                HareketKargolariDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKargoId == -1)
            {
                MessageBox.Show("Silmek için tablodan bir kargo seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili kargoyu silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            try
            {
                SqlConnection baglanti = Baglanti.Baglan();

                // Önce yabancı anahtarla bağlı kayıtları siliyoruz
                SqlCommand cmd1 = new SqlCommand("DELETE FROM Odemeler WHERE KargoID=@id", baglanti);
                cmd1.Parameters.AddWithValue("@id", seciliKargoId);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand("DELETE FROM KargoHareketleri WHERE KargoID=@id", baglanti);
                cmd2.Parameters.AddWithValue("@id", seciliKargoId);
                cmd2.ExecuteNonQuery();

                SqlCommand cmd3 = new SqlCommand("DELETE FROM Kargolar WHERE KargoID=@id", baglanti);
                cmd3.Parameters.AddWithValue("@id", seciliKargoId);
                cmd3.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Kargo silindi.");
                Temizle();
                KargolariListele();
                HareketKargolariDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void cmbHareketKargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hareketComboDegisimiKilidi) return;
            HareketleriListele();
        }

        private void btnHareketGetir_Click(object sender, EventArgs e)
        {
            HareketleriListele();
        }

        private void btnHareketTakipAra_Click(object sender, EventArgs e)
        {
            TakipNoIleAra();
        }

        private void txtHareketTakipAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TakipNoIleAra();
            }
        }

        private void btnHareketEkle_Click(object sender, EventArgs e)
        {
            if (cmbHareketKargo.SelectedValue == null) return;

            try
            {
                int kargoId = Convert.ToInt32(cmbHareketKargo.SelectedValue);
                string durum = cmbHareketDurum.SelectedItem.ToString();

                SqlConnection baglanti = Baglanti.Baglan();
                SqlCommand komut = new SqlCommand(
                    "INSERT INTO KargoHareketleri (KargoID, SubeID, KuryeID, IslemDurumu, Aciklama) VALUES (@p1, @p2, @p3, @p4, @p5)", baglanti);
                komut.Parameters.AddWithValue("@p1", kargoId);
                komut.Parameters.AddWithValue("@p2", cmbHareketSube.SelectedValue);
                if (cmbHareketKurye.SelectedValue == null || cmbHareketKurye.SelectedValue == DBNull.Value)
                    komut.Parameters.AddWithValue("@p3", DBNull.Value);
                else
                    komut.Parameters.AddWithValue("@p3", cmbHareketKurye.SelectedValue);
                komut.Parameters.AddWithValue("@p4", durum);
                komut.Parameters.AddWithValue("@p5", txtHareketAciklama.Text.Trim());
                komut.ExecuteNonQuery();

                if (chkDurumGuncelle.Checked)
                {
                    SqlCommand cmdGuncelle = new SqlCommand(
                        "UPDATE Kargolar SET GuncelDurum=@durum, TeslimTarihi = CASE WHEN @durum = N'Teslim Edildi' THEN GETDATE() ELSE TeslimTarihi END WHERE KargoID=@id", baglanti);
                    cmdGuncelle.Parameters.AddWithValue("@durum", durum);
                    cmdGuncelle.Parameters.AddWithValue("@id", kargoId);
                    cmdGuncelle.ExecuteNonQuery();
                }

                baglanti.Close();

                txtHareketAciklama.Clear();
                MessageBox.Show("Hareket eklendi.");
                HareketleriListele();
                KargolariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void cmbTabloSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeciliTabloyuGetir();
        }

        private void btnTabloGetir_Click(object sender, EventArgs e)
        {
            SeciliTabloyuGetir();
        }

        private void dgvTablo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (cmbTabloSec.SelectedItem.ToString() != "Müşteriler") return;

            DataGridViewRow satir = dgvTablo.Rows[e.RowIndex];
            seciliMusteriId = Convert.ToInt32(satir.Cells["MusteriID"].Value);
            txtMusAd.Text = satir.Cells["Ad"].Value.ToString();
            txtMusSoyad.Text = satir.Cells["Soyad"].Value.ToString();
            cmbMusTip.SelectedItem = satir.Cells["MusteriTipi"].Value.ToString();
            txtMusEposta.Text = satir.Cells["Eposta"].Value.ToString();
            txtMusTel.Text = satir.Cells["Telefon"].Value.ToString();
            txtMusIl.Text = satir.Cells["Il"].Value.ToString();
            txtMusAdres.Text = satir.Cells["Adres"].Value.ToString();
        }

        private void btnMusEkle_Click(object sender, EventArgs e)
        {
            if (txtMusAd.Text.Trim() == "" || txtMusEposta.Text.Trim() == "")
            {
                MessageBox.Show("Ad ve e-posta alanları boş olamaz.");
                return;
            }

            try
            {
                SqlConnection baglanti = Baglanti.Baglan();
                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Musteriler (Ad, Soyad, MusteriTipi, Eposta, Telefon, Il, Adres) VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7)", baglanti);
                komut.Parameters.AddWithValue("@p1", txtMusAd.Text.Trim());
                komut.Parameters.AddWithValue("@p2", txtMusSoyad.Text.Trim());
                komut.Parameters.AddWithValue("@p3", cmbMusTip.SelectedItem.ToString());
                komut.Parameters.AddWithValue("@p4", txtMusEposta.Text.Trim());
                komut.Parameters.AddWithValue("@p5", txtMusTel.Text.Trim());
                komut.Parameters.AddWithValue("@p6", txtMusIl.Text.Trim());
                komut.Parameters.AddWithValue("@p7", txtMusAdres.Text.Trim());
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Müşteri eklendi.");
                MusteriTemizle();
                SeciliTabloyuGetir();
                MusterileriComboDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnMusGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == -1)
            {
                MessageBox.Show("Önce listeden bir müşteri seçin.");
                return;
            }

            try
            {
                SqlConnection baglanti = Baglanti.Baglan();
                SqlCommand komut = new SqlCommand(
                    "UPDATE Musteriler SET Ad=@p1, Soyad=@p2, MusteriTipi=@p3, Eposta=@p4, Telefon=@p5, Il=@p6, Adres=@p7 WHERE MusteriID=@id", baglanti);
                komut.Parameters.AddWithValue("@p1", txtMusAd.Text.Trim());
                komut.Parameters.AddWithValue("@p2", txtMusSoyad.Text.Trim());
                komut.Parameters.AddWithValue("@p3", cmbMusTip.SelectedItem.ToString());
                komut.Parameters.AddWithValue("@p4", txtMusEposta.Text.Trim());
                komut.Parameters.AddWithValue("@p5", txtMusTel.Text.Trim());
                komut.Parameters.AddWithValue("@p6", txtMusIl.Text.Trim());
                komut.Parameters.AddWithValue("@p7", txtMusAdres.Text.Trim());
                komut.Parameters.AddWithValue("@id", seciliMusteriId);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Müşteri güncellendi.");
                MusteriTemizle();
                SeciliTabloyuGetir();
                MusterileriComboDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnMusTemizle_Click(object sender, EventArgs e)
        {
            MusteriTemizle();
        }

        void MusteriTemizle()
        {
            seciliMusteriId = -1;
            txtMusAd.Clear();
            txtMusSoyad.Clear();
            cmbMusTip.SelectedIndex = 0;
            txtMusEposta.Clear();
            txtMusTel.Clear();
            txtMusIl.Clear();
            txtMusAdres.Clear();
        }

        private void cmbSorguSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSorguSec.SelectedIndex >= 0)
            {
                txtSqlKod.Text = sorguKodlari[cmbSorguSec.SelectedIndex];
            }
        }

        private void btnSorguCalistir_Click(object sender, EventArgs e)
        {
            if (txtSqlKod.Text.Trim() == "") return;

            try
            {
                SqlConnection baglanti = Baglanti.Baglan();
                SqlDataAdapter da = new SqlDataAdapter(txtSqlKod.Text, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                baglanti.Close();

                dgvSorgu.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorgu hatası: " + ex.Message);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabIstatistikler)
            {
                IstatistikleriYukle();
            }
        }

        private void btnIstatistikYenile_Click(object sender, EventArgs e)
        {
            IstatistikleriYukle();
        }

        void IstatistikleriYukle()
        {
            try
            {
                using (SqlConnection baglanti = Baglanti.Baglan())
                {
                    // 1. Kargo sayıları (Toplam, Yolda/Dağıtımda, Teslim Edilen)
                    string sqlKargoOzet =
                        "SELECT " +
                        "COUNT(*) AS ToplamKargo, " +
                        "ISNULL(SUM(CASE WHEN GuncelDurum IN (N'Transferde', N'Dağıtımda') THEN 1 ELSE 0 END), 0) AS YoldaDagitimaCikan, " +
                        "ISNULL(SUM(CASE WHEN GuncelDurum = N'Transferde' THEN 1 ELSE 0 END), 0) AS TransferdeSayisi, " +
                        "ISNULL(SUM(CASE WHEN GuncelDurum = N'Dağıtımda' THEN 1 ELSE 0 END), 0) AS DagitimdaSayisi, " +
                        "ISNULL(SUM(CASE WHEN GuncelDurum = N'Kabul Edildi' THEN 1 ELSE 0 END), 0) AS KabulSayisi, " +
                        "ISNULL(SUM(CASE WHEN GuncelDurum = N'Teslim Edildi' THEN 1 ELSE 0 END), 0) AS TeslimEdilen, " +
                        "ISNULL(SUM(CASE WHEN GuncelDurum = N'İade' THEN 1 ELSE 0 END), 0) AS IadeSayisi " +
                        "FROM Kargolar;";

                    SqlDataAdapter daKargo = new SqlDataAdapter(sqlKargoOzet, baglanti);
                    DataTable dtKargo = new DataTable();
                    daKargo.Fill(dtKargo);

                    if (dtKargo.Rows.Count > 0)
                    {
                        DataRow r = dtKargo.Rows[0];
                        int toplam = Convert.ToInt32(r["ToplamKargo"]);
                        int yolda = Convert.ToInt32(r["YoldaDagitimaCikan"]);
                        int transferde = Convert.ToInt32(r["TransferdeSayisi"]);
                        int dagitimda = Convert.ToInt32(r["DagitimdaSayisi"]);
                        int kabul = Convert.ToInt32(r["KabulSayisi"]);
                        int teslim = Convert.ToInt32(r["TeslimEdilen"]);
                        int iade = Convert.ToInt32(r["IadeSayisi"]);
                        double basariOrani = toplam > 0 ? Math.Round((teslim * 100.0) / toplam, 1) : 0;

                        lblKartToplamKargoDeger.Text = toplam.ToString();
                        lblKartToplamKargoAlt.Text = "Kabul: " + kabul + "  |  İade: " + iade;

                        lblKartYoldaDeger.Text = yolda.ToString();
                        lblKartYoldaAlt.Text = "Transferde: " + transferde + "  |  Dağıtımda: " + dagitimda;

                        lblKartTeslimDeger.Text = teslim.ToString();
                        lblKartTeslimAlt.Text = "Teslim Oranı: %" + basariOrani.ToString("0.#", CultureInfo.GetCultureInfo("tr-TR"));
                    }

                    // 2. Müşteri sayıları (Bireysel ve Kurumsal kırılımıyla)
                    string sqlMusteriOzet =
                        "SELECT " +
                        "COUNT(*) AS ToplamMusteri, " +
                        "ISNULL(SUM(CASE WHEN MusteriTipi = N'Bireysel' THEN 1 ELSE 0 END), 0) AS BireyselSayisi, " +
                        "ISNULL(SUM(CASE WHEN MusteriTipi = N'Kurumsal' THEN 1 ELSE 0 END), 0) AS KurumsalSayisi " +
                        "FROM Musteriler;";

                    SqlDataAdapter daMusteri = new SqlDataAdapter(sqlMusteriOzet, baglanti);
                    DataTable dtMusteri = new DataTable();
                    daMusteri.Fill(dtMusteri);

                    if (dtMusteri.Rows.Count > 0)
                    {
                        DataRow r = dtMusteri.Rows[0];
                        lblKartMusteriDeger.Text = r["ToplamMusteri"].ToString();
                        lblKartMusteriAlt.Text = "Bireysel: " + r["BireyselSayisi"] + "  |  Kurumsal: " + r["KurumsalSayisi"];
                    }

                    // 3. Toplam Ciro (Odemeler.ToplamTutar)
                    string sqlCiro =
                        "SELECT ISNULL(SUM(ToplamTutar), 0) AS ToplamCiro, COUNT(*) AS OdemeAdedi FROM Odemeler;";

                    SqlDataAdapter daCiro = new SqlDataAdapter(sqlCiro, baglanti);
                    DataTable dtCiro = new DataTable();
                    daCiro.Fill(dtCiro);

                    if (dtCiro.Rows.Count > 0)
                    {
                        decimal ciro = Convert.ToDecimal(dtCiro.Rows[0]["ToplamCiro"]);
                        int odemeAdedi = Convert.ToInt32(dtCiro.Rows[0]["OdemeAdedi"]);
                        lblKartCiroDeger.Text = ciro.ToString("N2", CultureInfo.GetCultureInfo("tr-TR")) + " TL";
                        lblKartCiroAlt.Text = odemeAdedi + " Ödeme Kaydı";
                    }

                    // 4. GROUP BY: En Çok Gönderim Yapılan İller
                    string sqlIlRapor =
                        "SELECT s.Il AS [İl], COUNT(k.KargoID) AS [Gönderim Sayısı], " +
                        "ISNULL(SUM(k.AgirlikKg), 0) AS [Toplam Ağırlık (Kg)] " +
                        "FROM Kargolar k " +
                        "INNER JOIN Subeler s ON k.CikisSubeID = s.SubeID " +
                        "GROUP BY s.Il " +
                        "ORDER BY [Gönderim Sayısı] DESC, s.Il ASC;";

                    SqlDataAdapter daIl = new SqlDataAdapter(sqlIlRapor, baglanti);
                    DataTable dtIl = new DataTable();
                    daIl.Fill(dtIl);
                    dgvIlIstatistik.DataSource = dtIl;

                    // 5. GROUP BY: Şube Bazlı Kargo Sayıları
                    string sqlSubeRapor =
                        "SELECT s.SubeKodu AS [Şube Kodu], s.SubeAdi AS [Şube Adı], s.Il AS [İl], " +
                        "COUNT(k.KargoID) AS [Çıkış Kargosu], " +
                        "(SELECT COUNT(*) FROM Kargolar k2 WHERE k2.VarisSubeID = s.SubeID) AS [Varış Kargosu] " +
                        "FROM Subeler s " +
                        "LEFT JOIN Kargolar k ON s.SubeID = k.CikisSubeID " +
                        "GROUP BY s.SubeID, s.SubeKodu, s.SubeAdi, s.Il " +
                        "ORDER BY [Çıkış Kargosu] DESC, [Varış Kargosu] DESC, s.SubeAdi ASC;";

                    SqlDataAdapter daSube = new SqlDataAdapter(sqlSubeRapor, baglanti);
                    DataTable dtSube = new DataTable();
                    daSube.Fill(dtSube);
                    dgvSubeIstatistik.DataSource = dtSube;

                    if (dgvSubeIstatistik.Columns.Contains("Şube Kodu"))
                        dgvSubeIstatistik.Columns["Şube Kodu"].FillWeight = 110;
                    if (dgvSubeIstatistik.Columns.Contains("Şube Adı"))
                        dgvSubeIstatistik.Columns["Şube Adı"].FillWeight = 175;
                    if (dgvSubeIstatistik.Columns.Contains("İl"))
                        dgvSubeIstatistik.Columns["İl"].FillWeight = 75;
                    if (dgvSubeIstatistik.Columns.Contains("Çıkış Kargosu"))
                        dgvSubeIstatistik.Columns["Çıkış Kargosu"].FillWeight = 75;
                    if (dgvSubeIstatistik.Columns.Contains("Varış Kargosu"))
                        dgvSubeIstatistik.Columns["Varış Kargosu"].FillWeight = 75;
                }

                lblSonGuncelleme.Text = "Son Güncelleme: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show("İstatistikler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuAnaSayfa_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabKargolar;
        }

        private void mnuHareketler_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabHareketler;
        }

        private void mnuMusteriler_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabListeler;
        }

        private void mnuIstatistikler_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabIstatistikler;
        }

        private void mnuKuryeArac_Click(object sender, EventArgs e)
        {
            using (KuryeAracForm frm = new KuryeAracForm())
            {
                frm.ShowDialog(this);
            }
            KuryeleriComboDoldur();
            SeciliTabloyuGetir();
        }

        private void mnuUcretHesapla_Click(object sender, EventArgs e)
        {
            using (UcretHesaplaForm frm = new UcretHesaplaForm(
                txtAgirlik.Text,
                txtDesi.Text,
                txtMesafe.Text,
                cmbGonderiTipi.SelectedItem != null ? cmbGonderiTipi.SelectedItem.ToString() : "Standart"))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    txtAgirlik.Text = frm.SecilenAgirlik.ToString(CultureInfo.GetCultureInfo("tr-TR"));
                    txtDesi.Text = frm.SecilenDesi.ToString(CultureInfo.GetCultureInfo("tr-TR"));
                    txtMesafe.Text = frm.SecilenMesafe.ToString();
                    if (cmbGonderiTipi.Items.Contains(frm.SecilenGonderiTipi))
                    {
                        cmbGonderiTipi.SelectedItem = frm.SecilenGonderiTipi;
                    }
                    tabControl1.SelectedTab = tabKargolar;
                }
            }
        }

        private void mnuListViewRapor_Click(object sender, EventArgs e)
        {
            using (RaporListViewForm frm = new RaporListViewForm())
            {
                frm.ShowDialog(this);
            }
        }

        private void mnuHakkinda_Click(object sender, EventArgs e)
        {
            using (HakkindaForm frm = new HakkindaForm())
            {
                frm.ShowDialog(this);
            }
        }
    }
}
