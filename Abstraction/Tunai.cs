using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal class Tunai : Pembayaran
    {
        public int bayar;
        public Tunai(string jenis)
        {
            Jenis = jenis;
        }

        public override void Bayar(int jumlah)
        {
            bayar = jumlah;
        }

        public override void CekSaldo()
        {
            Console.WriteLine("[Metode : {0} ] Membayar tunai sebesar Rp{1}", Jenis, bayar);
            Console.WriteLine("[Metode : {0} ] Uang tunai tersisa Rp1.000.000", Jenis);
        }
    }
}
