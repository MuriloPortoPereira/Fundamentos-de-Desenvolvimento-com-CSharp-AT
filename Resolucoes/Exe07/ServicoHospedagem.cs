namespace PetShopAT.Resolucoes.Exe07;

public class ServicoHospedagem : Servico
{
    private const int CapacidadeMaxima = 3;

    public ServicoHospedagem(string nome, string categoria, string codigoServico, DateTime dataPrevistaSaida, int anoCriacao) : base(nome, categoria, codigoServico, anoCriacao)
    {
        DataPrevistaSaida = dataPrevistaSaida;
    }

    public DateTime DataPrevistaSaida { get; set; }

    public int VagasOcupadas { get; set; }

    public override bool PodeAgendar()
    {
        if (DataPrevistaSaida < DateTime.Today)
        {
            return false;
        }

        if (VagasOcupadas >= CapacidadeMaxima)
        {
            return false;
        }

        return true;
        
    }

    public override void ConfirmarAgendamento()
    {
        VagasOcupadas++;
    }

    public override string ResumoDisponibilidade()
    {
        if (DataPrevistaSaida < DateTime.Today)
        {
            return $"Em Atendimento - saída prevista para {DataPrevistaSaida:dd/MM/yyyy} já passou.";
        }

        int vagasLivres = CapacidadeMaxima - VagasOcupadas;

        if (vagasLivres <= 0)
        {
            return $"Em Atendimento - canil lotado ({VagasOcupadas} de {CapacidadeMaxima} vagas ocupadas).";
        }

        return $"Disponível - restam {vagasLivres} vagas no canil.";
        
    }
    
}
