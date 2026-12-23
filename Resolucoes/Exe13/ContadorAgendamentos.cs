using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;
using PetShopAT.Resolucoes.Exe11;
using PetShopAT.Resolucoes.Exe12;

namespace PetShopAT.Resolucoes.Exe13;

public class ContadorAgendamentos
{
    public int TotalAgendamentos { get; private set; }

    public void ContarAgendamento(object sender, AgendamentoEventArgs dadosAgendamento)
    {
        TotalAgendamentos = TotalAgendamentos + 1;
    }
    
}
