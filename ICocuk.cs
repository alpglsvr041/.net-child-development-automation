using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _241103050_Alparslan_Gulsever
{
    public interface ICocuk
    {
        void Ekle(string Ad, string Soyad, string DogumTarihi, string Cinsiyet);
        void Listele();
        void Guncelle(int id);
        void Sil(int id);
    }
}
