
Console.WriteLine("=== SOMA E MÉDIA ===");

int quant = SolicitarQuantidade();
List<double> numeros = LerNumeros(quant);

double soma = CalcularSoma(numeros);
double media = CalcularMedia(soma, numeros.Count);

ExibirResultados(soma, media);

// Comparação usando LINQ
ExibirResultadosLinq(numeros);


// Solicita e valida a quantidade de números
static int SolicitarQuantidade()
{
    int quant;

    while (true)
    {
        Console.Write("Quantidade de números que deseja informar (3 a 10): ");

        if (int.TryParse(Console.ReadLine(), out quant) &&
            quant >= 3 && quant <= 10)
        {
            return quant;
        }

        Console.WriteLine("Digite um número inteiro entre 3 e 10.");
    }
}

// Lê os números e guarda todos em uma lista
static List<double> LerNumeros(int quant)
{
    List<double> numeros = new List<double>();

    for (int i = 0; i < quant; i++)
    {
        double numero;

        while (true)
        {
            Console.Write($"Número {i + 1}: ");

            if (double.TryParse(Console.ReadLine(), out numero))
            {
                break;
            }

            Console.WriteLine("Valor inválido! Digite um número válido.");
        }

        numeros.Add(numero);
    }

    return numeros;
}

// Recebe a lista e retorna a soma
static double CalcularSoma(List<double> numeros)
{
    double soma = 0;

    foreach (double numero in numeros)
    {
        soma += numero;
    }

    return soma;
}

// Recebe a soma e a quantidade e retorna a média
static double CalcularMedia(double soma, int quantidade)
{
    return soma / quantidade;
}

// Exibe os resultados calculados pelos nossos métodos
static void ExibirResultados(double soma, double media)
{
    Console.WriteLine("\n=== RESULTADOS ===");
    Console.WriteLine($"Soma: {soma}");
    Console.WriteLine($"Média: {media}");
}

// Exibe os resultados usando LINQ
static void ExibirResultadosLinq(List<double> numeros)
{
    Console.WriteLine("\n=== RESULTADOS COM LINQ ===");
    Console.WriteLine($"Soma: {numeros.Sum()}");
    Console.WriteLine($"Média: {numeros.Average()}");
}
                      
