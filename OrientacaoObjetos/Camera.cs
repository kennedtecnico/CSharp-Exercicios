// Classe responsável pelas movimentações da câmera, captura de fotos e gravação de vídeos.
public class Camera
{
    public int AnguloHorizontal { get; private set; } = 0;
    public int AnguloVertical { get; private set; } = 0;
    public bool Gravando { get; private set; } = false;
    public int QuantidadeFotos { get; private set; } = 0;

    // Altera o ângulo horizontal da câmera entre 0 e 360 graus.        
    public void AlterarAnguloHorizontal(int anguloDesejado)
    {
        if (anguloDesejado < 0 || anguloDesejado > 360)
        {
            throw new ArgumentOutOfRangeException(nameof(anguloDesejado), "O angulo tem que estar entre 0 e 360");
        }
        AnguloHorizontal = anguloDesejado;
    }

    // Gira a câmera horizontalmente 5 graus para a esquerda.
    public void GirarHorizontalEsquerda()
    {
        int novoAngulo = AnguloHorizontal;
        novoAngulo = novoAngulo - 5;

        if (novoAngulo < 0)
        {
            novoAngulo += 360;
        }
        AlterarAnguloHorizontal(novoAngulo);
    }

    // Gira a câmera horizontalmente 5 graus para a direita.
    public void GirarHorizontalDireita()
    {
        int novoAngulo = AnguloHorizontal;
        novoAngulo = novoAngulo + 5;
        if (novoAngulo >= 360)
        {
            novoAngulo -= 360;
        }

        AlterarAnguloHorizontal(novoAngulo);
    }

    // Altera o ângulo vertical da câmera entre -90 e 90 graus.
    public void AlterarAnguloVertical(int anguloDesejado)
    {
        if (anguloDesejado < -90 || anguloDesejado > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(anguloDesejado), "O angulo tem que estar entre -90 e 90");
        }
        AnguloVertical = anguloDesejado;
    }

    // Aumenta o ângulo vertical da câmera em 5 graus.
    public void GirarVerticalCima()
    {
        int novoAngulo = AnguloVertical;
        novoAngulo = novoAngulo + 5;
        AlterarAnguloVertical(novoAngulo);
    }

    // Diminui o ângulo vertical da câmera em 5 graus.
    public void GirarVerticalBaixo()
    {
        int novoAngulo = AnguloVertical;
        novoAngulo = novoAngulo - 5;

        AlterarAnguloVertical(novoAngulo);
    }

    // Inicia a gravação de um vídeo caso a câmera ainda não esteja gravando.
    public void IniciarGravacao()
    {
        if (Gravando == true)
        {
            throw new InvalidOperationException("A câmera ja está gravando");
        }
        Gravando = true;
    }

    // Encerra a gravação de um vídeo caso exista uma gravação em andamento.
    public void PararGravacao()
    {
        if (Gravando == false)
        {
            throw new InvalidOperationException("A câmera não está gravando");
        }
        Gravando = false;
    }

    // Simula a captura de uma foto e aumenta a quantidade de fotos tiradas.
    public void TirarFoto()
    {
        QuantidadeFotos++;
    }


}