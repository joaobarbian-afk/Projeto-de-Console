using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console
{
    public class Filme
    {
        public string Nome { get; set; }

        public double Duracao { get; set; }
        public string Genero { get; set; }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"\n O filme {Nome} tem a duração de {Duracao} minutos , e o gênero é de {Genero}. ");
        }
        public void IniciarFilme()
        {
            Console.WriteLine($"Iniciando o filme . Retorne após {Duracao} minutos.");
        }

    }
}