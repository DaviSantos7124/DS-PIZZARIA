using System;
using System.Collections.Generic;

namespace DS___Pizzaria
{
    class Program
    {
        static void Main()
        {
            Cliente cliente = new Cliente();
            List<Produto> pedido = new List<Produto>();

            Console.Clear();
            Console.WriteLine("========= PIZZARIA =========");

            Console.Write("\nDeseja fazer cadastro? (S/N): ");
            string resposta = Console.ReadLine().ToUpper();

            if (resposta != "S")
            {
                Console.WriteLine("\nSistema fechado.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine("============== - CADASTRO - ==============");

            Console.Write("\nDigite seu nome: ");
            cliente.Nome = Console.ReadLine();

            string cpf;

            do
            {
                Console.Write("Digite seu CPF: ");
                cpf = Console.ReadLine();

                if (!ValidarCPF(cpf))
                {
                    Console.WriteLine("CPF inválido! Digite novamente.\n");
                }

            } while (!ValidarCPF(cpf));

            cliente.CPF = FormatarCPF(cpf);

            Console.WriteLine("\nCadastro feito com sucesso!");
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();

            Console.Clear();
            Console.Write("\nDeseja acessar o cadastro? (S/N): ");
            resposta = Console.ReadLine().ToUpper();

            if (resposta != "S")
            {
                Console.WriteLine("\nSistema fechado.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine("================ - CADASTRO - ===============");
            Console.WriteLine("Nome: " + cliente.Nome);
            Console.WriteLine("CPF: " + cliente.CPF);

            Console.WriteLine("\nPressione qualquer tecla para ir ao menu...");
            Console.ReadKey();

            int opcao;

            do
            {
                Console.Clear();
                Console.WriteLine("==== - O QUE VOCÊ DESEJA? - ====");
                Console.WriteLine("1 - Pizza");
                Console.WriteLine("2 - Esfiha");
                Console.WriteLine("3 - Bebida");
                Console.WriteLine("4 - Ver valor final da compra");
                Console.WriteLine("0 - Fechar sistema");
                Console.Write("\nEscolha: ");

                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        EscolherPizza(pedido);
                        break;

                    case 2:
                        EscolherEsfiha(pedido);
                        break;

                    case 3:
                        EscolherBebida(pedido);
                        break;

                    case 4:
                        MostrarPedido(cliente, pedido);
                        break;

                    case 0:
                        Console.Clear();
                        MostrarPedido(cliente, pedido);
                        Console.WriteLine("\nSistema fechado.");
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida!");
                        Console.ReadKey();
                        break;
                }

            } while (opcao != 0);
        }

        static string SomenteNumeros(string texto)
        {
            string numeros = "";

            foreach (char c in texto)
            {
                if (char.IsDigit(c))
                {
                    numeros += c;
                }
            }

            return numeros;
        }

        static bool ValidarCPF(string cpf)
        {
            cpf = SomenteNumeros(cpf);

            if (cpf.Length != 11)
                return false;

            bool todosIguais = true;

            for (int i = 1; i < cpf.Length; i++)
            {
                if (cpf[i] != cpf[0])
                {
                    todosIguais = false;
                    break;
                }
            }

            if (todosIguais)
                return false;

            int soma = 0;

            for (int i = 0; i < 9; i++)
            {
                soma += (cpf[i] - '0') * (10 - i);
            }

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            soma = 0;

            for (int i = 0; i < 10; i++)
            {
                soma += (cpf[i] - '0') * (11 - i);
            }

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            return cpf[9] - '0' == digito1 && cpf[10] - '0' == digito2;
        }

        static string FormatarCPF(string cpf)
        {
            cpf = SomenteNumeros(cpf);

            return cpf.Substring(0, 3) + "." +
                   cpf.Substring(3, 3) + "." +
                   cpf.Substring(6, 3) + "-" +
                   cpf.Substring(9, 2);
        }

        static void EscolherPizza(List<Produto> pedido)
        {
            Console.Clear();
            Console.WriteLine("====== - SABORES DE PIZZA - ======");
            Console.WriteLine("1 - Calabresa - R$45,00");
            Console.WriteLine("2 - Mussarela - R$40,00");
            Console.WriteLine("3 - Portuguesa - R$50,00");
            Console.WriteLine("4 - Frango com Catupiry - R$55,00");
            Console.WriteLine("0 - Voltar");
            Console.Write("\nEscolha o sabor: ");

            int escolha = int.Parse(Console.ReadLine());

            if (escolha == 0)
                return;

            Console.Write("Quantidade: ");
            int quantidade = int.Parse(Console.ReadLine());

            for (int i = 0; i < quantidade; i++)
            {
                Pizza pizza = new Pizza();

                switch (escolha)
                {
                    case 1:
                        pizza.Nome = "Pizza";
                        pizza.Sabor = "Calabresa";
                        pizza.Tamanho = "Grande";
                        pizza.Descricao = "Molho de tomate, queijo mussarela e calabresa";
                        pizza.Preco = 45;
                        break;

                    case 2:
                        pizza.Nome = "Pizza";
                        pizza.Sabor = "Mussarela";
                        pizza.Tamanho = "Grande";
                        pizza.Descricao = "Molho de tomate e queijo mussarela";
                        pizza.Preco = 40;
                        break;

                    case 3:
                        pizza.Nome = "Pizza";
                        pizza.Sabor = "Portuguesa";
                        pizza.Tamanho = "Grande";
                        pizza.Descricao = "Presunto, queijo, cebola, ovo e ervilha";
                        pizza.Preco = 50;
                        break;

                    case 4:
                        pizza.Nome = "Pizza";
                        pizza.Sabor = "Frango com Catupiry";
                        pizza.Tamanho = "Grande";
                        pizza.Descricao = "Frango desfiado com catupiry";
                        pizza.Preco = 55;
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.ReadKey();
                        return;
                }

                pedido.Add(pizza);
            }

            Console.WriteLine("\n" + quantidade + " pizza(s) adicionada(s) ao pedido!");
            Console.ReadKey();
        }

        static void EscolherEsfiha(List<Produto> pedido)
        {
            Console.Clear();
            Console.WriteLine("===== - SABORES DE ESFIHA - =====");
            Console.WriteLine("1 - Carne - R$8,00");
            Console.WriteLine("2 - Queijo - R$7,00");
            Console.WriteLine("3 - Frango - R$9,00");
            Console.WriteLine("4 - Chocolate - R$10,00");
            Console.WriteLine("0 - Voltar");
            Console.Write("\nEscolha o sabor: ");

            int escolha = int.Parse(Console.ReadLine());

            if (escolha == 0)
                return;

            Console.Write("Quantidade: ");
            int quantidade = int.Parse(Console.ReadLine());

            for (int i = 0; i < quantidade; i++)
            {
                Esfiha esfiha = new Esfiha();

                switch (escolha)
                {
                    case 1:
                        esfiha.Nome = "Esfiha";
                        esfiha.Sabor = "Carne";
                        esfiha.Descricao = "Esfiha aberta recheada com carne temperada";
                        esfiha.Preco = 8;
                        break;

                    case 2:
                        esfiha.Nome = "Esfiha";
                        esfiha.Sabor = "Queijo";
                        esfiha.Descricao = "Esfiha aberta recheada com queijo";
                        esfiha.Preco = 7;
                        break;

                    case 3:
                        esfiha.Nome = "Esfiha";
                        esfiha.Sabor = "Frango";
                        esfiha.Descricao = "Esfiha aberta recheada com frango desfiado";
                        esfiha.Preco = 9;
                        break;

                    case 4:
                        esfiha.Nome = "Esfiha";
                        esfiha.Sabor = "Chocolate";
                        esfiha.Descricao = "Esfiha doce recheada com chocolate";
                        esfiha.Preco = 10;
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.ReadKey();
                        return;
                }

                pedido.Add(esfiha);
            }

            Console.WriteLine("\n" + quantidade + " esfiha(s) adicionada(s) ao pedido!");
            Console.ReadKey();
        }

        static void EscolherBebida(List<Produto> pedido)
        {
            Console.Clear();
            Console.WriteLine("======= - BEBIDAS - =======");
            Console.WriteLine("1 - Coca-Cola 2L - R$10,00");
            Console.WriteLine("2 - Guaraná 2L - R$8,00");
            Console.WriteLine("3 - Água 500ml - R$4,00");
            Console.WriteLine("4 - Suco - R$7,00");
            Console.WriteLine("0 - Voltar");
            Console.Write("\nEscolha a bebida: ");

            int escolha = int.Parse(Console.ReadLine());

            if (escolha == 0)
                return;

            Console.Write("Quantidade: ");
            int quantidade = int.Parse(Console.ReadLine());

            for (int i = 0; i < quantidade; i++)
            {
                Bebida bebida = new Bebida();

                switch (escolha)
                {
                    case 1:
                        bebida.Nome = "Coca-Cola";
                        bebida.Marca = "Coca-Cola";
                        bebida.Tamanho = "2L";
                        bebida.Descricao = "Refrigerante sabor coca cola";
                        bebida.Preco = 10;
                        break;

                    case 2:
                        bebida.Nome = "Guaraná";
                        bebida.Marca = "Antarctica";
                        bebida.Tamanho = "2L";
                        bebida.Descricao = "Refrigerante sabor guaraná";
                        bebida.Preco = 8;
                        break;

                    case 3:
                        bebida.Nome = "Água";
                        bebida.Marca = "Crystal";
                        bebida.Tamanho = "500ml";
                        bebida.Descricao = "Água mineral sem gás";
                        bebida.Preco = 4;
                        break;

                    case 4:
                        bebida.Nome = "Suco";
                        bebida.Marca = "Natural";
                        bebida.Tamanho = "500ml";
                        bebida.Descricao = "Suco natural de frutas";
                        bebida.Preco = 7;
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.ReadKey();
                        return;
                }

                pedido.Add(bebida);
            }

            Console.WriteLine("\n" + quantidade + " bebida(s) adicionada(s) ao pedido!");
            Console.ReadKey();
        }

        static void MostrarPedido(Cliente cliente, List<Produto> pedido)
        {
            Console.Clear();
            Console.WriteLine("======== - COMPRA FINAL - ========");
            Console.WriteLine("Cliente: " + cliente.Nome);
            Console.WriteLine("CPF: " + cliente.CPF);

            double total = 0;

            Console.WriteLine("\nProdutos:");

            if (pedido.Count == 0)
            {
                Console.WriteLine("Nenhum produto adicionado.");
            }
            else
            {
                foreach (Produto item in pedido)
                {
                    item.Mostrar();
                    total += item.Preco;
                }
            }

            Console.WriteLine("\nQuantidade de itens: " + pedido.Count);
            Console.WriteLine("Valor final: R$ " + total.ToString("F2"));

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}