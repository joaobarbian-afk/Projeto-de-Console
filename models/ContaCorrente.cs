using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console
{
    public class ContaCorrente
    {
        public int Numero { get; set; }

        private decimal Saldo {get; set;}

        public void Sacar(decimal valor)
        {
            Saldo-=valor;
        }
        public void Depositar(decimal valor)
        {
            Saldo+=valor;
        }
        public string ApresentarConta()
        {
            return ($"\n Bom dia , sua conta atualmente tem o saldo de {Saldo}.");
        }
    }
}