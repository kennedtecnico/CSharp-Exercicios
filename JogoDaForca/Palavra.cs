// Classe responsável por representar uma palavra do jogo e sua categoria.
public class Palavra
{
    public string Nome { get; private set; }
    public Categoria Categoria { get; private set; }

    public Palavra(string nome, Categoria categoria)
    {
        Nome = nome;
        Categoria = categoria;
    }

    // Realiza a contagem de letras da palavra.
    public int ContarLetras()
    {
        int quantidadeLetras = Nome.Count(c => char.IsLetter(c));
        return quantidadeLetras;
    }
}
