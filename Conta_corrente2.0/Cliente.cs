using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conta_corrente2._0
{
    // A classe Cliente está puxando por herança tudo o que a classe Conta tem de público
    public class Cliente:Conta
    {
        public string nome;
    }
}
