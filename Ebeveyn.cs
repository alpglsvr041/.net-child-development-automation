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
    public class Ebeveyn : Kisi, IEbeveyn
    {
        private int id;
        private string ad;
        private string soyad;

        public Ebeveyn()
        {
            this.id = -1;
            this.ad = "";
            this.soyad = "";
        }
        public Ebeveyn(int id, string ad, string soyad)
        {
            this.id = id;
            this.ad = ad;
            this.soyad = soyad;
        }

        public int Id { get => id; set => id = value; }
        public string Ad { get => ad; set => ad = value; }
        public string Soyad { get => soyad; set => soyad = value; }

        // Method Overloading
        public void Ara(string ad) { Console.WriteLine("Ebeveyn arandı: " + ad); }
        public void Ara(int id) { Console.WriteLine("Ebeveyn arandı: " + id); }

        public void Ekle(string Ad, string Soyad, string Telefon, string Email) {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "INSERT INTO Ebeveynler (Ad, Soyad, Telefon, Email) VALUES (@Ad, @Soyad, @Telefon, @Email)";
                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        komut.Parameters.AddWithValue("@Ad", Ad);
                        komut.Parameters.AddWithValue("@Soyad", Soyad);
                        komut.Parameters.AddWithValue("@Telefon", Telefon);
                        komut.Parameters.AddWithValue("@Email", Email);

                        komut.ExecuteNonQuery(); // Sorguyu çalıştır

                        // Ekleme başarılıysa DataGridView'i güncelle
                    }
                }


                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası (Ebeveyn Ekle): " + ex.Message);
                    MessageBox.Show("Ebeveyn eklenirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void Listele() { Console.WriteLine("Ebeveynler listelendi."); }

        // Method Overriding
        public override void Guncelle(int id)
        {
            Console.WriteLine("Ebeveyn güncellendi (Override): " + id);
        }

        public void Sil(int ebeveynId) {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "DELETE FROM Ebeveynler WHERE EbeveynID = @EbeveynID";
                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        komut.Parameters.AddWithValue("@EbeveynID", ebeveynId);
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
