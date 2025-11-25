using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _241103050_Alparslan_Gulsever
{
    public interface IEbeveyn
    {
        void Ekle(string Ad, string Soyad, string Telefon, string Email);
        void Listele();
        void Ara(int id);
        void Guncelle(int id);
        void Sil(int id);
    }
}
