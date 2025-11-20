using System;
using System.Collections.Generic;

namespace Exercicio4
{
    class Program
    {
    

        static bool BuscarTitulo(List<Jogo> listaJogos, string titulo)
        {
            foreach (Jogo j in listaJogos)
            {
                if (j.titulo == titulo)
                {
                    Console.WriteLine($"Título: {j.titulo}");
                    Console.WriteLine($"Console: {j.console}");
                    Console.WriteLine($"Ano: {j.ano}");
                    Console.WriteLine($"Ranking: {j.ranking}");
                    Console.WriteLine($"Emprestado: {j.emprestimo.emprestado}");
                    return true;
                }
            }

            return false;
        }

        static void EmprestarJogo(List<Jogo> listaJogos, string titulo)
        {
            foreach (Jogo j in listaJogos)
            {
                if (j.titulo == titulo)
                {
                    if (j.emprestimo.emprestado == 'S')
                    {
                        Console.WriteLine("Esse jogo já está emprestado!");
                        return;
                    }

                    Console.Write("Nome da pessoa: ");
                    j.emprestimo.nomePessoa = Console.ReadLine();
                    j.emprestimo.data = DateTime.Now.ToString("dd/MM/yyyy"); //pesquisei como pegar a data atual e formata-la
                    j.emprestimo.emprestado = 'S';

                    Console.WriteLine("Jogo emprestado com sucesso!");
                    return;
                }
            }

            Console.WriteLine("Jogo não encontrado.");
        }

        static void DevolverJogo(List<Jogo> listaJogos, string titulo)
        {
            foreach (Jogo j in listaJogos)
            {
                if (j.titulo == titulo)
                {
                    if (j.emprestimo.emprestado == 'N')
                    {
                        Console.WriteLine("Esse jogo já está devolvido.");
                        return;
                    }

                    j.emprestimo.emprestado = 'N';
                    j.emprestimo.nomePessoa = "";
                    j.emprestimo.data = "";

                    Console.WriteLine("Jogo devolvido com sucesso!");
                    return;
                }
            }

            Console.WriteLine("Jogo não encontrado.");
        }

        static void MostrarEmprestados(List<Jogo> listaJogos)
        {
            Console.WriteLine("\n=== Jogos Emprestados ===");

            foreach (Jogo j in listaJogos)
            {
                if (j.emprestimo.emprestado == 'S')
                {
                    Console.WriteLine($"Título: {j.titulo}, Para: {j.emprestimo.nomePessoa}, Data: {j.emprestimo.data}");
                }
            }
        }

        static int menu()
        {
            Console.WriteLine("=== Menu de Opções ===");
            Console.WriteLine("1. Procurar por título");
            Console.WriteLine("2. Emprestar jogo");
            Console.WriteLine("3. Devolver jogo");
            Console.WriteLine("4. Mostrar jogos emprestados");
            Console.WriteLine("0. Sair");
            int op = int.Parse(Console.ReadLine());
            return op;       
        
        }

        
        static void Main()
        {
            List<Jogo> listaJogos = new List<Jogo>();

            Console.Write("Digite o número de jogos: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Jogo j = new Jogo();
                j.emprestimo = new Emprestimo();

                Console.WriteLine($"*** Cadastro do Jogo {i + 1} ***");
                Console.Write("Título: ");
                j.titulo = Console.ReadLine();
                Console.Write("Console: ");
                j.console = Console.ReadLine();
                Console.Write("Ano: ");
                j.ano = int.Parse(Console.ReadLine());
                Console.Write("Ranking: ");
                j.ranking = int.Parse(Console.ReadLine());
                j.emprestimo.emprestado = 'N';
                listaJogos.Add(j);
            }

            int opcao;

            do
            {
                opcao = menu();
                string titulo;

                switch (opcao)
                {
                    case 1:
                        Console.Write("Título do jogo: ");
                        titulo = Console.ReadLine();
                        bool encontrado = BuscarTitulo(listaJogos, titulo);
                        if (!encontrado)
                            Console.WriteLine("Jogo não encontrado.");
                        break;

                    case 2:
                        Console.Write("Título do jogo para emprestar: ");
                        titulo = Console.ReadLine();
                        EmprestarJogo(listaJogos, titulo);
                        break;

                    case 3:
                        Console.Write("Título do jogo para devolver: ");
                        titulo = Console.ReadLine();
                        DevolverJogo(listaJogos, titulo);
                        break;

                    case 4:
                        MostrarEmprestados(listaJogos);
                        break;

                    case 0:
                        Console.WriteLine("Saindo...");
                        break;

                }

            } while (opcao != 0);
        }
    }

    
    
}
