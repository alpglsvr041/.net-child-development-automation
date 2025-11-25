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
    public partial class EbeveynEkleForm : Form
    {
        public EbeveynEkleForm()
        {
            InitializeComponent();
            dgvEbeveynler.DataSource = TumEbeveynleriGetirDataTable();
        }

        public DataTable TumEbeveynleriGetirDataTable()
        {
            DataTable dataTable = new DataTable();

            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "SELECT EbeveynID, Ad, Soyad, Telefon, Email FROM Ebeveynler";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn))
                    {
                        adapter.Fill(dataTable); // Veritabanından gelen verileri DataTable'a doldur
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası (Ebeveynleri Getir - DataTable): " + ex.Message);
                }
            }

            return dataTable;
        
        }

        private void eklebtn_Click(object sender, EventArgs e)
        {
            string ad = adbox.Text;
            string soyad = soyadbox.Text;
            string telefon = telefonbox.Text;
            string email = emailbox.Text;

            // 2. Veritabanına Ekle
            Ebeveyn eB = new Ebeveyn();
            eB.Ekle(ad, soyad, telefon, email);

            dgvEbeveynler.DataSource = TumEbeveynleriGetirDataTable();

            // 3. Kutucukları Temizle (İsteğe Bağlı)
            adbox.Text = "";
            soyadbox.Text = "";
            telefonbox.Text = "";
            emailbox.Text = "";
        }

        private void EbeveynEkleForm_Load(object sender, EventArgs e)
        {

        }
    }
}
