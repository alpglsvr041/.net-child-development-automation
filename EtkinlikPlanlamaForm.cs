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
    public partial class EtkinlikPlanlamaForm : Form
    {
        public EtkinlikPlanlamaForm()
        {
            InitializeComponent();
            etkinliklerigetir();
        }

        private void etkbtn_Click(object sender, EventArgs e)
        {

        }

        private void etkinliklerigetir()
        {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "SELECT * FROM EtkinlikPlanlari";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dgEtkinlik.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası: " + ex.Message);
                }
            }
        }

        private void etkbtn_Click_1(object sender, EventArgs e)
        {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "INSERT INTO EtkinlikPlanlari (EtkinlikAdi, Aciklama, Tarih) VALUES (@EtkinlikAdi, @Aciklama, @Tarih)";
                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        komut.Parameters.AddWithValue("@EtkinlikAdi", txtPlanBaslik.Text);
                        komut.Parameters.AddWithValue("@Aciklama", txtaciklama.Text);
                        komut.Parameters.AddWithValue("@Tarih", dtpTarih.Value.ToString("yyyy-MM-dd"));
                        komut.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası: " + ex.Message);
                }
            }
            etkinliklerigetir();
        }

        private void etkSilbtn_Click(object sender, EventArgs e)
        {
            if (dgEtkinlik.SelectedRows.Count > 0)
            {
                int EtkinlikID = Convert.ToInt32(dgEtkinlik.SelectedRows[0].Cells[0].Value);
                using (var conn = Veritabani.GetConnection())
                {
                    try
                    {
                        string sorgu = "DELETE FROM EtkinlikPlanlari WHERE EtkinlikID = @EtkinlikID";
                        using (SqlCommand komut = new SqlCommand(sorgu, conn))
                        {
                            komut.Parameters.AddWithValue("@EtkinlikID", EtkinlikID);
                            komut.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı hatası (Ebeveyn Sil - DataAdapter): " + ex.Message);
                    }
                }

                etkinliklerigetir();
            }
        }
    }
}
