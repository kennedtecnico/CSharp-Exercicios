string player1;
string player2;
int pointsPlayer1 = 0;
int pointsPlayer2 = 0;
int qntsRounds = SolicitarQuantidadeRounds();

SolicitarNomes(out player1, out player2);

// Exibe o placar inicial
ExibirPlacar(player1, pointsPlayer1, player2, pointsPlayer2);

// Inicia as três rodadas
Rodadas(player1, ref pointsPlayer1, player2, ref pointsPlayer2, qntsRounds);

// Exibe o resultado final
ExibirResultadoFinal(player1, pointsPlayer1, player2, pointsPlayer2);




static void SolicitarNomes(out string player1, out string player2)
{
    while (true)
    {
        Console.Write("Nome do jogador 1: ");
        player1 = Console.ReadLine();

        Console.Write("Nome do jogador 2: ");
        player2 = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(player1) ||
            string.IsNullOrWhiteSpace(player2))
        {
            Console.WriteLine("Os nomes não podem ficar vazios.");
            continue;
        }

        if (player1.Equals(player2, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Os nomes dos jogadores não podem ser iguais.");
            continue;
        }


        break;

    }
}

static int SolicitarQuantidadeRounds()
{
    int qntsRounds;

    while (true)
    {
        Console.Write("Escolha a quantidade de rodadas (1 a 5): ");

        if (int.TryParse(Console.ReadLine(), out qntsRounds))
        {
            if (qntsRounds >= 1 && qntsRounds <= 5)
            {
                return qntsRounds;
            }
        }

        Console.WriteLine("Quantidade inválida. Digite um número entre 1 e 5.");
    }
}

static int JogarDado()
{
    Random number = new Random();

    int dado = number.Next(1,7);

    return dado;
}

static void ExibirPlacar(string player1, int pointsPlayer1, string player2, int pointsPlayer2)
{
    Console.WriteLine("==== PLACAR ====");

    Console.WriteLine($"{player1} = {pointsPlayer1} pontos");
    Console.WriteLine($"{player2} = {pointsPlayer2} pontos");

}

static void Rodadas(string player1, ref int pointsPlayer1, string player2, ref int pointsPlayer2, int qntsRounds)
{
    for (int rounds = 1; rounds <= qntsRounds; rounds++)
    {
        ExibirVencedorRodada(player1,ref pointsPlayer1, player2,ref pointsPlayer2, rounds);

        ExibirPlacar(player1, pointsPlayer1, player2, pointsPlayer2);
    }

    if (pointsPlayer1 == pointsPlayer2)
    {
        Desempate(player1, ref pointsPlayer1, player2, ref pointsPlayer2, qntsRounds);
    }
}



static void ExibirVencedorRodada(string player1, ref int pointsPlayer1, string player2, ref int pointsPlayer2, int rounds)
{
    
        int dado1 = JogarDado();
        int dado2 = JogarDado();
        Console.WriteLine($"--- Rodada {rounds} ---");
        

        Console.WriteLine($"{player1} tirou o numero {dado1} e {player2} tirou o numero {dado2}");

        if (dado1 > dado2)
        {
            Console.WriteLine($"{player1} venceu a rodada {rounds}");
            pointsPlayer1++;
        }

        else if (dado1 < dado2)
        {
            Console.WriteLine($"{player2} venceu rodada {rounds}");
            pointsPlayer2++;
        }

        else
        {
            Console.WriteLine($"Houve empate na rodada {rounds}");
            
        } 

}


static void ExibirResultadoFinal(string player1, int pointsPlayer1, string player2, int pointsPlayer2)
{
    if (pointsPlayer1 > pointsPlayer2)
    {
        Console.WriteLine($"{player1} venceu o jogo");
    }

    else if (pointsPlayer1 < pointsPlayer2)
    {
        Console.WriteLine($"{player2} venceu a partida");
    }

    else Console.WriteLine("Houve empate");
}

static void Desempate(string player1, ref int pointsPlayer1, string player2, ref int pointsPlayer2, int qntsRounds)
{   
    int rounds = qntsRounds + 1;
    while (pointsPlayer1 == pointsPlayer2)
    {
        int dado1 = JogarDado();
        int dado2 = JogarDado();
        Console.WriteLine($"--- Rodada de Desempate {rounds} ---");
        

        Console.WriteLine($"{player1} tirou o numero {dado1} e {player2} tirou o numero {dado2}");

        if (dado1 > dado2)
        {
            Console.WriteLine($"{player1} venceu a rodada {rounds}");
            pointsPlayer1++;
            
        }

        else if (dado1 < dado2)
        {
            Console.WriteLine($"{player2} venceu a rodada {rounds}");
            pointsPlayer2++;
            
        }

        else
        {
            Console.WriteLine($"Houve empate na rodada {rounds}");
            rounds++;
        } 

        ExibirPlacar(player1, pointsPlayer1, player2, pointsPlayer2);
    }
}


