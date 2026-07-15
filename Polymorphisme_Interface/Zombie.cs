using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphisme
{
    internal class Zombie : IKarakterGame
    {
        public string Nama { get; set; }
        public Zombie(string nama)
        {
            Nama = nama;
        }

        public void Bergerak()
        {
            Console.WriteLine("{0} berjalan tertatih-tatih ke arah target", Nama);
        }

        public void Menyerang()
        {
            Console.WriteLine("{0} Menggigit korban dengan ganas", Nama);
        }
    }
}
