using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;
using PetShopAT.Resolucoes.Exe11;
using PetShopAT.Resolucoes.Exe12;

namespace PetShopAT.Resolucoes.Exe13;

public class LogDeAgendamentos
{
    private readonly string _caminhoLog;

    public LogDeAgendamentos(string caminhoLog)
    {
        _caminhoLog = caminhoLog;
    }

    public void GravarAgendamento(object sender, AgendamentoEventArgs dadosAgendamento)
    {
        string dataHoraTexto = dadosAgendamento.DataHora.ToString("yyyy-MM-dd HH:mm:ss");
        string nomeServico = dadosAgendamento.ServicoAgendado.Nome;
        string codigoServico = dadosAgendamento.ServicoAgendado.CodigoServico;

        string linhaDoLog = $"{dataHoraTexto} - agendamento de {nomeServico} ({codigoServico})";
        File.AppendAllText(_caminhoLog, linhaDoLog + Environment.NewLine);
    }
    
}
