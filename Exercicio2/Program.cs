using System;
using System.Data;

namespace Exercicio2;

class Program
{
    static void addLivro(List<Livro> listaLivros) //ok
    {
        Livro novoLivro = new Livro();
        Console.Write("titulo:");
        novoLivro.titulo = Console.ReadLine();
        Console.Write("autor:");
        novoLivro.autor = Console.ReadLine();
        Console.Write("ano:");
        novoLivro.ano = int.Parse(Console.ReadLine());
        Console.Write("prateleira:");
        novoLivro.prateleira = int.Parse(Console.ReadLine());
        listaLivros.Add(novoLivro);
        Console.WriteLine("---");
    }
    /*Procure um livro por título, perguntando ao usuário qual tıtulo deseja buscar,
apresente o nome e em qual prateleira o mesmo se encontra.*/

    static bool buscarLivro(List<Livro> listaLivros, string titulo)
    {
        foreach (Livro l in listaLivros)
        {
            if (l.titulo == titulo)
            {
                Console.WriteLine("Dados do livro:");
                Console.WriteLine($"titulo do livro: {l.titulo}");
                Console.WriteLine($"autor do livro: {l.autor}");
                Console.WriteLine($"ano do livro: {l.ano}");
                Console.WriteLine($"prateleira do livro: {l.prateleira}");
                return true;
            }
        }// fim foreach 
        return false;
    }

    /*Mostre os dados de todos os livros cadastrados.*/
    static void mostrarLivros(List<Livro> listaLivros)
    {
        int posicao = 1;
        for (int i = 0; i < listaLivros.Count; i++)
        {
            Console.WriteLine($"Livro {posicao}");
            Console.WriteLine($"{listaLivros[i].titulo} - {listaLivros[i].autor} - {listaLivros[i].ano} - {listaLivros[i].prateleira}");
            posicao++;
        }

    }
    
    /*Leia um ano e apresente todos os livros mais novos que o ano lido.*/

    static int livrosMaisNovos(List<Livro> listaLivros)
    {
        
        Console.WriteLine("Digite o ano do seu livro:");
        anoDoLivro = int.Parse(Console.ReadLine());
        
            bool encontrou = false;
            foreach (Livro l in listaLivros)
            {
                if (l.ano > anoRef)
                {
                    Console.WriteLine($"{l.titulo} ({l.ano}) - {l.autor} - Prateleira {l.prateleira}");
                    encontrou = true;
                }
            }

            if (!encontrou)
                Console.WriteLine("Nenhum livro mais novo que esse ano foi encontrado.");
        

    }

    static int menu()
    {
        int opcao;
        Console.WriteLine("Sistema de cadastro de Livros:");
        Console.WriteLine("1-Adicionar Livro:");
        Console.WriteLine("2-Buscar Livro:");
        Console.WriteLine("3- Mostrar Livro:");
        Console.WriteLine("4- Encontrar livro pelo ano:");
        opcao = int.Parse(Console.ReadLine());
        return opcao;
    }
    
    static void Main()
    {
        List<Livro> listaLivros = new List<Livro>();
        int opcao = 0;

        do
        {
            opcao = menu();
            switch (opcao)
            {
                case 1:
                    addLivro(listaLivros);
                    break;
                case 2: Console.Write("titulo do livro:");
                   string titulo = Console.ReadLine();
                    bool encontrado = buscarLivro(listaLivros, titulo);
                    if (!encontrado)
                        Console.WriteLine("Livro não encontrado :(");
                    break;
                case 3:
                    mostrarLivros(listaLivros);
                    break;
                case 4:
                   livrosMaisNovos(listaLivros);
                    break;

                case 0:
                 Console.WriteLine("Encerrando...");
                    break;
                        
        
            }

            Console.ReadKey();
            Console.Clear();
        } while (opcao!= 0);
       
       

        

    }
}
