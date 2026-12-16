// Classe responsável pelas características e movimentações do drone.
public class Drone
{
    public double Altura { get; private set; }
    public int Direcao { get; private set; } = 0;
    public double Velocidade { get; private set; } = 0;
    public bool ProximoObjeto { get; private set; } = false;
    public BracoEsquerdo Esquerdo { get; private set; }
    public BracoDireito Direito { get; private set; }
    public int QuantidadeObjetosArmazenados { get; private set; } = 0;
    public string EstadoMovimento => Velocidade > 0 ? "Em movimento" : "Sem movimento";
    public Camera Camera { get; private set; }

    // Define a altura inicial do drone e instancia os braços e a câmera.
    public Drone(double altura)
    {   
        AlterarAltura(altura);
        Esquerdo = new BracoEsquerdo(this);
        Direito = new BracoDireito(this);
        Camera = new Camera();
    }
        
    // Altera a altura do drone, verificando os limites permitidos e se está próximo de um objeto.
    public void AlterarAltura(double alturaDesejada)
    {
        
        if (double.IsNaN(alturaDesejada) || alturaDesejada < 0.5 || alturaDesejada > 25)
        {
            throw new ArgumentOutOfRangeException(nameof(alturaDesejada), "A altura tem que estar entre 0.5 e 25");
        }
        if (ProximoObjeto == true)
        {
            throw new InvalidOperationException("O drone já está próximo de um objeto");
        }
            Altura = alturaDesejada;
    }
    
    // Aumenta a altura do drone em 0,5 metro.
    public void Subir()
    {
        AlterarAltura(Altura + 0.5);
    }

    // Diminui a altura do drone em 0,5 metro.
    public void Descer()
    {
        AlterarAltura(Altura - 0.5);
    }

    // Altera a direção do drone, respeitando os limites de 0 a 360 graus.
    public void AlterarDirecao(int anguloDesejado)
    {
        if (anguloDesejado < 0 || anguloDesejado > 360)
        {
            throw new ArgumentOutOfRangeException(nameof(anguloDesejado), "O angulo tem que estar entre 0 e 360");
        }
        if (ProximoObjeto == true)
        {
            throw new InvalidOperationException("O drone já está próximo de um objeto");
        }
        Direcao = anguloDesejado;
    }

    // Gira o drone 5 graus para a esquerda, ajustando o ângulo ao passar de 0 graus.
    public void GirarEsquerda()
    {   
        int novoAngulo = Direcao;
        novoAngulo = novoAngulo - 5;

        if (novoAngulo < 0)
        {
            novoAngulo += 360;
        }
        AlterarDirecao(novoAngulo);
    }

    // Gira o drone 5 graus para a direita, ajustando o ângulo ao atingir ou ultrapassar 360 graus.
    public void GirarDireita()
    {   
        int novoAngulo = Direcao;
        novoAngulo = novoAngulo + 5;
        if (novoAngulo >= 360)
        {
            novoAngulo -= 360;
        }

        AlterarDirecao(novoAngulo);
    }

    // Altera a velocidade do drone, verificando os limites e as condições para movimentação.           
    private void AlterarVelocidade(double velocidadeDesejada)
    {   
        if (velocidadeDesejada < 0 || velocidadeDesejada > 15 )
        {
            throw new ArgumentOutOfRangeException(nameof(velocidadeDesejada), "A velocidade tem que estar entre 0 e 15");
        }
        if (velocidadeDesejada > 0 && (Esquerdo.EmAtividade == true || Direito.EmAtividade == true))
        {
            throw new InvalidOperationException("O braço está em atividade");
        }
        if (ProximoObjeto == true)
        {
            throw new InvalidOperationException("O drone já está próximo de um objeto");
        }
            Velocidade = velocidadeDesejada;
    }

    // Aumenta a velocidade do drone em 0,5 m/s.
    public void AumentarVelocidade()
    {
        AlterarVelocidade(Velocidade + 0.5);
    }

    // Diminui a velocidade do drone em 0,5 m/s.
    public void DiminuirVelocidade()
    {
        AlterarVelocidade(Velocidade - 0.5);
    }
    
    // Permite aproximar o drone de um objeto somente quando estiver parado e distante.
    public void AproximarObjeto()
    {
        if (Velocidade > 0)
        {
            throw new InvalidOperationException("O drone precisa estar parado");
        }
        if (ProximoObjeto == true)
        {
            throw new InvalidOperationException("O drone já está próximo de um objeto");
        }
        else
        {
            ProximoObjeto = true;
        }


    }

    // Permite distanciar o drone de um objeto quando os dois braços estiverem em repouso.
    public void DistanciarObjeto()
    {
        if (Esquerdo.EmAtividade == true || Direito.EmAtividade == true)
        {
            throw new InvalidOperationException("O braço está em atividade");
        }
        ProximoObjeto = false;
    }

    // Aumenta a quantidade de objetos armazenados no recipiente do drone.
    public void ArmazenarObjeto()
    {
        QuantidadeObjetosArmazenados++;
    }

}
