using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _241103050_Alparslan_Gulsever
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cocukeklebtn_Click(object sender, EventArgs e)
        {
            CocukEkleForm cocukekle=new CocukEkleForm();
            cocukekle.ShowDialog();
        }

        private void ebeveynbtn_Click(object sender, EventArgs e)
        {
            EbeveynBilgiForm ebeveynekle =new EbeveynBilgiForm();
            ebeveynekle.ShowDialog();
        }

        private void ebeveyneklebtn_Click(object sender, EventArgs e)
        {
            EbeveynEkleForm ebeveynEkle =new EbeveynEkleForm();
            ebeveynEkle.ShowDialog();
        }

        private void CocukBilgibtn_Click(object sender, EventArgs e)
        {
            CocukBilgiForm cocukBilgi =new CocukBilgiForm();
            cocukBilgi.ShowDialog();
        }

        private void danismanbtn_Click(object sender, EventArgs e)
        {
            DanismanBilgi danisman =new DanismanBilgi();
            danisman.ShowDialog();
        }

        private void egitimbtn_Click(object sender, EventArgs e)
        {
            EgitimPlanlamaForm egitimplanlama =new EgitimPlanlamaForm();
            egitimplanlama.ShowDialog();
        }

        private void etkinlikbtn_Click(object sender, EventArgs e)
        {
            EtkinlikPlanlamaForm etkinlikplanlama =new EtkinlikPlanlamaForm();
            etkinlikplanlama.ShowDialog();
        }
    }
}
