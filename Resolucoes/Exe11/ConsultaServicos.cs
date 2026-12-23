using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;

namespace PetShopAT.Resolucoes.Exe11;

public static class ConsultaServicos
{
    public static ResultadoDisponibilidade BuscarPorCodigo(List<Servico> servicos, string codigoServico)
    {
        Servico servicoEncontrado = null;

        foreach (Servico servicoAtual in servicos)
        {
            if (servicoAtual.CodigoServico == codigoServico)
            {
                servicoEncontrado = servicoAtual;
                break;
            }
        }

        if (servicoEncontrado == null)
        {
            return null;
        }

        string estado;

        if (servicoEncontrado.PodeAgendar())
        {
            estado = "Disponível";
        }
        else
        {
            estado = "Em Atendimento";
        }

        return new ResultadoDisponibilidade(servicoEncontrado.Nome, estado);
        
    }

    public static string DescreverMensagem(ResultadoDisponibilidade resultado)
    {
        switch (resultado) //
        {
            case null:
                return "Código não encontrado.";

            case { Estado: "Disponível" }:
                return $"{resultado.Nome} está disponível para agendamento.";

            case { Estado: "Em Atendimento" }:
                return $"{resultado.Nome} está em atendimento. Tente outro horário.";

            case { Estado: "Reservado" }:
                return $"{resultado.Nome} está reservado para outro tutor.";

            default:
                return "Estado desconhecido.";
            
        }
        
    }
    
}
