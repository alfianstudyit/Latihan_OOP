using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphisme
{
    internal class Zombie : KarakterGame
    {
        public Zombie(string nama)
        {
            Nama = nama;
        }

        public override void Bergerak()
        {
            Console.WriteLine("{0} berjalan tertatih-tatih ke arah target", Nama);
        }

        public override void Menyerang()
        {
            Console.WriteLine("{0} Menggigit korban dengan ganas", Nama);
        }
    }
}
