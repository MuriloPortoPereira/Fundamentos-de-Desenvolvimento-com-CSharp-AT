using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;
using PetShopAT.Resolucoes.Exe11;
using PetShopAT.Resolucoes.Exe12;

namespace PetShopAT.Resolucoes.Exe13;

public class AgendamentoEventArgs : EventArgs
{
    public AgendamentoEventArgs(Servico servicoAgendado)
    {
        ServicoAgendado = servicoAgendado;
        DataHora = DateTime.Now;
    }

    public Servico ServicoAgendado { get; }
    public DateTime DataHora { get; }
    
}
