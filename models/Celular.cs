using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console
{
    public class Celular
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Bateria { get; set; }

        public string Ligar()
        {
            return ($"\n|| {Marca}  {Modelo} Ligado ||");
        }

    public string Carregar()

        {
         return ($"\n||  {Marca}  {Modelo}  Desligado ||");
        }

        public string MostrarStatus()
        {
            return ($"\n  {Marca}  {Modelo} está ligado com {Bateria} de bateria .");
        }
    }
}