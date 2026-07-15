using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal abstract class Pembayaran
    {
        public string Jenis {  get; set; }

        public abstract void Bayar(int jumlah);

        public abstract void CekSaldo();

    }
}
