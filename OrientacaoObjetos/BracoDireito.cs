// Classe que herda as características da classe Braco e possui as operações de cortar e coletar.
public class BracoDireito : Braco
{   
    // Repassa a referência do drone para o construtor da classe base.
    public BracoDireito(Drone drone) : base(drone){

    }

    // Simula a ação de cortar quando o braço estiver ativo, desocupado e com o cotovelo contraído.
    public void Cortar()
    {
        ValidarAtividade();
        ValidarDesocupado();
        ValidarCotoveloContraido();
    }

    // Permite coletar um objeto quando o braço estiver ativo, desocupado e com o cotovelo em repouso.
    public void Coletar()
    {
        ValidarAtividade();
        ValidarDesocupado();
        ValidarCotoveloEmRepouso();
        Ocupado = true;
    }
}