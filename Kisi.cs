using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _241103050_Alparslan_Gulsever
{
    public class Kisi : IKisiIslemleri
    {
        public virtual void Guncelle(int id)
        {
            Console.WriteLine("Kişi güncellendi: " + id);
        }
    }
}
