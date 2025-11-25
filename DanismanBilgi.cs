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
    public partial class DanismanBilgi : Form
    {
        public DanismanBilgi()
        {
            InitializeComponent();
            dgvDanisman.DataSource = TumDanismanlariGetirDataTable();
        }
        public DataTable TumDanismanlariGetirDataTable()
        {
            DataTable dataTable = new DataTable();

            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "SELECT * FROM Danismanlar";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn))
                    {
                        adapter.Fill(dataTable); // Veritabanından gelen verileri DataTable'a doldur
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası (Danismanlari Getir - DataTable): " + ex.Message);
                }
            }

            return dataTable;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ad = danismanadbox.Text;
            string soyad = danismansoyadbox.Text;
            string telefon = telefonmskbox.Text;
            string email = emailtxtbox.Text;
            string uzmanlik = txtuzmanlikbox.Text;

            // 2. Veritabanına Ekle
            Danisman d = new Danisman();
            d.Ekle(ad, soyad, telefon, email, uzmanlik);

            dgvDanisman.DataSource = TumDanismanlariGetirDataTable();

            danismanadbox.Text = "";
            danismansoyadbox.Text = "";
            telefonmskbox.Text = "";
            emailtxtbox.Text = "";
            txtuzmanlikbox.Text = "";
        }

        private void bilgisilbtn_Click(object sender, EventArgs e)
        {
            if (dgvDanisman.SelectedRows.Count > 0)
            {
                int DanismanId = Convert.ToInt32(dgvDanisman.SelectedRows[0].Cells[0].Value);

                Danisman d = new Danisman();
                d.Sil(DanismanId);

                dgvDanisman.DataSource = TumDanismanlariGetirDataTable();
            }
        }

        private void DanismanBilgi_Load(object sender, EventArgs e)
        {

        }
    }
}

