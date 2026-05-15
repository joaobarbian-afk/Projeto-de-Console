using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console.models
{
    public class Funcionario
    {
        public string Nome { get; set; } 
        public double Salario { get; set; }

        public double Salarioporcentagem(double percentual)
        {
            return Salario + (Salario * percentual / 100);
        }
        public void ExibirDados()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Salário: {Salario:C}");
        }
    }
}