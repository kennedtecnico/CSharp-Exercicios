// Classe que herda de Dificuldade e representa o nível normal do jogo.
public class Normal : Dificuldade
{   
    // Define o limite de 6 tentativas para a dificuldade normal.
    public Normal() : base ("Normal", 6)
    {
        
    }
}