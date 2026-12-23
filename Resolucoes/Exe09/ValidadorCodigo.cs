using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;

namespace PetShopAT.Resolucoes.Exe09;

public static class ValidadorCodigo
{
    public static bool TryConferirCodigo(string codigoDigitado, out string codigoConferido) //
    {
        codigoConferido = "";

        if (codigoDigitado == null)
        {
            return false;
        }

        for (int indice = 0; indice < codigoDigitado.Length; indice++)
        {
            char digito = codigoDigitado[indice];

            if (digito < '0' || digito > '9')
            {
                return false;
            }
        }

        if (codigoDigitado.Length != 13)
        {
            return false;
        }

        codigoConferido = codigoDigitado;
        return true;
        
    }
    
}
