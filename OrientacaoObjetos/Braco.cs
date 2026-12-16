// Classe abstrata que contém as características e comportamentos comuns aos dois braços do drone.
public abstract class Braco
{
    public bool EmAtividade { get; protected set; } = false;
    public bool Ocupado { get; protected set; } = false;
    public bool CotoveloContraido { get; protected set; } = false;
    public int AnguloPulso { get; protected set; } = 0;
    private readonly Drone _drone;

    // Recebe a referência do drone para que o braço possa consultar seu estado.
    protected Braco (Drone drone)
    {
        _drone = drone;
    }

    // Verifica se o braço está em atividade antes de realizar uma operação.
    protected void ValidarAtividade()
    {
        if (EmAtividade == false)
        {
            throw new InvalidOperationException("O braco precisa estar em atividade");
        }
    }

    // Verifica se o cotovelo do braço está contraído.
    protected void ValidarCotoveloContraido()
    {
        if (CotoveloContraido == false)
        {
            throw new InvalidOperationException("O cotovelo precisa estar contraido");
        }
    }

    // Verifica se o cotovelo do braço está em repouso.
    protected void ValidarCotoveloEmRepouso()
    {
        if (CotoveloContraido == true)
        {
            throw new InvalidOperationException("O cotovelo precisa estar em repouso");
        }
    }

    // Verifica se o braço está segurando um objeto.
    protected void ValidarOcupado()
    {
        if (Ocupado == false)
        {
            throw new InvalidOperationException("O braço precisa estar ocupado");
        }
    }

    // Verifica se o braço está livre para realizar uma operação.
    protected void ValidarDesocupado()
    {
        if (Ocupado == true)
        {
            throw new InvalidOperationException("O braço precisa estar desocupado");
        }
    }
    
    // Ativa o braço somente quando o drone estiver parado e próximo de um objeto.
    public void Ativar()
    {
        if (_drone.Velocidade > 0)
        {
            throw new InvalidOperationException("O drone está em movimento");
        }
        if (_drone.ProximoObjeto == false)
        {
            throw new InvalidOperationException("O drone está distante de um objeto");
        }
        EmAtividade = true;
    }

    // Coloca o braço em repouso somente quando estiver desocupado.
    public void Repousar()
    {
        ValidarDesocupado();
        EmAtividade = false;
        
    }

    // Contrai o cotovelo quando o braço estiver em atividade.
    public void ContrairCotovelo()
    {
        ValidarAtividade();
        CotoveloContraido = true;
    }

    // Coloca o cotovelo em repouso quando o braço estiver em atividade.
    public void RepousarCotovelo()
    {
        ValidarAtividade();
        CotoveloContraido = false;
    }

    // Altera o ângulo do pulso, respeitando os limites de 0 a 360 graus.
    public void AlterarAnguloPulso(int anguloPulsoDesejado)
    {
        if (anguloPulsoDesejado < 0 || anguloPulsoDesejado > 360)
        {
            throw new ArgumentOutOfRangeException(nameof(anguloPulsoDesejado), "O angulo tem que estar entre 0 e 360");
        }
        ValidarAtividade();
        AnguloPulso = anguloPulsoDesejado;
    }

    // Aumenta o ângulo do pulso em 5 graus, respeitando a rotação circular.
    public void GirarPulsoPositivo()
    {
        int novoAnguloPulso = AnguloPulso;
        novoAnguloPulso = novoAnguloPulso + 5;

        if (novoAnguloPulso >= 360)
        {
            novoAnguloPulso -= 360;
        }
        AlterarAnguloPulso(novoAnguloPulso);
    }

    // Diminui o ângulo do pulso em 5 graus, respeitando a rotação circular.
    public void GirarPulsoNegativo()
    {
        int novoAnguloPulso = AnguloPulso;
        novoAnguloPulso = novoAnguloPulso - 5;

        if (novoAnguloPulso < 0)
        {
            novoAnguloPulso += 360;
        }
        AlterarAnguloPulso(novoAnguloPulso);
    }

    // Permite pegar um objeto quando o braço estiver ativo, desocupado e com o cotovelo contraído.
    public void Pegar()
    {
        ValidarAtividade();
        ValidarCotoveloContraido();
        ValidarDesocupado();
        Ocupado = true;
    }

    // Armazena o objeto no recipiente do drone e deixa o braço desocupado.
    public void Armazenar()
    {
        ValidarAtividade();
        ValidarCotoveloEmRepouso();
        ValidarOcupado();
        _drone.ArmazenarObjeto();
        Ocupado = false;
    }


}
