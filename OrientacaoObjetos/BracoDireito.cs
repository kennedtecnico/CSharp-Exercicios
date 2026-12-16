public class BracoDireito : Braco
{
    public void Cortar()
    {
        ValidarAtividade();
        ValidarDesocupado();
        ValidarCotoveloContraido();
    }

    public void Coletar()
    {
        ValidarAtividade();
        ValidarDesocupado();
        ValidarCotoveloEmRepouso();
        Ocupado = true;
    }
}