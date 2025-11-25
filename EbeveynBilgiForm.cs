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
    public partial class EbeveynBilgiForm : Form
    {
        public EbeveynBilgiForm()
        {
            InitializeComponent();
            dgvEbeveynBilgi.DataSource = TumEbeveynleriGetirDataTable();
        }

        public DataTable TumEbeveynleriGetirDataTable()
        {
            DataTable dataTable = new DataTable();

            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "SELECT * FROM Ebeveynler";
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

        private void ebeveynsilbtn_Click(object sender, EventArgs e)
        {
            if (dgvEbeveynBilgi.SelectedRows.Count > 0)
            {
                int ebeveynId = Convert.ToInt32(dgvEbeveynBilgi.SelectedRows[0].Cells[0].Value);

                Ebeveyn eb = new Ebeveyn();
                eb.Sil(ebeveynId);

                dgvEbeveynBilgi.DataSource = TumEbeveynleriGetirDataTable();
            }
        }

        private void EbeveynBilgiForm_Load(object sender, EventArgs e)
        {

        }
    }
}
