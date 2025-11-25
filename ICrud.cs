using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _241103050_Alparslan_Gulsever
{
    public interface ICrud : ICocuk, IEbeveyn, IDanisman
    {
        void Kaydet();
        void Yukle();
    }
}
