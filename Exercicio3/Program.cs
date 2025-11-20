/*Faça um programa que controla o consumo de energia dos eletrodomésticos de uma
casa: */ 
using System;
namespace Exercicio3;

class Program
{ 


static void addEletrodomestico(List<Eletro> listaEletrodomestico) //adicionar  
        {
            Eletro novoEletro = new Eletro();
            Console.Write("Nome:");
            novoEletro.nome = Console.ReadLine();
            Console.Write("Potencia KW:");
            novoEletro.potencia = double.Parse(Console.ReadLine());
            Console.Write("Quantidade de horas que ficou ligado:");
            novoEletro.horasPorDia = double.Parse(Console.ReadLine());
            listaEletrodomestico.Add(novoEletro);
            Console.WriteLine("--------");

        }

//listando 
static void mostrarEletro(List<Eletro> listaEletrodomesticos)
{
    int posicao = 1; 
    for(int i = 0; i<listaEletrodomesticos.Count; i++)
    {
        Console.WriteLine($"**Eletrodomestico{posicao}**");
        Console.WriteLine($"{listaEletrodomesticos[i].nome} - {listaEletrodomesticos[i].potencia} - {listaEletrodomesticos[i].horasPorDia}");
        posicao++;
    }
}

static void salvarDados(List<Eletro> listaEletrodomesticos, string nomeArquivo)
{
    using (StreamWriter writer = new StreamWriter(nomeArquivo))
    {
        foreach(Eletro e in listaEletrodomesticos)
        {
           writer.WriteLine($"{e.nome} , {e.potencia}, {e.horasPorDia}");
        } 
    }
    
    Console.WriteLine("dados salvos com sucesso!");

}

static void carregarDados(List<Eletro> listaEletrodomesticos, string nomeArquivo)
{
            if (File.Exists(nomeArquivo))
            {
                string[] linhas = File.ReadAllLines(nomeArquivo);
                foreach (string linha in linhas)
                {
                    string[] campos = linha.Split(',');
                    Eletro novoEletro = new Eletro();
                    novoEletro.nome = campos[0];
                    novoEletro.potencia =  double.Parse(campos[1]);
                    novoEletro.horasPorDia=  double.Parse(campos[2]);
                    
                    listaEletrodomesticos.Add(novoEletro);
                }
                Console.WriteLine("Dados carregados com sucesso!");
            }
            else
                Console.WriteLine("Arquivo não encontrado :(");

}



static bool buscarEletro(List<Eletro> listaEletrodomesticos, string nome)
{
    foreach(Eletro e in listaEletrodomesticos)
    {
        if(e.nome == nome)
        {
            Console.WriteLine("***Dados do Eletrodomestico***");
            Console.WriteLine($"Nome do eletrodomestico: {e.nome}");
            Console.WriteLine($"Potencia do eletrodomestico: {e.potencia}");
            Console.WriteLine($"Quantidade de horas que ficou ligado:{e.horasPorDia}");
            return true;
        }
    }
    return false; 
}

/*d. Permita buscar pelos eletrodomésticos que gastam mais que um valor X. */

static bool buscarPorConsumo(List<Eletro> listaEletrodomesticos, double limiteConsumo){
    bool encontrou = false;

    foreach (Eletro e in listaEletrodomesticos)
    {
        double consumo = e.potencia / e.horasPorDia;

        if(consumo > limiteConsumo)
        {
            Console.WriteLine("Eletrodomestico encontrado!");
            Console.WriteLine($"Nome do eletrodomestico: {e.nome}");
            Console.WriteLine($"Potencia do eletrodomestico: {e.potencia} KW");
            Console.WriteLine($"Quantidade de horas que ficou ligado:{e.horasPorDia} horas");
            encontrou = true;
        }

    }
    if(!encontrou)
    {
        Console.WriteLine($"Nenhum eletrodomestico consumiu mais que o {limiteConsumo}");


    }
    return encontrou; 
}

static void consumoTotal(List<Eletro> listaEletrodomesticos)
{
    if(listaEletrodomesticos.Count == 0){ 
    Console.WriteLine("Nenhum eletrodomestico cadastrado..");
    return; 
    }


Console.WriteLine("***Consumo total do seu eletrodomestico***:");
double totalDiario = 0;
double totalMensal = 0;


foreach(Eletro e in listaEletrodomesticos)
{
    double consumoDiario = e.potencia * e.horasPorDia / 1000; //tive auxilio da ia para calcular o consumo total. 
    double consumoMensal = consumoDiario * 30;
    
    totalDiario += consumoDiario;
    totalMensal += consumoMensal;

        Console.WriteLine($"Eletro:{e.nome}");
        Console.WriteLine($"Consumo diário:{consumoDiario:F2} kWh");
        Console.WriteLine($"Consumo mensal:{consumoMensal:F2} kWh\n");
    }

    Console.WriteLine("***TOTAL ***");
    Console.WriteLine($"Consumo diário total:{totalDiario:F2} kWh");
    Console.WriteLine($"Consumo mensal total:{totalMensal:F2} kWh");
}



static int menu()
    {
        Console.WriteLine("Controle de consumo de energia dos eletrodomesticos: ");
        Console.WriteLine("1- Adicionar eletrodomestico:"); //ok 
        Console.WriteLine("2- Listar eletrodomesticos:"); //ok 
        Console.WriteLine("3- Buscar eletrodomestico:"); //ok 
        Console.WriteLine("4- Buscar por consumo:"); //ok 
        Console.WriteLine("5- Mostrar o consumo diario e mensal:");
        Console.WriteLine("0- sair");
        int op = int.Parse(Console.ReadLine());
        return op;       
        
    }
   
    static  void Main()
        {
            List<Eletro> listaEletrodomesticos = new List<Eletro>();
            int opcao = 0;
            carregarDados(listaEletrodomesticos, "Eletro.txt");
            do
            {
                opcao = menu();
                switch (opcao)
                {
                    case 1:
                        addEletrodomestico(listaEletrodomesticos);
                        break;
                    case 2:
                        mostrarEletro(listaEletrodomesticos);
                        break;
                    case 3: Console.Write("Nome do eletrodomestico:");
                        string nomeEletro = Console.ReadLine();
                        bool encontrado = buscarEletro(listaEletrodomesticos, nomeEletro);
                        if (!encontrado)
                            Console.WriteLine(" Eletrodomestico não encontrado :(" );
                        break;
                    case 4: Console.Write("Digite o limite de consumo:");
                         double limiteConsumo = double.Parse(Console.ReadLine());
                         encontrado = buscarPorConsumo(listaEletrodomesticos, limiteConsumo);
                        if (!encontrado)
                        Console.WriteLine(" Eletrodomestico não encontrado :(" );
                        break;
                    case 5:
                      consumoTotal(listaEletrodomesticos);
                      break;
                    case 0:
                        salvarDados(listaEletrodomesticos, "Eletro.txt");
                        Console.WriteLine("Até mais ;)");
                        break;
                }
                Console.ReadKey();// pausa
                Console.Clear(); // limpa a tela
            } while (opcao != 0);

        }

    
}