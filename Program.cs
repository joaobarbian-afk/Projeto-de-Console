
// // // // Console.WriteLine("\n entre com as medidas do triangulo X :");
// // // // double triangulo1A = double.Parse(Console.ReadLine()!);
// // // // double triangulo1B = double.Parse(Console.ReadLine()!);
// // // // double triangulo1C = double.Parse(Console.ReadLine()!);

// // // // Console.WriteLine("\n entre com as medidas do triangulo Y :");
// // // // double triangulo2A = double.Parse(Console.ReadLine()!);
// // // // double triangulo2B = double.Parse(Console.ReadLine()!);
// // // // double triangulo2C = double.Parse(Console.ReadLine()!);

// // // // //onde
// // // // double P1 = (triangulo1A + triangulo1B + triangulo1C) / 2;
// // // // double P2 = (triangulo2A + triangulo2B + triangulo2C) / 2;
// // // // // area
// // // // double RT1 = (P1 * (P1 - triangulo1A) * (P1 - triangulo1B) * (P1 - triangulo1C));
// // // // double RT2 = (P2 * (P1 - triangulo1A) * (P1 - triangulo2B) * (P1 - triangulo2C));

// // // // double Raiz1 = Math.Sqrt(RT1);
// // // // double Raiz2 = Math.Sqrt(RT2);

// // // // Console.WriteLine($"A area do triangulo X : {Raiz1}");
// // // // Console.WriteLine($"A area do triangulo Y : {Raiz2}");

// // // // if (Raiz1 > Raiz2)
// // // // {
// // // //     Console.WriteLine("o triangulo X é maior \n ");
// // // // }
// // // // else if (Raiz1==Raiz2)
// // // // {
// // // //     Console.WriteLine("\n o triangulo X é igual ao triangulo Y");
// // // // }
// // // // else
// // // // {
// // // //      Console.WriteLine("o triangulo Y é maior");
// // // // }

// using projeto_de_console;
// using projeto_de_console.models;

// // // Triangulo trianguloX = new Triangulo();
// // // Triangulo trianguloY = new Triangulo();

// // // Console.WriteLine("entre com os valores do triangulo X :");
// // // trianguloX.A = double.Parse(Console.ReadLine()!);
// // // trianguloX.B = double.Parse(Console.ReadLine()!);
// // // trianguloX.C = double.Parse(Console.ReadLine()!);


// // // Console.WriteLine("entre com os valores do triangulo Y :");
// // // trianguloY.A = double.Parse(Console.ReadLine()!);
// // // trianguloY.B = double.Parse(Console.ReadLine()!);
// // // trianguloY.C = double.Parse(Console.ReadLine()!);

// // // double areaX = trianguloX.CalcularArea();

// // // double areaY = trianguloX.CalcularArea();


// // // Console.WriteLine($"\n A area do triangulo X : {areaX}");
// // // Console.WriteLine($"A area do triangulo Y : {areaY}\n");

// // // if (areaX > areaY)
// // // {
// // //     Console.WriteLine("o triangulo X é maior \n ");
// // // }
// // // else if (areaX == areaY)
// // // {
// // //     Console.WriteLine("\n o triangulo X é igual ao triangulo Y");
// // // }
// // // else
// // // {
// // //     Console.WriteLine("o triangulo Y é maior");
// // // }



// // // Produto produto = new Produto();
// // // Console.WriteLine("\n Entre com os dados do produto :");
// // // int repeticao = 0;
// // // for (int i = 1; i > repeticao; i++)
// // // {



// // //     Console.WriteLine("sair do sistema ? : ");
// // //     string Resposta = Console.ReadLine()!;
// // //     if (Resposta == "sim")
// // //     {
// // //         i = 0;
// // //     }
// // //     else
// // //     {
// // //         Console.WriteLine("\n ok, continuando ... \n");
// // //     }

// // //     Console.WriteLine(" Nome :");
// // //     produto.Nome = Console.ReadLine()!;
// // //     Console.WriteLine(" Preço :");
// // //     produto.Preco = double.Parse(Console.ReadLine()!);
// // //     Console.WriteLine(" Quantidade :");
// // //     produto.Quantidade = int.Parse(Console.ReadLine()!);


// // //     Console.WriteLine(produto.Anunciamento());

// // //     Console.WriteLine("digite a quantidade de produtos totais a serem adicionados : ");
// // //     int qtd = int.Parse(Console.ReadLine()!);

// // //     produto.AdicionarProduto(qtd);

// // //     Console.WriteLine(produto.Anunciamento());

// // //     Console.WriteLine("digite o numero total de produtos para remover do estoque :");
// // //     int qtd2 = int.Parse(Console.ReadLine()!);

// // //     produto.RemoverProduto(qtd2);

// // //     Console.WriteLine(produto.Anunciamento());
// // // }


// // // Pessoa pessoa = new Pessoa();
// // // int repeticao = 0;
// // // for (int i = 1; i > repeticao; i++)
// // // {

// // //     Console.WriteLine("\n qual o seu nome :");
// // //     pessoa.Nome = Console.ReadLine()!;

// // //     Console.WriteLine("\n qual o sua idade :");
// // //     pessoa.Idade = int.Parse(Console.ReadLine()!);

// // //     Console.WriteLine(pessoa.Apresentar());

// // //     Console.WriteLine("sair do sistema ?");
// // //     string Resposta = Console.ReadLine()!;
// // //     if (Resposta == "Sim")
// // //     {
// // //         i = repeticao;
// // //     }
// // //     else
// // //     {
// // //         Console.WriteLine("\n Ok , continuando o loop .\n");
// // //     }
// // // }


// // // ContaCorrente conta = new ContaCorrente();



// // // Console.WriteLine("entre com o numero da conta :");
// // // conta.Numero = int.Parse(Console.ReadLine()!);


// // // Console.WriteLine("entre com o saldo da conta :");
// // // decimal valor = decimal.Parse(Console.ReadLine()!);

// // // int repeticao = 0;

// // // for (int i = 1; i > repeticao; i++)
// // // {


// // //     conta.Depositar(valor);
// // //     Console.WriteLine("deseja depositar ? ");
// // //     string Resposta1 = Console.ReadLine()!;
// // //     if (Resposta1 == "Sim")
// // //     {
// // //         Console.WriteLine("Qual a quantidade deseja depositar ?");
// // //         valor = decimal.Parse(Console.ReadLine()!);
// // //         conta.Depositar(valor);
// // //     }
// // //     else
// // //     {
// // //         Console.WriteLine("Ok, continuando...");
// // //     }

// // //     Console.WriteLine("deseja depositar ? ");
// // //     string Resposta2 = Console.ReadLine()!;
// // //     if (Resposta2 == "Sim")
// // //     {
// // //         Console.WriteLine("Qual a quantidade deseja Sacar ?");
// // //         valor = decimal.Parse(Console.ReadLine()!);
// // //         conta.Depositar(valor);
// // //     }
// // //     else
// // //     {
// // //         Console.WriteLine("Ok, continuando...");
// // //     }


// // //     conta.ApresentarConta();


// // // }


// // ////////////////////////////////////////////////////////////////////////////////////////////


// // ///  Exercícios de OOP (Programação Orientada a Objetos)

// // ## 1. Classe Celular

// // Crie uma classe **Celular** com os atributos:

// // * Marca
// // * Modelo
// // * Bateria

// // Crie métodos:

// // * Ligar()
// // * Carregar()
// // * MostrarStatus()





// // Celular celular = new Celular();
// // int repeticao =0;

// // for ( int i =1; i>repeticao; i++)
// // {Console.WriteLine("Sair do sistema ?");
// // string R = Console.ReadLine()!;

// //     if(R == "sim")
// //     {
// //         i=repeticao;
// //     }
// //     else
// //     {
// //         Console.WriteLine("Ok , continuando...");

// //     }

// // Console.WriteLine("entre com a marca do celular :");
// // celular.Marca = Console.ReadLine()!;

// // Console.WriteLine("entre com o modelo do celular :");
// // celular.Modelo = Console.ReadLine()!;

// // Console.WriteLine("entre com a bateria do celular :");
// // celular.Bateria = int.Parse(Console.ReadLine()!);

// // }
















// // ---

// // ## 2. Classe Filme

// // Crie uma classe **Filme** com:

// // * Título
// // * Gênero
// // * Duração

// // Crie métodos:

// // * ExibirInformacoes()
// // * IniciarFilme()



// // Filme filme = new Filme();
// // int repeticao = 0;
// // for (int i = 0; i > repeticao; i++)
// // {
// //     Console.WriteLine("entre com o Nome do filme : ");
// //     filme.Nome = Console.ReadLine()!;

// //     Console.WriteLine("entre a duração do filme em minutos: ");
// //     filme.Duracao = double.Parse(Console.ReadLine()!);

// //     Console.WriteLine("entre com o Gênero do filme : ");
// //     filme.Genero = Console.ReadLine()!;

// //     Console.WriteLine("Sair do sistema ?");
// //     string R = Console.ReadLine()!;

// //     if (R == "sim")
// //     {
// //         i = repeticao;
// //     }
// //     else
// //     {
// //         Console.WriteLine("Ok , continuando...");

// //     }
// // }






// // ---

// // ## 3. Classe Jogo

// // Crie uma classe **Jogo** com:

// // * Nome
// // * Plataforma
// // * Pontuacao

// // Crie métodos:

// // * Jogar()
// // * SalvarProgresso()
// // * MostrarPontuacao()

// // Jogo jogo = new Jogo();

// // int repeticao=0;
// // for (int i = 1; i > repeticao; i++)
// // {


// // Console.WriteLine("Gostaria de Abrir o jogo ? ");
// // string R = Console.ReadLine()!;

// // if (R == "sim ")
// // {
// //     Console.WriteLine("Abrindo o jogo ...");
// //     Console.WriteLine("||Jogo Aberto ||");
// // }
// //     else
// //     {
// //         Console.WriteLine("||Jogo Fechado||");
// //     }
// // Console.WriteLine("Inicar o jogo ? ");
// // string R1 = Console.ReadLine()!;

// // if (R1 == "sim")
// // {
// //     jogo.jogar();
// // }
// // else
// // {
// //     Console.WriteLine("Ok, Continuando...");
// // }

// // Console.WriteLine("\n||Jogo pausado ||\n Quer salvar o jogo ? ");
// // string R2 = Console.ReadLine()!;
// // if (R2 == "Sim")
// // {
// //     jogo.SalvarProgresso();
// // }
// // else
// // {
// //     Console.WriteLine("Ok, Continuando...");
// // }
// // Console.WriteLine("\n||Pontuação|| \n Mostrar pontuação ?");
// // string R3 = Console.ReadLine()!;
// // if (R3 == "Sim")
// // {
// //     jogo.SalvarProgresso();
// // }
// // else
// // {
// //     Console.WriteLine("Ok, Continuando...");
// // }
// // Console.WriteLine("Gostaria de fechar o jogo ? ");
// // string R4 = Console.ReadLine()!;
// // if (R4 == "Sim")
// // {
// //     Console.WriteLine($"Fechando o jogo ...");
// //     Console.WriteLine("Jogo fechado");
// // }
// // else
// // {
// //     Console.WriteLine("Ok, Reiniciando.");
// // }

// // }



// // ---

// // ## 4. Classe Carro

// // Crie uma classe **Carro** com:

// // * Marca
// // * Modelo
// // * VelocidadeAtual

// // Crie métodos:

// // * Acelerar()
// // * Frear()
// // * ExibirVelocidade()

// // Carro carro = new Carro();



// // int repeticao = 0;
// // for (int i = 1; i > repeticao; i++)
// // {


// //     Console.WriteLine("Acelerrar ? ");
// //     string R = Console.ReadLine()!;

// //     if (R == "sim ")
// //     {
// //         carro.Acelerar();
// //     }
// //     else
// //     {
// //         Console.WriteLine("||Carro a 10km/h||");
// //     }
// //     Console.WriteLine("Freiar ? ");
// //     string R1 = Console.ReadLine()!;

// //     if (R1 == "sim")
// //     {
// //         carro.Freiar();
// //     }
// //     else
// //     {
// //         Console.WriteLine("||Acelerando||");
// //     }
// //     Console.WriteLine("\n||Carro lento ||\n Quer acelerar o carro ? ");
// //     string R2 = Console.ReadLine()!;
// //     if (R2 == "Sim")
// //     {
// //         Console.WriteLine("Acelerando");
// //     }
// //     else
// //     {
// //         Console.WriteLine("||Continuando na mesma velocidade||");
// //     }
// //     Console.WriteLine("Sair do carro ?? ");
// //     string R4 = Console.ReadLine()!;
// //     if (R4 == "Sim")
// //     {
// //         Console.WriteLine("|| Saindo do veiculo ||");
// //     }
// //     else
// //     {
// //         Console.WriteLine("|| Acelerando ||");
// //     }

// // }

// // ---

// // ## 5. Classe Aluno

// // Crie uma classe **Aluno** com:

// // * Nome
// // * Nota1
// // * Nota2

// // Crie método para:

// // * Calcular média
// // * Verificar se aprovado (média >= 7)

// // Aluno aluno = new Aluno();


// // Console.WriteLine("entre com o nome do aluno :");
// // aluno.Nome = Console.ReadLine()!;

// // Console.WriteLine("entre com a 1ª nota do aluno :");
// // aluno.Nota1 =double.Parse( Console.ReadLine()!);

// // Console.WriteLine("entre com 2ª nota do aluno :");
// // aluno.Nota2 = double.Parse( Console.ReadLine()!);

// // Console.WriteLine("Ele está :");

// // aluno.CalcularMedia();

// // ---

// // ## 6. Classe Retangulo

// // Crie uma classe **Retangulo** com:

// // * Base
// // * Altura

// // Crie métodos:

// // * CalcularÁrea()
// // * CalcularPerímetro()

// // Retangulo retangulo =new Retangulo();

// // Console.WriteLine("entre com a Base :");
// // retangulo.Base = double.Parse(Console.ReadLine()!);



// // Console.WriteLine("entre com a Altura :");
// // retangulo.Altura = double.Parse(Console.ReadLine()!);


// // Console.WriteLine($"A area é : \n|| {retangulo.CalcularArea()} ||");

// // Console.WriteLine($"O perimetro é : \n|| {retangulo.CalcularPerimetro()} ||");

// // ---

// // ## 7. Classe Funcionario

// // Crie uma classe **Funcionario** com:

// // * Nome
// // * Salário

// // Crie método para:

// // * Aumentar salário em porcentagem
// // * Exibir dados

// Funcionario funcionario = new Funcionario();




// // ---

// // ## 8. Classe Livro

// // Crie uma classe **Livro** com:

// // * Título
// // * Autor
// // * Disponivel (true/false)

// // Crie métodos:

// // * Emprestar livro
// // * Devolver livro


// Livro livro = new Livro();


// // ---

// // ## 9. Classe Animal

// // Crie uma classe **Animal** com:

// // * Nome
// // * Espécie

// // Crie método:

// // * EmitirSom()

// // (Exemplo: Cachorro = Au Au, Gato = Miau)

// Animal animal = new Animal();



// // ---




// // ## 10. Classe Pedido

// // Crie uma classe **Pedido** com:

// // * Número
// // * Produto
// // * Quantidade
// // * PreçoUnitario

// // Crie método:

// // * CalcularTotal()

// // ---

// // TESTE
// // Crie uma classe **SistemaLoja** que permita cadastrar vários produtos em uma lista e mostrar todos eles.


// SistemaLoja sistemaLoja = new SistemaLoja();


// // ---