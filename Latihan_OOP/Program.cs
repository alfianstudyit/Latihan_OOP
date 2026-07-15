using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Latihan_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            cprog col = new cprog("chandra");
            Console.WriteLine("ini warna : {0}",col.color);
            Console.WriteLine("ini nama : {0}", col.nama);

            car mobilku = new car();
            mobilku.warna = "merah";
            mobilku.print_mobil();

            mewah mobilmu = new mewah();
            mobilmu.warna = "hijau";
            mobilmu.nama_mobil();
            mobilmu.print_mobil();
            mobilmu.nama = "ford";
            Console.WriteLine("nama mobil : {0}", mobilmu.nama);

            Console.ReadKey();
        }
    }
}
