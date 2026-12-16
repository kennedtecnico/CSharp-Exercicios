// Classe que reúne as características comuns aos níveis de dificuldade do jogo.
public class Dificuldade
{
    public string Nome { get; private set; }
    public int Tentativas { get; private set; }

    public Dificuldade(string nome, int tentativas)
    {
        Nome = nome;
        Tentativas = tentativas;
    }
}

