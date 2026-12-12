using System;
using System.Globalization;
using System.Windows.Forms;

namespace KargoTakipApp
{
    internal class KargoHesaplayici
    {
        public static string DinamikTakipKoduOlustur(int kargoId, int yil)
        {
            return "KRG-" + yil + "-" + kargoId.ToString("D5");
        }

        public static int? TakipNoIdAyristir(string girdi)
        {
            if (string.IsNullOrWhiteSpace(girdi))
                return null;

            string temiz = girdi.Trim().ToUpperInvariant();
            int dogrudanId;
            if (int.TryParse(temiz, out dogrudanId) && dogrudanId > 0)
                return dogrudanId;

            if (temiz.Contains("-"))
            {
                string[] parcalar = temiz.Split('-');
                string sonParca = parcalar[parcalar.Length - 1];
                int ayrilanId;
                if (int.TryParse(sonParca, out ayrilanId) && ayrilanId > 0)
                    return ayrilanId;
            }

            return null;
        }

        public static decimal DesiHesapla(decimal enCm, decimal boyCm, decimal yukseklikCm)
        {
            if (enCm <= 0 || boyCm <= 0 || yukseklikCm <= 0)
                return 0;

            return Math.Round((enCm * boyCm * yukseklikCm) / 3000m, 2);
        }

        public static decimal DesiHesapla(TextBox txtEn, TextBox txtBoy, TextBox txtYukseklik)
        {
            decimal en = OndalikCevir(txtEn.Text, 0);
            decimal boy = OndalikCevir(txtBoy.Text, 0);
            decimal yukseklik = OndalikCevir(txtYukseklik.Text, 0);
            return DesiHesapla(en, boy, yukseklik);
        }

        public static decimal OndalikCevir(string metin, decimal varsayilan)
        {
            decimal sonuc;
            string duzenli = (metin ?? "").Trim().Replace(",", ".");
            if (decimal.TryParse(duzenli, NumberStyles.Any, CultureInfo.InvariantCulture, out sonuc))
                return sonuc;

            return varsayilan;
        }

        public static decimal TabanUcretHesapla(
            decimal agirlikKg,
            decimal desi,
            int mesafeKm,
            string gonderiTipi,
            bool sigortali,
            bool adrestenAlim,
            bool kapidaOdeme)
        {
            decimal esasAgirlik = Math.Max(agirlikKg, desi);
            decimal taban = 80m + (esasAgirlik * 10m) + (mesafeKm * 0.20m);

            if (gonderiTipi == "Ekspres")
                taban *= 1.35m;
            else if (gonderiTipi == "Kırılabilir")
                taban *= 1.25m;
            else if (gonderiTipi == "Soğuk Zincir")
                taban *= 1.50m;

            if (sigortali) taban += 25m;
            if (adrestenAlim) taban += 20m;
            if (kapidaOdeme) taban += 15m;

            return Math.Round(taban, 2);
        }

        public static decimal KdvDahilHesapla(decimal tabanUcret, decimal kdvOrani)
        {
            return Math.Round(tabanUcret * (1m + (kdvOrani / 100m)), 2);
        }

        public static void DurumComboDoldur(ComboBox cmb, bool tumuEkle)
        {
            cmb.Items.Clear();
            if (tumuEkle)
                cmb.Items.Add("Tümü");
            cmb.Items.Add("Kabul Edildi");
            cmb.Items.Add("Transferde");
            cmb.Items.Add("Dağıtımda");
            cmb.Items.Add("Teslim Edildi");
            cmb.Items.Add("İade");
            cmb.SelectedIndex = 0;
        }
    }
}
