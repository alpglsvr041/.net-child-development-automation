using System;
using System.Collections;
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
    public partial class EgitimPlanlamaForm : Form
    {
        public EgitimPlanlamaForm()
        {
            InitializeComponent();
            CocuklariGetir();
        }
        public void CocuklariGetir()
        {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "select CocukID, CONCAT(Ad, ' ', Soyad) as cocuk from Cocuklar";
                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbCocuklar.Items.Add($"[{reader[0]}] {reader[1]}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası: " + ex.Message);
                }
            }
        }
        private void EgitimPlanlamaForm_Load(object sender, EventArgs e)
        {

        }

        private void HedefleriGetir(int cocukId)
        {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "SELECT * FROM EgitimPlanlari WHERE CocukID = @CocukID";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@CocukID", cocukId);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dgvHedefler.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası: " + ex.Message);
                }
            }
        }

        private void cmbCocuklar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCocuklar.SelectedIndex != -1)
            {
                int cid1 = cmbCocuklar.Text.IndexOf("[");
                int cid2 = cmbCocuklar.Text.IndexOf("]");
                int CocukID = int.Parse(cmbCocuklar.Text.Substring(cid1 + 1, cid2 - cid1 - 1));
                HedefleriGetir(CocukID);
            }
        }

        private void hdfbtn_Click(object sender, EventArgs e)
        {
            int cid1 = cmbCocuklar.Text.IndexOf("[");
            int cid2 = cmbCocuklar.Text.IndexOf("]");
            int CocukID = int.Parse(cmbCocuklar.Text.Substring(cid1 + 1, cid2 - cid1 - 1));

            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "INSERT INTO EgitimPlanlari (CocukID, BaslangicTarihi, BitisTarihi, PlanAdi, Aciklama) VALUES (@CocukID, @BaslangicTarihi, @BitisTarihi, @PlanAdi, @Aciklama)";
                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        komut.Parameters.AddWithValue("@CocukID", CocukID);
                        komut.Parameters.AddWithValue("@BaslangicTarihi", dtpBaslangic.Value.ToString("yyyy-MM-dd"));
                        komut.Parameters.AddWithValue("@BitisTarihi", dtpBitis.Value.ToString("yyyy-MM-dd"));
                        komut.Parameters.AddWithValue("@PlanAdi", txtPlanBaslik.Text);
                        komut.Parameters.AddWithValue("@Aciklama", txtplanaciklama.Text);
                        komut.ExecuteNonQuery();

                        HedefleriGetir(CocukID);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası: " + ex.Message);
                }
            }
        }

        private void hedefSilbtn_Click(object sender, EventArgs e)
        {
            if (dgvHedefler.SelectedRows.Count > 0)
            {
                int PlanID = Convert.ToInt32(dgvHedefler.SelectedRows[0].Cells[0].Value);
                using (var conn = Veritabani.GetConnection())
                {
                    try
                    {
                        string sorgu = "DELETE FROM EgitimPlanlari WHERE PlanID = @PlanID";
                        using (SqlCommand komut = new SqlCommand(sorgu, conn))
                        {
                            komut.Parameters.AddWithValue("@PlanID", PlanID);
                            komut.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı hatası (Ebeveyn Sil - DataAdapter): " + ex.Message);
                    }
                }

                int cid1 = cmbCocuklar.Text.IndexOf("[");
                int cid2 = cmbCocuklar.Text.IndexOf("]");
                int CocukID = int.Parse(cmbCocuklar.Text.Substring(cid1 + 1, cid2 - cid1 - 1));
                HedefleriGetir(CocukID);
            }
        }
    }
}
