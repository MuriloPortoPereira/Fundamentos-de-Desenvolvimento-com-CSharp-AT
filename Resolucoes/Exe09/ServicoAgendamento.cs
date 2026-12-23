using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;

namespace PetShopAT.Resolucoes.Exe09;

public class ServicoAgendamento
{
    public void Agendar(Servico servico)
    {
        if (servico.PodeAgendar())
        {
            servico.ConfirmarAgendamento();
            Console.WriteLine($"Agendamento registrado: {servico.Nome}");
        }
        else
        {
            throw new AtendimentoJaAgendadoException(servico.CodigoServico);
        }
        
    }
    
}
