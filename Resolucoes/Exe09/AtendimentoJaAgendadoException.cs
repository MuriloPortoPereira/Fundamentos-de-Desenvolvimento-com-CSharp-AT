using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;

namespace PetShopAT.Resolucoes.Exe09;

public class AtendimentoJaAgendadoException : Exception
{
    public AtendimentoJaAgendadoException(string codigoServico) : base($"O serviço de código {codigoServico} já está agendado.") 
    {
        
    }
}
