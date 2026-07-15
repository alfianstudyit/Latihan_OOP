using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Latihan_OOP
{
    internal class car
    {
        private string color;
        public string warna
        {
            get {  return color; }
            set { color = value; }
        }

        public void print_mobil()
        {
            Console.WriteLine("Broom Broom");
            Console.WriteLine("Mobil warna : {0}",color);
        }
    }
}
