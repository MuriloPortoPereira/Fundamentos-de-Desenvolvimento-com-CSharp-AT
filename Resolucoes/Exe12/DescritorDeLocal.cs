using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;
using PetShopAT.Resolucoes.Exe11;

namespace PetShopAT.Resolucoes.Exe12;

public static class DescritorDeLocal
{
    public static string Descrever(Servico servico)
    {
        switch (servico)
        {
            case ServicoEstetica estetica:
                return $"Estação {estetica.EstacaoAtendimento}";
            
            case ServicoHospedagem hospedagem:
                return $"Canil (saída prevista em {hospedagem.DataPrevistaSaida:dd/MM/yyyy})";
            
            default:
                return "Local desconhecido";
            
        }
        
    }
    
}
