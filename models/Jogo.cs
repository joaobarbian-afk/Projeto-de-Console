using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console.models
{
    public class Jogo
    {
        public string Nome { get; set; }
        public string Plataforma { get; set; }
        public int Pontuacao { get; set; }

        public void jogar()
        {
            Console.WriteLine("Iniciando jogo ...");
            Thread.Sleep(3000);
            Console.WriteLine("Jogo iniciado com sucesso !, espere 5 segundos para iniciar a fase.");

        }
        public void SalvarProgresso()
        {
            Console.WriteLine("\n Salvando jogo ...");
            Console.WriteLine("\n Salvando jogo ...");
            Console.WriteLine("\n Salvando jogo ...");
            Console.WriteLine("\n Salvando jogo ...");
            Console.WriteLine("\n Salvando jogo ...");
            Console.WriteLine("\n Salvando jogo ...");
            Thread.Sleep(3000);
            Console.WriteLine("jogo salvo com sucesso !");
        }

        public void MostrarPontuação()
        {
            Random rnd = new Random();
            rnd.Next(10, 10000000);

            Console.WriteLine($"Sua Pontuação foi de \n || {rnd} || \n ");
        }
    }
}