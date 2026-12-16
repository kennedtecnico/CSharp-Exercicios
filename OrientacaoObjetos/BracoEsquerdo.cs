// Classe que herda as características da classe Braco e possui a operação específica de bater.
public class BracoEsquerdo : Braco
{
    // Repassa a referência do drone para o construtor da classe base.
    public BracoEsquerdo(Drone drone) : base(drone){

    }

    // Simula a ação de bater quando o braço estiver ativo, desocupado e com o cotovelo contraído.
    public void Bater()
    {
        ValidarAtividade();
        ValidarCotoveloContraido();
        ValidarDesocupado();
             
    }
}