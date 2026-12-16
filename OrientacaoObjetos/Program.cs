// Cria uma instância do drone com altura inicial de 10 metros.
Drone drone = new Drone(10);

// Mantém o menu principal em execução até que o usuário escolha sair.
while (true)
{
    Menu();
    Console.Write("Selecione uma opçao: ");
    if (!int.TryParse(Console.ReadLine(), out int opcao))
    {
        Console.WriteLine("Opçao invalida");
        continue;
    }

    try
    {
        switch (opcao)
        {

            case 1:
                MenuAltura(drone);
                break;

            case 2:
                MenuDirecao(drone);
                break;

            case 3:
                MenuVelocidade(drone);
                break;

            case 4:
                drone.AproximarObjeto();
                Console.WriteLine("Aproximado de um objeto com sucesso!");
                break;
            
            case 5:
                drone.DistanciarObjeto();
                Console.WriteLine("Distanciado de um objeto com sucesso!");
                break;
            
            case 6:
                MenuBraco(drone.Esquerdo);
                break;

            case 7:
                MenuBraco(drone.Direito);
                break;
            
            case 8:
                ExibirEstadoDrone(drone);
                break;

            case 9:
                MenuCamera(drone.Camera);
                break;

            case 0:
                Console.WriteLine("Encerrando o programa...");
                return;

            default:
                Console.WriteLine("Opção inválida.");
                break;

        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
    
}

// Exibe as opções disponíveis no menu principal.
static void Menu()
{
    Console.WriteLine("====================================");
    Console.WriteLine("        DRONE DE EXPLORAÇÃO");
    Console.WriteLine("====================================");
    Console.WriteLine();
    Console.WriteLine("1 - Controle de altura");
    Console.WriteLine("2 - Controle de direção");
    Console.WriteLine("3 - Controle de velocidade");
    Console.WriteLine("4 - Aproximar de um objeto");
    Console.WriteLine("5 - Distanciar de um objeto");
    Console.WriteLine("6 - Controlar braço esquerdo");
    Console.WriteLine("7 - Controlar braço direito");
    Console.WriteLine("8 - Exibir estado do drone");
    Console.WriteLine("9 - Controlar câmera");
    Console.WriteLine("0 - Sair");
    Console.WriteLine();
}

// Exibe o menu de controle da altura e permite realizar suas operações.
static void MenuAltura(Drone drone)
{
    while (true)
    {
        Console.WriteLine("====================================");
        Console.WriteLine("        CONTROLE DE ALTURA");
        Console.WriteLine("====================================");
        Console.WriteLine();
        Console.WriteLine($"Altura atual: {drone.Altura} metros");
        Console.WriteLine();
        Console.WriteLine("1 - Definir altura desejada");
        Console.WriteLine("2 - Subir 0,5 metro");
        Console.WriteLine("3 - Descer 0,5 metro");
        Console.WriteLine("0 - Voltar ao menu principal");
        Console.Write("Selecione uma opçao: ");
        if (!int.TryParse(Console.ReadLine(), out int opcao))
        {
            Console.WriteLine("Opçao invalida");
            continue;
        }

        try
        {
            switch (opcao)
            {
                case 1:
                    Console.Write("Altura desejada (0,5 a 25): ");
                    if (double.TryParse(Console.ReadLine(), out double altura))
                        drone.AlterarAltura(altura);
                    else
                        Console.WriteLine("Altura inválida.");
                    break;

                case 2:
                    drone.Subir();
                    break;

                case 3:
                    drone.Descer();
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
        catch(Exception ex){
            Console.WriteLine(ex.Message);
        }


    }
}

// Exibe o menu de controle da direção do drone.
static void MenuDirecao(Drone drone)
{
    while(true)
    {
        Console.WriteLine("====================================");
        Console.WriteLine("        CONTROLE DE DIREÇAO");
        Console.WriteLine("====================================");
        Console.WriteLine();
        Console.WriteLine($"Direçao atual: {drone.Direcao}°");
        Console.WriteLine();
        Console.WriteLine("1 - Definir a direçao desejada");
        Console.WriteLine("2 - Girar 5° para a esquerda");
        Console.WriteLine("3 - Girar 5° para a direita");
        Console.WriteLine("0 - Voltar ao menu principal");
        Console.Write("Selecione uma opçao: ");
        if (!int.TryParse(Console.ReadLine(), out int opcao))
        {
            Console.WriteLine("Opçao invalida");
            continue;
        }

        try
        {
            switch (opcao)
            {
                case 1:
                    Console.Write("Direçao desejada (0 a 360): ");
                    if (int.TryParse(Console.ReadLine(), out int direcao))
                        drone.AlterarDirecao(direcao);
                    else
                        Console.WriteLine("Direçao inválida.");
                    break;

                case 2:
                    drone.GirarEsquerda();
                    break;

                case 3:
                    drone.GirarDireita();
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
        catch(Exception ex){
            Console.WriteLine(ex.Message);
        }
    }
}

// Exibe o menu de controle da velocidade do drone.
static void MenuVelocidade(Drone drone)
{
    while(true)
    {
        Console.WriteLine("====================================");
        Console.WriteLine("        CONTROLE DE VELOCIDADE");
        Console.WriteLine("====================================");
        Console.WriteLine();
        Console.WriteLine($"Velocidade atual: {drone.Velocidade} m/s");
        Console.WriteLine($"Estado: {drone.EstadoMovimento}");
        Console.WriteLine();
        Console.WriteLine("1 - Aumentar velocidade em 0,5 m/s");
        Console.WriteLine("2 - Diminuir velocidade em 0,5 m/s");
        Console.WriteLine("0 - Voltar ao menu principal");
        Console.Write("Selecione uma opçao: ");
        if (!int.TryParse(Console.ReadLine(), out int opcao))
        {
            Console.WriteLine("Opçao invalida");
            continue;
        }

        try
        {
            switch (opcao)
            {
                case 1:
                    drone.AumentarVelocidade();
                    break;

                case 2:
                    drone.DiminuirVelocidade();
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
        catch(Exception ex){
            Console.WriteLine(ex.Message);
        }
    }
}

// Exibe o menu de controle do braço, apresentando as opções conforme o tipo de braço recebido.
static void MenuBraco(Braco braco)
{
    while (true)
    {
        Console.WriteLine("====================================");
        if (braco is BracoEsquerdo)
        {
            Console.WriteLine("     CONTROLE DO BRAÇO ESQUERDO");      
        }
        if (braco is BracoDireito)
        {
            Console.WriteLine("     CONTROLE DO BRAÇO DIREITO");       
        }
        
        Console.WriteLine("====================================");
        ExibirEstadoBraco(braco);
        Console.WriteLine();
        Console.WriteLine("1 - Ativar braço");
        Console.WriteLine("2 - Colocar braço em repouso");
        Console.WriteLine("3 - Contrair cotovelo");
        Console.WriteLine("4 - Repousar cotovelo");
        Console.WriteLine("5 - Definir ângulo do pulso");
        Console.WriteLine("6 - Girar pulso positivo em 5°");
        Console.WriteLine("7 - Girar pulso negativo em 5°");
        Console.WriteLine("8 - Pegar objeto");
        Console.WriteLine("9 - Armazenar objeto");
        if (braco is BracoEsquerdo)
        {
            Console.WriteLine("10 - Bater");       
        }
        if (braco is BracoDireito)
        {
            Console.WriteLine("10 - Cortar");   
            Console.WriteLine("11 - Coletar");     
        }
             
            
        Console.WriteLine("0 - Voltar ao menu principal");
        Console.WriteLine();
        Console.Write("Selecione uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out int opcao))
        {
            Console.WriteLine("Opçao invalida");
            continue;
        }

        try
        {
            switch (opcao){

                case 1:
                    braco.Ativar();
                    break;
                
                case 2:
                    braco.Repousar();
                    break;
                
                case 3:
                    braco.ContrairCotovelo();
                    break;
                
                case 4:
                    braco.RepousarCotovelo();
                    break;
                
                case 5:
                    Console.Write("Angulo desejado (0 a 360): ");
                    if (int.TryParse(Console.ReadLine(), out int angulo))
                        braco.AlterarAnguloPulso(angulo);
                    else
                        Console.WriteLine("Angulo inválido.");
                    break;

                case 6:
                    braco.GirarPulsoPositivo();
                    break;
                
                case 7:
                    braco.GirarPulsoNegativo();
                    break;
                
                case 8: 
                    braco.Pegar();
                    break;
                
                case 9:
                    braco.Armazenar();
                    break;

                case 10 when braco is BracoEsquerdo esquerdo: 
                    esquerdo.Bater(); 
                    break;

                case 10 when braco is BracoDireito direito: 
                    direito.Cortar(); 
                    break;

                case 11 when braco is BracoDireito direito: 
                    direito.Coletar(); break;

                case 0:
                    return;
                
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

// Exibe o menu de controle da câmera e permite realizar suas operações.
static void MenuCamera(Camera camera)
{   
    while (true)
    {
        Console.WriteLine("================================");
        Console.WriteLine("          MENU DA CÂMERA");
        Console.WriteLine("================================");
        Console.WriteLine();
        ExibirEstadoCamera(camera);
        Console.WriteLine();
        Console.WriteLine("1 - Alterar ângulo horizontal");
        Console.WriteLine("2 - Girar para esquerda");
        Console.WriteLine("3 - Girar para direita");
        Console.WriteLine("4 - Alterar ângulo vertical");
        Console.WriteLine("5 - Girar para cima");
        Console.WriteLine("6 - Girar para baixo");
        Console.WriteLine("7 - Tirar foto");
        Console.WriteLine("8 - Iniciar gravação");
        Console.WriteLine("9 - Parar gravação");
        Console.WriteLine("0 - Voltar"); 
        Console.WriteLine();   
        Console.Write("Selecione uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out int opcao))
        {
            Console.WriteLine("Opçao invalida");
            continue;
        }

        try
        {
            switch (opcao){

                case 1:
                    Console.Write("Angulo desejado (0 a 360): ");
                    if (int.TryParse(Console.ReadLine(), out int angulo))
                        camera.AlterarAnguloHorizontal(angulo);
                    else
                        Console.WriteLine("Angulo inválido.");
                    break;
                
                case 2:
                    camera.GirarHorizontalEsquerda();
                    break;
                
                case 3:
                    camera.GirarHorizontalDireita();
                    break;
                
                case 4:
                    Console.Write("Angulo desejado (-90 a 90): ");
                    if (int.TryParse(Console.ReadLine(), out int anguloVertical))
                        camera.AlterarAnguloVertical(anguloVertical);
                    else
                        Console.WriteLine("Angulo inválido.");
                    break;
                
                case 5:
                    camera.GirarVerticalCima();
                    break;

                case 6:
                    camera.GirarVerticalBaixo();
                    break;
                
                case 7:
                    camera.TirarFoto();
                    Console.WriteLine("Foto tirada com sucesso!");
                    break;
                
                case 8: 
                    camera.IniciarGravacao();
                    Console.WriteLine("Gravação iniciada com sucesso!");
                    break;
                
                case 9:
                    camera.PararGravacao();
                    Console.WriteLine("Gravação parada com sucesso!");
                    break;

                case 0:
                    return;
                
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

}

// Exibe todas as informações atuais do drone, incluindo os braços, o recipiente e a câmera.
static void ExibirEstadoDrone(Drone drone)
{
    Console.WriteLine("====================================");
    Console.WriteLine("        ESTADO GERAL DO DRONE");
    Console.WriteLine("====================================");

    Console.WriteLine($"Altura: {drone.Altura} metros");
    Console.WriteLine($"Direção: {drone.Direcao}°");
    Console.WriteLine($"Velocidade: {drone.Velocidade} m/s");
    Console.WriteLine($"Estado: {drone.EstadoMovimento}");
    Console.WriteLine($"Próximo de um objeto: {(drone.ProximoObjeto ? "Sim" : "Nao")}");

    Console.WriteLine("---------- BRAÇO ESQUERDO ----------");
    ExibirEstadoBraco(drone.Esquerdo);

    Console.WriteLine("----------- BRAÇO DIREITO ----------");
    ExibirEstadoBraco(drone.Direito);

    Console.WriteLine("-------- RECIPIENTE DE OBJETOS -----");
    Console.WriteLine($"Quantidade armazenada: {drone.QuantidadeObjetosArmazenados}");

    Console.WriteLine("----------- CÂMERA ----------");
    ExibirEstadoCamera(drone.Camera);

    Console.WriteLine("====================================");
    Console.WriteLine("Pressione qualquer tecla para voltar...");
    Console.ReadKey();
}

// Exibe as informações atuais do braço recebido como parâmetro.
static void ExibirEstadoBraco(Braco braco)
{
    string estado = braco.EmAtividade ? "Ativo" : "Em repouso";
    string cotovelo = braco.CotoveloContraido ? "Contraído" : "Em repouso";
    int pulso = braco.AnguloPulso;
    string ocupado = braco.Ocupado ? "Sim" : "Não";

    Console.WriteLine($"Estado: {estado}");
    Console.WriteLine($"Cotovelo: {cotovelo}");
    Console.WriteLine($"Pulso: {pulso}°");
    Console.WriteLine($"Ocupado: {ocupado}");
}

// Exibe os ângulos da câmera, o estado da gravação e a quantidade de fotos tiradas.
static void ExibirEstadoCamera(Camera camera)
{
    Console.WriteLine($"Ângulo horizontal: {camera.AnguloHorizontal}°");
    Console.WriteLine($"Ângulo vertical: {camera.AnguloVertical}°");
    Console.WriteLine($"Gravação: {(camera.Gravando ? "Gravando" : "Não está gravando")}");
    Console.WriteLine($"Fotos tiradas: {camera.QuantidadeFotos}");
}