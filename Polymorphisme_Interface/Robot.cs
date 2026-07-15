using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphisme
{
    internal class Robot : IKarakterGame
    {
        public string Nama {  get; set; }
        public Robot(string nama)
        {
            Nama = nama;
        }

        public void Bergerak()
        {
            Console.WriteLine("{0} Meluncur dengan roda anti gravitasi", Nama);
        }

        public void Menyerang()
        {
            Console.WriteLine("{0} Menembak laser dari lengannya", Nama);
        }
    }
}
