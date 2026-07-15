using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphisme
{
    internal class Robot : KarakterGame
    {
        public Robot(string nama)
        {
            Nama = nama;
        }

        public override void Bergerak()
        {
            Console.WriteLine("{0} Meluncur dengan roda anti grafitasi", Nama);
        }

        public override void Menyerang()
        {
            Console.WriteLine("{0} Menembak laser dari lengannya", Nama);
        }
    }
}
