using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal class Transfer : Pembayaran
    {
        public int bayar;
        public Transfer(string jenis)
        {
            Jenis = jenis;
        }

        public override void Bayar(int jumlah)
        {
            bayar = jumlah;
        }

        public override void CekSaldo()
        {
            Console.WriteLine("[Metode : {0} ] Mentransfer sebesar Rp{1} melalui m-banking", Jenis, bayar);
            Console.WriteLine("[Metode : {0} ] Saldo Rekening Bank Rp4.000.000", Jenis);
        }
    }
}
