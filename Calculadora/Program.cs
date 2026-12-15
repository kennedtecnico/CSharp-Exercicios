//Iniciar a variavel
var option = -1; 

while (option != 0)
{
    //Menu da Calculadora
    Console.WriteLine("\n===== CALCULADORA =====");  
    Console.WriteLine("1 - Somar");
    Console.WriteLine("2 - Subtrair");
    Console.WriteLine("3 - Multiplicar");
    Console.WriteLine("4 - Dividir");
    Console.WriteLine("5 - Resto da divisão");
    Console.WriteLine("6 - Potenciação");
    Console.WriteLine("0 - Sair");
    Console.Write("Digite a opção desejada: ");

    if(!int.TryParse(Console.ReadLine(), out option)) 
    {
        Console.WriteLine("Opção inválida! Digite um número.");
        continue;
    }

    if(option == 0)
    {
        Console.WriteLine("Calculadora encerrada");
        break;
    }

    if(option < 1 || option > 6)
    {
        Console.WriteLine("Opção inválida!");
        continue;
    }

    Console.Write("Primeiro numero: ");
    if (!double.TryParse(Console.ReadLine(), out double number1)) 
    {
        Console.WriteLine("Valor inválido!");
        continue;
    }

    Console.Write("Segundo numero: ");
    if(!double.TryParse(Console.ReadLine(), out double number2))
    {
        Console.WriteLine("Opção inválida!");
        continue;
    }
        // Verifica a opção escolhida pelo usuário e executa a operação correspondente.
        switch (option)
        {
            case 1:
                Somar(number1, number2);
                break;
            
            case 2:
                Subtrair(number1, number2);
                break;
            
            case 3:
                Multiplicar(number1, number2);
                break;

            case 4:
                Dividir(number1, number2);
                break;

            case 5:
                Resto(number1, number2);
                break;

            case 6:
                Potencia(number1, number2);
                break;
            
        }
        Console.WriteLine("\nPressione Enter para voltar ao menu.");
        Console.ReadLine();
}

//Criação das operações da calculadora
static void Somar(double number1, double number2)
{
    double result = number1 + number2;
    Console.WriteLine($"Resultado: {result}");
    
}

static void Subtrair(double number1, double number2)
{
    double result = number1 - number2;
    Console.WriteLine($"Resultado: {result}");
    
}

static void Multiplicar(double number1, double number2)
{
    double result = number1 * number2;
    Console.WriteLine($"Resultado: {result}");
    
}

static void Dividir(double number1, double number2)
{
    if (number2 == 0)
    {
        Console.WriteLine("Não é possível dividir por zero.");
    }
    else
    {
        double result = number1 / number2;
        Console.WriteLine($"Resultado: {result}");
    }
    
}

static void Resto(double number1, double number2)
{
    if (number2 == 0)
    {
    Console.WriteLine("Não é possível dividir por zero.");
    }
    else
    {
        double result = number1 % number2;
        Console.WriteLine($"Resto da divisão: {result}");
    }
}

static void Potencia(double number1, double number2)
{
    double result = Math.Pow(number1, number2);
    Console.WriteLine($"Resultado: {result}");
}