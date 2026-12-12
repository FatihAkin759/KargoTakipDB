using System;
using System.Windows.Forms;

namespace KargoTakipApp
{
    public partial class HakkindaForm : Form
    {
        public HakkindaForm()
        {
            InitializeComponent();
        }

        private void HakkindaForm_Load(object sender, EventArgs e)
        {
            txtOzet.Text =
                "Kargo Takip Otomasyonu, bir kargo firmasının gönderi kabulünden teslimatına kadar olan tüm süreçlerini " +
                "SQL Server (KargoTakipDB) üzerinde ilişkisel 7 tablo ile takip etmek için geliştirilmiş C# Windows Forms masaüstü uygulamasıdır.\r\n\r\n" +
                "Projede Kullanılan Sınıflar:\r\n" +
                "- Baglanti: .\\SQLEXPRESS KargoTakipDB bağlantısını açar.\r\n" +
                "- KargoHesaplayici: Desi/ücret hesaplama ve KRG-YYYY-00012 takip kodu ayrıştırma metotlarını içerir.\r\n\r\n" +
                "Formlar:\r\n" +
                "1. Form1 (Ana Menü & 5 Sekme): Kargo CRUD, arama/filtre/sıralama, kayıt navigasyonu, hareket takibi, tablolar, ödev sorguları ve canlı istatistik dashboard.\r\n" +
                "2. KuryeAracForm: Kurye kayıt, güncelleme, silme ve araçlı/yaya seçimi (RadioButton).\r\n" +
                "3. UcretHesaplaForm: Desi, gönderi tipi (RadioButton) ve ek hizmet (CheckBox) ücret hesaplama.\r\n" +
                "4. RaporListViewForm: ListView sütun sıralama, tutar aralığı filtreleme ve IndexOf metin arama.\r\n" +
                "5. HakkindaForm: Proje amacı ve modül tanıtım ekranı (salt okunur).";
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
