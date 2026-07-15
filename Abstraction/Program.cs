using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pembayaran jenisPembayaran;

            jenisPembayaran = new Tunai("Tunai");
            jenisPembayaran.Bayar(200000);
            jenisPembayaran.CekSaldo();

            Console.WriteLine("");

            jenisPembayaran = new Transfer("Transfer Bank");
            jenisPembayaran.Bayar(1000000);
            jenisPembayaran.CekSaldo();

            Console.WriteLine("");

            jenisPembayaran = new EWallet("E-wallet");
            jenisPembayaran.Bayar(50000);
            jenisPembayaran.CekSaldo();

            Console.ReadKey();
            
        }
    }
}
