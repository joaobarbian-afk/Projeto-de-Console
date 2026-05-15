using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console
{
    public class Produto
    {

        public string Nome { get; set; }
        public int Quantidade { get; set; }
        public double Preco { get; set; }

        public double ValorTotal()
        {
            return Quantidade * Preco;
        }

        public void AdicionarProduto(int qtd)
        {
            Quantidade = qtd + Quantidade;
        }

        public void RemoverProduto(int qtd2)
        {
            Quantidade = qtd2 - Quantidade;
        }
        public string Anunciamento()
        {
            return ($"Dados do Produto: nome {Nome}  preço R${Preco}  quantidade {Quantidade}");
        }
    }
}