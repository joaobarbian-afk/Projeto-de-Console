using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console.models
{
    public class Aluno
    {
        
        public string Nome { get; set; } 
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }


        public double CalcularMedia()
        {
            return (Nota1 + Nota2) / 2;
        }
        public string VerificarAprovacao()
        {
            double media = CalcularMedia();
            if (media >= 7)
            {
                return "||Aprovado||";
            }
            else
            {
                return "||Reprovado||";
            }
    }
    }
}