using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _241103050_Alparslan_Gulsever
{
    public partial class CocukEkleForm : Form
    {
        public CocukEkleForm()
        {
            InitializeComponent();
            dgvCocuklar.DataSource = TumCocuklariGetirDataTable();
        }

        public DataTable TumCocuklariGetirDataTable()
        {
            DataTable dataTable = new DataTable();

            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "SELECT CocukID, Ad, Soyad, DogumTarihi, Cinsiyet FROM Cocuklar";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn))
                    {
                        adapter.Fill(dataTable); // Veritabanından gelen verileri DataTable'a doldur
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası (Çocukları Getir - DataTable): " + ex.Message);
                }
            }

            return dataTable;
        }

        private void CocukEkleForm_Load(object sender, EventArgs e)
        {

        }

        private void eklebtn_Click(object sender, EventArgs e)
        {
            // 1. Bilgileri Topla
            string ad = adbox.Text;
            string soyad = soyadbox.Text;
            string dogumTarihi = dogumtarihbox.Text;
            string cinsiyet = cinsiyetbox.Text;

            // 2. "Tablo Oyuncak"a (DataGridView) Ekle
            Cocuk c = new Cocuk();
            c.Ekle(ad, soyad, dogumTarihi, cinsiyet);

            dgvCocuklar.DataSource = TumCocuklariGetirDataTable();

            // 3. Kutucukları Temizle (İsteğe Bağlı)
            adbox.Text = "";
            soyadbox.Text = "";
            dogumtarihbox.Text = "";
            cinsiyetbox.Text = "";
        }
    }
}