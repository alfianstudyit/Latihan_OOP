using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Latihan_OOP
{
    internal class mewah : car
    {
        public string nama = "Ferari";

        public void nama_mobil()
        {
            Console.WriteLine("Nama mobil : {0}",nama);
        }
    }
}
