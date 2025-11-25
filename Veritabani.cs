using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _241103050_Alparslan_Gulsever
{
    public class Veritabani
    {
        public static readonly string connStr = "Data Source=DESKTOP-9SFQA3Q\\MSSQLSERVER01;Initial Catalog = CocukGelisimTakip; Integrated Security = True; ";
        public static SqlConnection GetConnection()
        {
            var connection = new SqlConnection(connStr);

            try
            {
                connection.Open();
                Console.WriteLine("Veritabanına bağlantı başarılı");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Bağlantı hatası: {ex.Message}");
                throw;
            }

            return connection;
        }
    }
}
