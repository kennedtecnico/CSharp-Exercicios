public class Palavra
{
    public string Nome { get; private set; }
    public Categoria Categoria { get; private set; }

    // Construtor da classe Palavra
    public Palavra(string nome, Categoria categoria)
    {
        Nome = nome;
        Categoria = categoria;
    }

    public int ContarLetras()
    {
        int quantidadeLetras = Nome.Count(c => char.IsLetter(c));
        return quantidadeLetras;
    }
}
