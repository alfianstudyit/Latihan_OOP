using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphisme
{
    internal interface IKarakterGame
    {
        string Nama { get; set; }

        void Bergerak();
        void Menyerang();
    }
}
