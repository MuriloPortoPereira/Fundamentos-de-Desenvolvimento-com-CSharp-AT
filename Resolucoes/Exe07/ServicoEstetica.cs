namespace PetShopAT.Resolucoes.Exe07;

public class ServicoEstetica : Servico
{
    public ServicoEstetica(string nome, string categoria, string codigoServico, string estacaoAtendimento, int anoCriacao) : base(nome, categoria, codigoServico, anoCriacao)
    {
        EstacaoAtendimento = estacaoAtendimento;
    }

    public string EstacaoAtendimento { get; }

    public bool EstacaoOcupada { get; set; }
    
    public override bool PodeAgendar()
    {
        return !EstacaoOcupada;
    }

    public override void ConfirmarAgendamento()
    {
        EstacaoOcupada = true;
    }

    public override string ResumoDisponibilidade()
    {
        if (EstacaoOcupada)
        {
            return $"Em Atendimento - estação {EstacaoAtendimento} ocupada neste horário.";
        }
        
        return $"Disponível - estação {EstacaoAtendimento} livre.";
        
    }
    
}
