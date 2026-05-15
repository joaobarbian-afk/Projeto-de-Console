using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console
{
    public class Pessoa
    {
        public int Idade { get; set; }
        
        public string Nome { get; set; }

        public string Apresentar()
        {
            return ($"\n \n Bom dia , Meu nome é {Nome} e tenho {Idade} anos, prazer em conhecer \n ");
        }
        
    }
}