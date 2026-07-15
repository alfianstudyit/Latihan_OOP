using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphisme
{
    internal class KarakterGame
    {
        public string Nama { get; set; }

        public virtual void Bergerak()
        {
            Console.WriteLine("Berjalan");
        }

        public virtual void Menyerang()
        {
            Console.WriteLine("Menyerang");
        }
    }
}
