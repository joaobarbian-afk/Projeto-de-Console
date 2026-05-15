using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console.models
{
    public class Pedido
    {
        
        public int Id { get; set; }
        public string Descricao { get; set; } 
        public int Quantidade { get; set; }
        public double PrecoUnitario { get; set; }

        public double CalcularValorTotal()
        {
            return PrecoUnitario * Quantidade;
        }
    }
}