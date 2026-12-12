using System.Data.SqlClient;

namespace KargoTakipApp
{
    internal class Baglanti
    {
        public static string adres = @"Data Source=.\SQLEXPRESS;Initial Catalog=KargoTakipDB;Integrated Security=True;";

        public static SqlConnection Baglan()
        {
            SqlConnection baglanti = new SqlConnection(adres);
            baglanti.Open();
            return baglanti;
        }
    }
}
