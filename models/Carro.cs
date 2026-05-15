using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console.models
{
    public class Carro
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string VelocidadeAtual { get; set; }

        public void Acelerar()
        {
            Console.WriteLine($"{Modelo} {Marca} \n ||Acelerando||\n");
        }

        public void Freiar()
        {
            Console.WriteLine("||Freiando||");
            Thread.Sleep(4000);
            Console.WriteLine("||Parado||");
        }
        public void MostrarVelocidade()
        {
            Random rnd = new Random();
            rnd.Next(10, 290);
            Console.WriteLine($"A velocidade do {Modelo} é de \n || {rnd}km/h || \n ");
        }
    }
}