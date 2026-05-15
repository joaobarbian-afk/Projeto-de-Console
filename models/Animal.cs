using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console.models
{
    public class Animal
    {
        
        public string Nome { get; set; } 
        public string Especie { get; set; } 

        public void AnimalSom()
        {
            if (Especie.ToLower() == "cachorro")
            {
                Console.WriteLine($"{Nome} late: Au Au!");
            }
            else if (Especie.ToLower() == "gato")
            {
                Console.WriteLine($"{Nome} mia: Miau!");
            }
            else
            {
                Console.WriteLine($"{Nome} emite um som desconhecido.");
            }
        }

        public void EmitirSom()
        {
            Console.WriteLine($"{Nome} emite um som característico da espécie {Especie}.");
        }
    }
}