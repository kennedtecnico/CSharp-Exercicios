using System.Globalization;
using System.Threading;

public class DataConfiguracao
{
    private int FormatoEscolhido;
    public DataConfiguracao(int formatoEscolhido)
    {
        FormatoEscolhido = formatoEscolhido;
        
    }

    public string AplicarFormato(DateTime data)
    {
        switch (FormatoEscolhido)
        {
            case 1:
                return data.ToString();
            
            case 2:
                return data.ToString("dd-MM-yy");
            
            case 3:
                return data.ToString("dddd, d 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR"));

            case 4: 
                return data.ToString("dd-MM-yyyy HH:mm:ss");
            
            case 5:
                return data.ToUniversalTime().ToString("R");

            default:
                return "Formato invalido";

        }
    }
}

