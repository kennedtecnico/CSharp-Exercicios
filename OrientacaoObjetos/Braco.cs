// Características e comportamentos comuns aos dois braços
public abstract class Braco
{
    public bool EmAtividade { get; protected set; } = false;
    public bool Ocupado { get; protected set; } = false;
    public bool CotoveloContraido { get; protected set; } = false;
    public int AnguloPulso { get; protected set; } = 0;

    protected void ValidarAtividade()
    {
        if (EmAtividade == false)
        {
            throw new InvalidOperationException("O braco precisa estar em atividade");
        }
    }

    protected void ValidarCotoveloContraido()
    {
        if (CotoveloContraido == false)
        {
            throw new InvalidOperationException("O cotovelo precisa estar contraido");
        }
    }

    protected void ValidarCotoveloEmRepouso()
    {
        if (CotoveloContraido == true)
        {
            throw new InvalidOperationException("O cotovelo precisa estar em repouso");
        }
    }

    protected void ValidarOcupado()
    {
        if (Ocupado == false)
        {
            throw new InvalidOperationException("O braço precisa estar ocupado");
        }
    }

    protected void ValidarDesocupado()
    {
        if (Ocupado == true)
        {
            throw new InvalidOperationException("O braço precisa estar desocupado");
        }
    }
    
    
    public void Ativar()
    {
        EmAtividade = true;
    }
    public void Repousar()
    {
        ValidarDesocupado();
        EmAtividade = false;
        
    }

    public void ContrairCotovelo()
    {
        ValidarAtividade();
        CotoveloContraido = true;
    }

    public void RepousarCotovelo()
    {
        ValidarAtividade();
        CotoveloContraido = false;
    }

    public void AlterarAnguloPulso(int anguloPulsoDesejado)
    {
        if (anguloPulsoDesejado < 0 || anguloPulsoDesejado > 360)
        {
            throw new ArgumentOutOfRangeException(nameof(anguloPulsoDesejado), "O angulo tem que estar entre 0 e 360");
        }
        ValidarAtividade();
        AnguloPulso = anguloPulsoDesejado;
    }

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

    public void Pegar()
    {
        ValidarAtividade();
        ValidarCotoveloContraido();
        ValidarDesocupado();
        Ocupado = true;
    }

    public void Armazenar()
    {
        ValidarAtividade();
        ValidarCotoveloEmRepouso();
        ValidarOcupado();
        Ocupado = false;
    }


}
