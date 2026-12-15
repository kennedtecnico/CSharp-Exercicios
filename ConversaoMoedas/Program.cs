using System.Globalization;

// Declara as culturas das moedas
CultureInfo brasil = new CultureInfo("pt-BR");
CultureInfo EUA = new CultureInfo("en-US");
CultureInfo Alemanha = new CultureInfo("de-DE");
CultureInfo Japao = new CultureInfo("ja-JP");
CultureInfo ReinoUnido = new CultureInfo("en-GB");

Moeda moedaOrigem = Menu();
Moeda moedaDestino = Menu();



// Identifica a cultura da moeda de origem
CultureInfo culturaOrigem = moedaOrigem switch
{
    Moeda.Real => brasil,
    Moeda.Dolar => EUA,
    Moeda.Euro => Alemanha,
    Moeda.Iene => Japao,
    Moeda.Libra => ReinoUnido,
    _ => throw new ArgumentOutOfRangeException(nameof(moedaOrigem))
};

// Identifica a cultura da moeda de destino
CultureInfo culturaDestino = moedaDestino switch
{
    Moeda.Real => brasil,
    Moeda.Dolar => EUA,
    Moeda.Euro => Alemanha,
    Moeda.Iene => Japao,
    Moeda.Libra => ReinoUnido,
    _ => throw new ArgumentOutOfRangeException(nameof(moedaDestino))
};

// Solicita o valor na moeda de origem
decimal valor = SolicitarValor(culturaOrigem, moedaOrigem);

// Faz a conversão
decimal resultado = ConverterMoeda(valor, moedaOrigem, moedaDestino);

// Exibe o resultado na cultura da moeda de destino
ExibirResultado(resultado, culturaDestino);


// Exibe a moeda de origem e destino escolhidas
Console.WriteLine($"Moeda de origem: {moedaOrigem}");
Console.WriteLine($"Moeda de destino: {moedaDestino}");



static decimal SolicitarValor(CultureInfo cultura, Moeda moedaEscolhida)
{
    while (true)
    {
        Console.Write($"Digite o valor em {moedaEscolhida} que deseja converter: ");
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, cultura, out decimal valor))
        {
            return valor;
        }
        else Console.WriteLine("Valor invalido");
    }
}



static decimal ConverterMoeda(decimal valor, Moeda moedaOrigem, Moeda moedaDestino)
{
    decimal dolar = 4.50m;
    decimal euro = 6.20m;
    decimal iene = 0.052m;
    decimal libra = 6.95m;

    decimal valorEmReal;

    // Primeiro converte a moeda de origem para Real
    switch (moedaOrigem)
    {
        case Moeda.Real:
            valorEmReal = valor;
            break;

        case Moeda.Dolar:
            valorEmReal = valor * dolar;
            break;

        case Moeda.Euro:
            valorEmReal = valor * euro;
            break;

        case Moeda.Iene:
            valorEmReal = valor * iene;
            break;

        case Moeda.Libra:
            valorEmReal = valor * libra;
            break;

        default:
            throw new ArgumentOutOfRangeException(nameof(moedaOrigem));
    }

    // Depois converte o Real para a moeda de destino
    switch (moedaDestino)
    {
        case Moeda.Real:
            return valorEmReal;

        case Moeda.Dolar:
            return valorEmReal / dolar;

        case Moeda.Euro:
            return valorEmReal / euro;

        case Moeda.Iene:
            return valorEmReal / iene;

        case Moeda.Libra:
            return valorEmReal / libra;

        default:
            throw new ArgumentOutOfRangeException(nameof(moedaDestino));
    }
}




static void ExibirResultado(decimal valor,  CultureInfo cultura)
{
    Console.WriteLine($"Valor convertido: {valor.ToString("C", cultura)}");
}

static Moeda Menu()
{
    int moeda;

    while (true)
    {
        Console.WriteLine("=== MOEDA PARA CONVERTER ===");
        Console.WriteLine("0 - Real (R$)");
        Console.WriteLine("1 - dólar ( $ ) = R$ 4,50");
        Console.WriteLine("2 - euro ( € ) = R$ 6,20");
        Console.WriteLine("3 - iene ( ¥ ) = R$ 0,052");
        Console.WriteLine("4 - libra ( £ ) = R$ 6,95");

        Console.Write("Digite a moeda desejada: ");
        if (int.TryParse(Console.ReadLine(), out moeda))
        {
            if (moeda >= 0 && moeda <= 4)
            {
                return (Moeda)moeda;
            }
        }

        Console.WriteLine("Opção invalida. Digite a opção 0 a 4.");
    }
}

enum Moeda
{   
    Real = 0,
    Dolar = 1,
    Euro = 2,
    Iene = 3,
    Libra = 4
}
