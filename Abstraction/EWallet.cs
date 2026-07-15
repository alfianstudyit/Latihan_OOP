using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal class EWallet : Pembayaran
    {
        public int bayar;
        public EWallet(string jenis)
        {
            Jenis = jenis;
        }

        public override void Bayar(int jumlah)
        {
            bayar = jumlah;
        }

        public override void CekSaldo()
        {
            Console.WriteLine("[Metode : {0} ] Membayar Rp{1} melalui aplikasi e-wallet", Jenis, bayar);
            Console.WriteLine("[Metode : {0} ] Saldo E-Wallet Rp100.000", Jenis);
        }
    }
}
