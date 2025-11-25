using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _241103050_Alparslan_Gulsever
{
    public class Cocuk : Kisi, ICocuk
    {
        private int id;
        private string ad;
        private string soyad;
        private DateTime dogumTarihi;

        public Cocuk() {
            this.id = -1;
            this.ad = "";
            this.soyad = "";
        }
        public Cocuk(int id, string ad, string soyad, DateTime dogumTarihi)
        {
            this.id = id;
            this.ad = ad;
            this.soyad = soyad;
            this.dogumTarihi = dogumTarihi;
        }

        public int Id { get => id; set => id = value; }
        public string Ad { get => ad; set => ad = value; }
        public string Soyad { get => soyad; set => soyad = value; }
        public DateTime DogumTarihi { get => dogumTarihi; set => dogumTarihi = value; }

        public void Ekle(string Ad, string Soyad, string DogumTarihi, string Cinsiyet) {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "INSERT INTO Cocuklar (Ad, Soyad, DogumTarihi, Cinsiyet) VALUES (@Ad, @Soyad, @DogumTarihi, @Cinsiyet)";
                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        komut.Parameters.AddWithValue("@Ad", Ad);
                        komut.Parameters.AddWithValue("@Soyad", Soyad);
                        komut.Parameters.AddWithValue("@DogumTarihi", DogumTarihi);
                        komut.Parameters.AddWithValue("@Cinsiyet", Cinsiyet);

                        komut.ExecuteNonQuery(); // Sorguyu çalıştır
                    }
                }
                catch (Exception ex)
                {
                    // Hata olursa burada yakalayabilirsin, örneğin ekrana bir mesaj gösterebilirsin.
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    // İstersen hatayı daha detaylı loglayabilirsin.
                }
            }
        }
        public void Listele() { Console.WriteLine("Çocuklar listelendi."); }
        public void Ara(int id) { Console.WriteLine("Çocuk arandı: " + id); }

        // Method Overriding
        public override void Guncelle(int id)
        {
            Console.WriteLine("Çocuk güncellendi (Override): " + id);
        }

        public void Sil(int id) { Console.WriteLine("Çocuk silindi: " + id); }
    }

}
