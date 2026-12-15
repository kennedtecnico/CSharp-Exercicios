int Formato = SelecionarFormato();
DataConfiguracao configuracao = new DataConfiguracao(Formato);
DateTime alanTuring = new DateTime(1912, 6, 23);
DateTime eniac = new DateTime(1946, 8, 15);
DateTime RFC1 = new DateTime(1969, 4, 17);


static int SelecionarEvento()
{
    int optionEvent;

    while (true)
    {
        Console.WriteLine("\n ===== EVENTOS HISTÓRICOS =====");
        Console.WriteLine("1 - ENIAC");
        Console.WriteLine("2 - RFC1");
        Console.WriteLine("3 - ALAN TURING");
        Console.Write("Digite a opção desejada: ");

        if (int.TryParse(Console.ReadLine(), out optionEvent))
        {
            if (optionEvent >= 1 && optionEvent <= 3)
            {
                return optionEvent;
            }
        }

        Console.WriteLine("Formato inválido. Digite um número entre 1 e 3.");
    }
}

int eventoEscolhido = SelecionarEvento();

switch (eventoEscolhido)
{
    case 1:
        Console.WriteLine(configuracao.AplicarFormato(eniac));
        Console.WriteLine("No dia 15 de agosto de 1946 os norte-americanos John Eckert e John Mauchly apresentaram o ENIAC, o primeiro equipamento eletrônico chamado de computador no mundo.");
        break;
    
    case 2:
        Console.WriteLine(configuracao.AplicarFormato(RFC1));
        Console.WriteLine("Em 17 de abril de 1969 foi feita a publicação da RFC1, por esse motivo considera-se esse o dia da internet até hoje");
        break;

    case 3:
        Console.WriteLine(configuracao.AplicarFormato(alanTuring));
        Console.WriteLine($"Nascimento de Alan Turing, matemático e criptoanalista britânico que é considerado o pai da informática por ter sido essencial na criação de máquinas que, mais tarde, dariam origem aos PCs que utilizamos hoje para trabalhar, estudar e realizar nossas atividades diárias. Sua genialidade e influência fundamental na história da humanidade, entretanto, foram ceifadas pelo preconceito de uma época que, felizmente, já ficou para trás.");
        break;

}

static int SelecionarFormato()
{
    int option;

    while (true)
    {
        Console.WriteLine("\n ===== FORMATOS DE DATAS =====");
        Console.WriteLine("1 - Utilizar minha configuração de sistema: 08/01/2021 20:48:13");
        Console.WriteLine("2 - Formato simples: 08-01-21");
        Console.WriteLine("3 - Formato longo sexta-feira, 8 de janeiro de 2021");
        Console.WriteLine("4 - Formato longo personalizado 08-01-2021 08:48:13");
        Console.WriteLine("5 - Formato RFC1123 pattern Fri, 08 Jan 2021 20:48:13 GMT");
        Console.Write("Digite a opção desejada: ");

        if (int.TryParse(Console.ReadLine(), out option))
        {
            if (option >= 1 && option <= 5)
            {
                return option;
            }
        }

        Console.WriteLine("Formato inválido. Digite um número entre 1 e 5.");
    }
}


