using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphisme
{
    internal class Manusia : IKarakterGame
    {

        public string Nama { get; set; }
        public Manusia(string nama)
        {
            Nama = nama;
        }

        public void Bergerak()
        {
            Console.WriteLine("{0} berlari menuju posisi aman",Nama);
        }

        public void Menyerang()
        {
            Console.WriteLine("{0} Menembak musuh dengan senjata api",Nama);
        }


    }
}
