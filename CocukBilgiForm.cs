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
    public partial class CocukBilgiForm : Form
    {
        public CocukBilgiForm()
        {
            InitializeComponent();
            dgvEbeveynCocuk.DataSource = TumIliskileriGetir();
            CocuklariGetir();
            EbeveynleriGetir();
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
                                CocuklarComboBox.Items.Add($"[{reader[0]}] {reader[1]}");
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
        public void EbeveynleriGetir()
        {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "select EbeveynID, CONCAT(Ad, ' ', Soyad) as ebeveyn from Ebeveynler";
                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                EbeveynlerComboBox.Items.Add($"[{reader[0]}] {reader[1]}");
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

        public DataTable TumIliskileriGetir()
        {
            DataTable dataTable = new DataTable();

            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "SELECT cei.IliskiID, c.Ad, c.Soyad, c.DogumTarihi, c.Cinsiyet, e.Ad as EbeveynAd, e.Soyad as EbeveynSoyad, e.Telefon, e.Email, c.KayitTarihi, cei.IliskiTuru FROM CocukEbeveynIliski cei INNER JOIN Cocuklar c ON cei.CocukID = c.CocukID INNER JOIN Ebeveynler e ON cei.EbeveynID = e.EbeveynID";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası: " + ex.Message);
                }
            }

            return dataTable;
        }

        private void CocukBilgi_Load(object sender, EventArgs e)
        {

        }

        private void kaydetbtn_Click(object sender, EventArgs e)
        {
            using (var conn = Veritabani.GetConnection())
            {
                try
                {
                    string sorgu = "INSERT INTO CocukEbeveynIliski (CocukID, EbeveynID, IliskiTuru) VALUES (@CocukID, @EbeveynID, @IliskiTuru)";
                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        int cid1 = CocuklarComboBox.Text.IndexOf("[");
                        int cid2 = CocuklarComboBox.Text.IndexOf("]");
                        int CocukID = int.Parse(CocuklarComboBox.Text.Substring(cid1 + 1, cid2 - cid1 - 1));

                        int eid1 = EbeveynlerComboBox.Text.IndexOf("[");
                        int eid2 = EbeveynlerComboBox.Text.IndexOf("]");
                        int EbeveynID = int.Parse(EbeveynlerComboBox.Text.Substring(eid1 + 1, eid2 - eid1 - 1));

                        komut.Parameters.AddWithValue("@CocukID", CocukID);
                        komut.Parameters.AddWithValue("@EbeveynID", EbeveynID);
                        komut.Parameters.AddWithValue("@IliskiTuru", iliskiTuruText.Text);
                        komut.ExecuteNonQuery();

                        dgvEbeveynCocuk.DataSource = TumIliskileriGetir();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Veritabanı hatası: " + ex.Message);
                }
            }
        }

        private void bilgisilbtn_Click(object sender, EventArgs e)
        {
            if (dgvEbeveynCocuk.SelectedRows.Count > 0)
            {
                int IliskiId = Convert.ToInt32(dgvEbeveynCocuk.SelectedRows[0].Cells[0].Value);
                using (var conn = Veritabani.GetConnection())
                {
                    try
                    {
                        string sorgu = "DELETE FROM CocukEbeveynIliski WHERE IliskiID = @IliskiID";
                        using (SqlCommand komut = new SqlCommand(sorgu, conn))
                        {
                            komut.Parameters.AddWithValue("@IliskiID", IliskiId);
                            komut.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı hatası (Ebeveyn Sil - DataAdapter): " + ex.Message);
                    }
                }
                dgvEbeveynCocuk.DataSource = TumIliskileriGetir();
            }
        }
    }
}