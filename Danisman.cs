using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace _241103050_Alparslan_Gulsever
{
    public class Danisman : Kisi, IDanisman
    {
        private int id;
        private string ad;
        private string uzmanlikAlani;

        public Danisman()
        {
            this.id = -1;
            this.ad = "";
            this.uzmanlikAlani = "";
        }

        public Danisman(int id, string ad, string uzmanlikAlani)
        {
            this.id = id;
            this.ad = ad;
            this.uzmanlikAlani = uzmanlikAlani;
        }

        public int Id { get => id; set => id = value; }
        public string Ad { get => ad; set => ad = value; }
        public string UzmanlikAlani { get => uzmanlikAlani; set => uzmanlikAlani = value; }

        // Method Overloading
        public void Ara(string uzmanlikAlani) { Console.WriteLine("Danışman arandı: " + uzmanlikAlani); }

        public void Ekle(string Ad, string Soyad, string Telefon, string Email, string Uzmanlik) {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "INSERT INTO Danismanlar (Ad, Soyad, UzmanlikAlani, Telefon, Email) VALUES (@Ad, @Soyad, @UzmanlikAlani, @Telefon, @Email)";
                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        komut.Parameters.AddWithValue("@Ad", Ad);
                        komut.Parameters.AddWithValue("@Soyad", Soyad);
                        komut.Parameters.AddWithValue("@UzmanlikAlani", Uzmanlik);
                        komut.Parameters.AddWithValue("@Telefon", Telefon);
                        komut.Parameters.AddWithValue("@Email", Email);

                        komut.ExecuteNonQuery(); // Sorguyu çalıştır

                        // Ekleme başarılıysa DataGridView'i güncelle
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası  " + ex.Message);
                }
            }
        }
        public void Listele() { Console.WriteLine("Danışmanlar listelendi."); }
        public void Ara(int id) { Console.WriteLine("Danışman arandı: " + id); }

        // Method Overriding
        public override void Guncelle(int id)
        {
            Console.WriteLine("Danışman güncellendi (Override): " + id);
        }

        public void Sil(int DanismanId) {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "DELETE FROM Danismanlar WHERE DanismanID = @DanismanID";
                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        komut.Parameters.AddWithValue("@DanismanID", DanismanId);
                        komut.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası (Ebeveyn Sil - DataAdapter): " + ex.Message);
                }
            }
        }
    }
}
