using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KargoTakipApp
{
    public partial class KuryeAracForm : Form
    {
        int seciliKuryeId = -1;
        int seciliSatirIndex = -1;

        public KuryeAracForm()
        {
            InitializeComponent();
        }

        private void KuryeAracForm_Load(object sender, EventArgs e)
        {
            cmbSirala.Items.Clear();
            cmbSirala.Items.Add("Sicil No (Artan)");
            cmbSirala.Items.Add("Maaş (Azalan)");
            cmbSirala.Items.Add("Ad Soyad (A-Z)");
            cmbSirala.SelectedIndex = 0;

            SubeleriDoldur();
            AraclariDoldur();
            KuryeleriListele();
        }

        void SubeleriDoldur()
        {
            using (SqlConnection baglanti = Baglanti.Baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT SubeID, SubeAdi FROM Subeler ORDER BY SubeAdi", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbSube.DisplayMember = "SubeAdi";
                cmbSube.ValueMember = "SubeID";
                cmbSube.DataSource = dt.Copy();

                DataTable dtFiltre = new DataTable();
                dtFiltre.Columns.Add("SubeID", typeof(int));
                dtFiltre.Columns.Add("SubeAdi", typeof(string));
                dtFiltre.Rows.Add(0, "Tüm Şubeler");
                foreach (DataRow row in dt.Rows)
                {
                    dtFiltre.Rows.Add(row["SubeID"], row["SubeAdi"]);
                }
                cmbSubeFiltre.DisplayMember = "SubeAdi";
                cmbSubeFiltre.ValueMember = "SubeID";
                cmbSubeFiltre.DataSource = dtFiltre;
            }
        }

        void AraclariDoldur()
        {
            using (SqlConnection baglanti = Baglanti.Baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT a.AracID, a.Plaka + ' (' + a.AracTipi + ' - ' + s.SubeAdi + ')' AS Bilgi " +
                    "FROM Araclar a INNER JOIN Subeler s ON a.SubeID = s.SubeID ORDER BY a.Plaka", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbArac.DisplayMember = "Bilgi";
                cmbArac.ValueMember = "AracID";
                cmbArac.DataSource = dt;
            }
        }

        void KuryeleriListele()
        {
            using (SqlConnection baglanti = Baglanti.Baglan())
            {
                string sql = "SELECT kr.KuryeID, kr.SicilNo, kr.Ad, kr.Soyad, s.SubeAdi, " +
                             "ISNULL(ar.Plaka, N'Yaya (Araç Yok)') AS Plaka, kr.Telefon, kr.Maas, kr.IseGirisTarihi, " +
                             "kr.SubeID, kr.AracID " +
                             "FROM Kuryeler kr " +
                             "INNER JOIN Subeler s ON kr.SubeID = s.SubeID " +
                             "LEFT JOIN Araclar ar ON kr.AracID = ar.AracID WHERE 1=1 ";

                if (txtAra.Text.Trim() != "")
                {
                    sql += "AND (kr.SicilNo LIKE @ara OR kr.Ad + ' ' + kr.Soyad LIKE @ara) ";
                }
                if (cmbSubeFiltre.SelectedValue != null && !(cmbSubeFiltre.SelectedValue is DataRowView))
                {
                    int subeId = Convert.ToInt32(cmbSubeFiltre.SelectedValue);
                    if (subeId > 0)
                        sql += "AND kr.SubeID = @subeId ";
                }

                string siralama = cmbSirala.SelectedItem != null ? cmbSirala.SelectedItem.ToString() : "Sicil No (Artan)";
                if (siralama == "Maaş (Azalan)")
                    sql += "ORDER BY kr.Maas DESC";
                else if (siralama == "Ad Soyad (A-Z)")
                    sql += "ORDER BY kr.Ad ASC, kr.Soyad ASC";
                else
                    sql += "ORDER BY kr.SicilNo ASC";

                SqlCommand cmd = new SqlCommand(sql, baglanti);
                if (txtAra.Text.Trim() != "")
                    cmd.Parameters.AddWithValue("@ara", "%" + txtAra.Text.Trim() + "%");
                if (cmbSubeFiltre.SelectedValue != null && !(cmbSubeFiltre.SelectedValue is DataRowView))
                {
                    int subeId = Convert.ToInt32(cmbSubeFiltre.SelectedValue);
                    if (subeId > 0)
                        cmd.Parameters.AddWithValue("@subeId", subeId);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKuryeler.DataSource = dt;
                if (dgvKuryeler.Columns.Contains("KuryeID")) dgvKuryeler.Columns["KuryeID"].Visible = false;
                if (dgvKuryeler.Columns.Contains("SubeID")) dgvKuryeler.Columns["SubeID"].Visible = false;
                if (dgvKuryeler.Columns.Contains("AracID")) dgvKuryeler.Columns["AracID"].Visible = false;

                if (dgvKuryeler.Rows.Count > 0)
                {
                    seciliSatirIndex = 0;
                    lblSayac.Text = "1 / " + dgvKuryeler.Rows.Count;
                }
                else
                {
                    seciliSatirIndex = -1;
                    lblSayac.Text = "0 / 0";
                }
            }
        }

        void SatirYukle(int index)
        {
            if (index < 0 || index >= dgvKuryeler.Rows.Count) return;

            seciliSatirIndex = index;
            dgvKuryeler.ClearSelection();
            dgvKuryeler.Rows[index].Selected = true;

            DataGridViewRow satir = dgvKuryeler.Rows[index];
            seciliKuryeId = Convert.ToInt32(satir.Cells["KuryeID"].Value);
            txtSicilNo.Text = satir.Cells["SicilNo"].Value.ToString();
            txtAd.Text = satir.Cells["Ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
            txtMaas.Text = satir.Cells["Maas"].Value.ToString();
            cmbSube.SelectedValue = Convert.ToInt32(satir.Cells["SubeID"].Value);
            dtpIseGiris.Value = Convert.ToDateTime(satir.Cells["IseGirisTarihi"].Value);

            if (satir.Cells["AracID"].Value == DBNull.Value)
            {
                rdbYaya.Checked = true;
            }
            else
            {
                rdbAracli.Checked = true;
                cmbArac.SelectedValue = Convert.ToInt32(satir.Cells["AracID"].Value);
            }
            lblSayac.Text = (index + 1) + " / " + dgvKuryeler.Rows.Count;
        }

        private void rdbCalismaTipi_CheckedChanged(object sender, EventArgs e)
        {
            pnlAracSecim.Visible = rdbAracli.Checked;
        }

        private void dgvKuryeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) SatirYukle(e.RowIndex);
        }

        private void btnIlk_Click(object sender, EventArgs e) { SatirYukle(0); }
        private void btnOnceki_Click(object sender, EventArgs e) { SatirYukle(Math.Max(0, seciliSatirIndex - 1)); }
        private void btnSonraki_Click(object sender, EventArgs e) { SatirYukle(Math.Min(dgvKuryeler.Rows.Count - 1, seciliSatirIndex + 1)); }
        private void btnSon_Click(object sender, EventArgs e) { SatirYukle(dgvKuryeler.Rows.Count - 1); }

        private void btnAra_Click(object sender, EventArgs e) { KuryeleriListele(); }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            cmbSubeFiltre.SelectedIndex = 0;
            cmbSirala.SelectedIndex = 0;
            KuryeleriListele();
        }

        void Temizle()
        {
            seciliKuryeId = -1;
            txtSicilNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtMaas.Text = "26000";
            rdbAracli.Checked = true;
            dtpIseGiris.Value = DateTime.Today;
        }

        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }
        private void btnKapat_Click(object sender, EventArgs e) { Close(); }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtSicilNo.Text.Trim() == "" || txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "")
            {
                MessageBox.Show("Sicil No, Ad ve Soyad alanları zorunludur.");
                return;
            }

            try
            {
                decimal maas = KargoHesaplayici.OndalikCevir(txtMaas.Text, 0);
                if (maas <= 0)
                {
                    MessageBox.Show("Maaş 0'dan büyük olmalıdır.");
                    return;
                }

                using (SqlConnection baglanti = Baglanti.Baglan())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Kuryeler (SubeID, AracID, SicilNo, Ad, Soyad, Telefon, Maas, IseGirisTarihi) " +
                        "VALUES (@sube, @arac, @sicil, @ad, @soyad, @tel, @maas, @tarih)", baglanti);
                    cmd.Parameters.AddWithValue("@sube", cmbSube.SelectedValue);
                    if (rdbYaya.Checked || cmbArac.SelectedValue == null)
                        cmd.Parameters.AddWithValue("@arac", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@arac", cmbArac.SelectedValue);
                    cmd.Parameters.AddWithValue("@sicil", txtSicilNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                    cmd.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@maas", maas);
                    cmd.Parameters.AddWithValue("@tarih", dtpIseGiris.Value.Date);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kurye kaydı eklendi.");
                Temizle();
                KuryeleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kurye ekleme hatası: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKuryeId == -1)
            {
                MessageBox.Show("Lütfen listeden bir kurye seçiniz.");
                return;
            }

            try
            {
                decimal maas = KargoHesaplayici.OndalikCevir(txtMaas.Text, 0);
                if (maas <= 0)
                {
                    MessageBox.Show("Maaş 0'dan büyük olmalıdır.");
                    return;
                }

                using (SqlConnection baglanti = Baglanti.Baglan())
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Kuryeler SET SubeID=@sube, AracID=@arac, SicilNo=@sicil, Ad=@ad, Soyad=@soyad, " +
                        "Telefon=@tel, Maas=@maas, IseGirisTarihi=@tarih WHERE KuryeID=@id", baglanti);
                    cmd.Parameters.AddWithValue("@sube", cmbSube.SelectedValue);
                    if (rdbYaya.Checked || cmbArac.SelectedValue == null)
                        cmd.Parameters.AddWithValue("@arac", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@arac", cmbArac.SelectedValue);
                    cmd.Parameters.AddWithValue("@sicil", txtSicilNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                    cmd.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@maas", maas);
                    cmd.Parameters.AddWithValue("@tarih", dtpIseGiris.Value.Date);
                    cmd.Parameters.AddWithValue("@id", seciliKuryeId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kurye bilgileri güncellendi.");
                Temizle();
                KuryeleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKuryeId == -1)
            {
                MessageBox.Show("Silmek için listeden bir kurye seçiniz.");
                return;
            }

            if (MessageBox.Show("Seçili kuryeyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection baglanti = Baglanti.Baglan())
                {
                    SqlCommand cmdKontrol = new SqlCommand("SELECT COUNT(*) FROM KargoHareketleri WHERE KuryeID=@id", baglanti);
                    cmdKontrol.Parameters.AddWithValue("@id", seciliKuryeId);
                    int hareketSayisi = Convert.ToInt32(cmdKontrol.ExecuteScalar());
                    if (hareketSayisi > 0)
                    {
                        MessageBox.Show("Bu kuryeye ait " + hareketSayisi + " adet kargo hareketi bulunduğu için silinemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand cmdSil = new SqlCommand("DELETE FROM Kuryeler WHERE KuryeID=@id", baglanti);
                    cmdSil.Parameters.AddWithValue("@id", seciliKuryeId);
                    cmdSil.ExecuteNonQuery();
                }

                MessageBox.Show("Kurye silindi.");
                Temizle();
                KuryeleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
        }
    }
}
