// 	Altura, direção, velocidade e aproximação

public class Drone
{
    public double Altura { get; private set; }
    public int Direcao { get; private set; } = 0;
    public double Velocidade { get; private set; } =0;
    public bool ProximoObjeto { get; private set; } = false;
    public BracoEsquerdo Esquerdo { get; private set; }
    public BracoDireito Direito { get; private set; }
    public string EstadoMovimento => Velocidade > 0 ? "Em movimento" : "Sem movimento";


    public Drone(double altura)
    {   
        AlterarAltura(altura);
        Esquerdo = new BracoEsquerdo();
        Direito = new BracoDireito();
    }
        

    public void AlterarAltura(double alturaDesejada)
    {
        
        if (alturaDesejada < 0.5 || alturaDesejada > 25)
        {
            throw new ArgumentOutOfRangeException(nameof(alturaDesejada), "A altura tem que estar entre 0.5 e 25");
        }
        if (ProximoObjeto == true)
        {
            throw new InvalidOperationException("O drone já está próximo de um objeto");
        }
            Altura = alturaDesejada;
    }

    public void Subir()
    {
        AlterarAltura(Altura + 0.5);
    }

    public void Descer()
    {
        AlterarAltura(Altura - 0.5);
    }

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

    private void AlterarVelocidade(double velocidadeDesejada)
    {
        if (velocidadeDesejada < 0 || velocidadeDesejada > 15)
        {
            throw new ArgumentOutOfRangeException(nameof(velocidadeDesejada), "A velocidade tem que estar entre 0 e 15");
        }
        if (ProximoObjeto == true)
        {
            throw new InvalidOperationException("O drone já está próximo de um objeto");
        }
            Velocidade = velocidadeDesejada;
    }

    public void AumentarVelocidade()
    {
        AlterarVelocidade(Velocidade + 0.5);
    }

    public void DiminuirVelocidade()
    {
        AlterarVelocidade(Velocidade - 0.5);
    }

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

    public void DistanciarObjeto()
    {
        ProximoObjeto = false;
    }

}
