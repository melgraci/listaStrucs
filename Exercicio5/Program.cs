using System;
using System.Collections.Generic;
using System.IO;

namespace Exercicio5
{
class Atividade5
{
    static int exibirMenu()
    {
        Console.WriteLine("--- Lista de Interações ---");
        Console.WriteLine("1 - Registrar Animais");
        Console.WriteLine("2 - Listar os animais para abate");
        Console.WriteLine("3 - Calcular o total de leite produzido na semana");
        Console.WriteLine("4 - Calcular o total de alimento consumido por semana");
        Console.WriteLine("0 - Sair");

        int opcao = int.Parse(Console.ReadLine());
        return opcao;
    }

    static void registrarAnimal(List<Gado> listaAnimais, List<DataNascimento> listaNascimentos)
    {
        Console.WriteLine("--- Registrando Animal ---");
        Console.Write("Código do animal: ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Quantidade de leite produzida por semana (em litros): ");
        float leitePorSemana = float.Parse(Console.ReadLine());
        Console.Write("Quantidade de alimento consumido por semana (em kg): ");
        float alimentoPorSemana = float.Parse(Console.ReadLine());
        Console.Write("Mês de nascimento do animal: ");
        int mesNascimento = int.Parse(Console.ReadLine());
        Console.Write("Ano de nascimento do animal: ");
        int anoNascimento = int.Parse(Console.ReadLine());
        Console.Write("Este animal será destinado ao abate? (S/N): ");
        char vaiParaAbate = char.Parse(Console.ReadLine().ToUpper());
        DataNascimento novoNascimento = new DataNascimento(mesNascimento, anoNascimento);
        Gado novoAnimal = new Gado(id, leitePorSemana, alimentoPorSemana, vaiParaAbate, novoNascimento);
        listaAnimais.Add(novoAnimal);
        Console.WriteLine("Dados do animal registrados com sucesso!");
    }

    static void atualizarAbate(List<Gado> listaAnimais)
    {
        int anoAtual = DateTime.Now.Year; 

        foreach (Gado animal in listaAnimais)
        {
            if (anoAtual - animal.nascimento.ano > 5 || animal.leitePorSemana < 40)
            {
                animal.vaiParaAbate = 'S';
            }
            else
            {
                animal.vaiParaAbate = 'N';
            }
        }
    }

    static void calcularTotalLeite(List<Gado> listaAnimais)
    {
        float totalLeite = 0;

        foreach (Gado animal in listaAnimais)
        {
            totalLeite += animal.leitePorSemana;
        }

        Console.WriteLine($"O total de leite produzido semanalmente é {totalLeite} litros.");
    }

    static void calcularTotalAlimento(List<Gado> listaAnimais)
    {
        float totalAlimento = 0;

        foreach (Gado animal in listaAnimais)
        {
            totalAlimento += animal.alimentoPorSemana;
        }

        Console.WriteLine($"O total de alimento consumido semanalmente é {totalAlimento} kg.");
    }

    static void listarAnimaisAbate(List<Gado> listaAnimais)
    {
        Console.WriteLine("* Animais para Abate *");

        foreach (Gado animal in listaAnimais)
        {
            if (animal.vaiParaAbate == 'S')
            {
                Console.WriteLine($"Código do animal: {animal.id}");
                Console.WriteLine($"Leite produzido por semana: {animal.leitePorSemana} litros");
                Console.WriteLine($"Alimento consumido por semana: {animal.alimentoPorSemana} kg");
                Console.WriteLine($"Mês de nascimento: {animal.nascimento.mes}");
                Console.WriteLine($"Ano de nascimento: {animal.nascimento.ano}");
               
            }
        }
    }

    static void salvarDados(List<Gado> listaAnimais, string caminhoArquivo)
    {
        using (StreamWriter sw = new StreamWriter(caminhoArquivo))
        {
            foreach (Gado animal in listaAnimais)
            {
                sw.WriteLine($"{animal.id}|{animal.leitePorSemana}|{animal.alimentoPorSemana}|{animal.vaiParaAbate}|{animal.nascimento.mes}|{animal.nascimento.ano}");
            }
        }

        Console.WriteLine("Dados salvos com sucesso!");
    }

    static void carregarDados(List<Gado> listaAnimais, string caminhoArquivo)
    {
        if (File.Exists(caminhoArquivo))
        {
            using (StreamReader sr = new StreamReader(caminhoArquivo))
            {
                string linha;

                while ((linha = sr.ReadLine()) != null)
                {
                    string[] dados = linha.Split('|');

                    int id = int.Parse(dados[0]);
                    float leitePorSemana = float.Parse(dados[1]);
                    float alimentoPorSemana = float.Parse(dados[2]);
                    char vaiParaAbate = char.Parse(dados[3]);
                    int mes = int.Parse(dados[4]);
                    int ano = int.Parse(dados[5]);

                    DataNascimento nascimento = new DataNascimento(mes, ano);
                    Gado animalCarregado = new Gado(id, leitePorSemana, alimentoPorSemana, vaiParaAbate, nascimento);

                    listaAnimais.Add(animalCarregado);
                }
            }

            Console.WriteLine("Dados carregados com sucesso!");
        }
    }

    static void Main()
    {
        List<Gado> listaAnimais = new List<Gado>();
        List<DataNascimento> listaNascimentos = new List<DataNascimento>();
        string caminhoArquivo = "animais.txt";

        carregarDados(listaAnimais, caminhoArquivo);

        bool continuar = true;

        while (continuar)
        {
            int opcao = exibirMenu();

            switch (opcao)
            {
                case 0:
                    Console.WriteLine("Fim do programa.");
                    salvarDados(listaAnimais, caminhoArquivo);
                    continuar = false;
                    break;

                case 1:
                    registrarAnimal(listaAnimais, listaNascimentos);
                    break;

                case 2:
                    listarAnimaisAbate(listaAnimais);
                    break;

                case 3:
                    calcularTotalLeite(listaAnimais);
                    break;

                case 4:
                    calcularTotalAlimento(listaAnimais);
                    break;

                
            }

            if (continuar)
            {
                
            }
        }
    }
}
}