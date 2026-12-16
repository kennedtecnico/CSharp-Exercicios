using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Linq;

// Realiza a leitura do arquivo CSV e armazena as palavras e suas categorias em uma lista.
static List<Palavra> LerArquivo()
{
    try
    {
        string caminho = "palavras.csv";
        string[] linhas = File.ReadAllLines(caminho);

        List<Palavra> palavras = new List<Palavra>();

        foreach (string linha in linhas)
        {
            string[] colunas = linha.Split(';');

            int tema = int.Parse(colunas[1]);

            Categoria categoria = (Categoria)tema;
            Palavra novaPalavra = new Palavra(colunas[0], categoria);

            palavras.Add(novaPalavra);

        }
        return palavras;

    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("Erro: o arquivo palavras.csv não foi encontrado.");
        return new List<Palavra>();
    }


}

List<Palavra> palavras = LerArquivo();

// Verifica se a lista está vazia 
if (palavras.Count == 0)
{
    Console.WriteLine("Nenhuma palavra encontrada. Encerrando o jogo...");
    return;
}

// Caso contrário, executa SortearPalavra() passando a lista preenchida
Palavra palavraSorteada = SortearPalavra(palavras);

// Sorteia uma categoria e depois sorteia uma palavra pertencente a categoria selecionada.
static Palavra SortearPalavra(List<Palavra> palavras)
{
    Random random = new Random();
    int categoriaSorteada =  random.Next(0,4);

    Categoria tema = (Categoria)categoriaSorteada;

    List<Palavra> palavrasFiltradas = palavras.Where(p => p.Categoria == tema).ToList();
    
    int numero = random.Next(0, palavrasFiltradas.Count);

    Palavra palavraSorteada = palavrasFiltradas[numero];
    return palavraSorteada;
}
    
// Apresenta o jogo, solicita o nome do jogador e permite selecionar a dificuldade.
static void IniciarJogo(Palavra palavraSorteada)
{
    Console.WriteLine("================================");
    Console.WriteLine("        JOGO DA FORCA");
    Console.WriteLine("================================");

    Console.WriteLine("Bem-vindo ao jogo!");
        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine();

    int tentativa = 0;

    while (true)
    {
        Console.WriteLine("1 - Facil = 7 Tent.");
        Console.WriteLine("2 - Medio = 6 Tent.");
        Console.WriteLine("3 - Dificil = 5 Tent.");
        Console.Write("Selecione a dificuldade desejada: ");
        
        string dificuldade = Console.ReadLine();
        Console.WriteLine("___________________________________________");

        // Verifica se a dificuldade informada pelo jogador é válida.
        if (int.TryParse(dificuldade, out tentativa))
        {
            if (tentativa >= 1 && tentativa <= 3)
            {
                break;
            }
            else
            {
                Console.WriteLine("Entrada inválida! Digite as opçoes 1, 2 ou 3.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida! Digite as opçoes 1, 2 ou 3.");
            continue;
            
        }

        
    }

    // Define a dificuldade do jogo de acordo com a opção selecionada pelo jogador.
    Dificuldade dificuldadeSelecionada = tentativa switch
    {
        1 => new Facil(),
        2 => new Normal(),
        3 => new Dificil(),
        _ => new Normal()
    };
    

    Console.WriteLine($"Categoria: {palavraSorteada.Categoria}");

    int qnt = palavraSorteada.Nome.Length;
    Console.WriteLine($"Quantidade de letras: {palavraSorteada.ContarLetras()}");

    Console.WriteLine("___________________________________________");

    // Oculta os caracteres da palavra sorteada que o jogador precisa descobrir.
    char[] palavraOculta = new char[qnt];
    for (int i = 0; i < qnt; i++)
    {
        if (char.IsWhiteSpace(palavraSorteada.Nome[i]))
        {
            palavraOculta[i] = ' ';
        }
        else
        {
            palavraOculta[i] = '_';
        }
        
    }

    Jogar(palavraSorteada, palavraOculta, dificuldadeSelecionada.Tentativas, nome);
   
}

IniciarJogo(palavraSorteada);

// Remove os acentos da palavra para facilitar a comparação das letras.
static string removerAcentos(string letraDigitada)
{
    string normalizado = letraDigitada.Normalize(NormalizationForm.FormD);
    var sb = new StringBuilder();

    foreach (char c in normalizado)
    {
        if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            sb.Append(c);
    }

    return sb.ToString().Normalize(NormalizationForm.FormC);
}

// Padroniza a letra informada pelo jogador para realizar a comparação com a palavra sorteada.
static char NormalizarLetra(char letra)
{
    string letraNormalizada = removerAcentos(letra.ToString()).ToUpper();
    return letraNormalizada[0];

}

// Controla o funcionamento do jogo, verificando as letras informadas, os acertos e as tentativas restantes.
static void Jogar(Palavra palavraSorteada, char[] palavraOculta, int tentativas, string nome)
{
    
    List<char> letrasUtilizadas = new List<char>();
    int tentativasUtilizadas = 0;

    ExibirPlacar(tentativas, tentativasUtilizadas, palavraOculta, letrasUtilizadas);

    while (true)
    {
        bool encontrou = false;

        Console.WriteLine("\nDigite uma letra ou número:");
        char teclaDigitada = Console.ReadKey().KeyChar;
        // Verifica se o jogador informou um caractere válido, podendo ser uma letra ou um número.
        if (!char.IsLetterOrDigit(teclaDigitada))
        {
            Console.WriteLine("\nDigite somente letras e números.");
            continue;
        }

        char letraDigitada = NormalizarLetra(teclaDigitada);

        Console.WriteLine();

        if ( letrasUtilizadas.Contains(letraDigitada))
        {
            Console.WriteLine("Você já utilizou esse caractere.");
            continue;
        }
        else
        {
            letrasUtilizadas.Add(letraDigitada);
        }

        // Percorre a palavra sorteada para verificar se o caractere informado está presente.
        foreach (char letras in palavraSorteada.Nome)
        {
            if (NormalizarLetra(letraDigitada) == NormalizarLetra(letras))
            {
                encontrou = true;
            }
        }

        if (encontrou)
        {
            Console.WriteLine("Caractere encontrado!");
        }
        else
        {
            Console.WriteLine("Caractere não encontrado!");
            tentativas--;
            tentativasUtilizadas++;
        }

        
        // Revela os caracteres da palavra que correspondem à tentativa do jogador.
        for (int i = 0; i < palavraSorteada.Nome.Length; i++)
        {
            if (NormalizarLetra(palavraSorteada.Nome[i]) == NormalizarLetra(letraDigitada))
            {
                palavraOculta[i] = palavraSorteada.Nome[i];
            }
        }

        ExibirPlacar(tentativas, tentativasUtilizadas, palavraOculta, letrasUtilizadas);

        if (tentativas == 0)
        {
            Console.WriteLine("Fim de jogo, você perdeu!");
            Console.WriteLine("A palavra era: " + palavraSorteada.Nome);
            break;
        }

        if (!new string(palavraOculta).Contains('_'))
        {
            Console.WriteLine("Fim de jogo, você venceu!");
            break;
        }
    }
}

// Exibe o placar com os resultados das partidas realizadas.
static void ExibirPlacar(int tentativas, int tentativasUtilizadas, char[] palavraOculta, List<char> letrasUtilizadas)
{
    Console.WriteLine("--- PLACAR ---");
    Console.WriteLine($"Tentativas restantes: {tentativas}");
    Console.WriteLine($"Tentativas utilizadas:{tentativasUtilizadas}");
    Console.WriteLine($"Letras e números utilizados: {string.Join(", ", letrasUtilizadas)} ");
    Console.WriteLine($"Palavra oculta: {string.Join(" ", palavraOculta)}");
}