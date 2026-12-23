using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;

namespace PetShopAT.Resolucoes.Exe11;

public class DadosPetShop
{
    public List<ServicoEstetica> Esteticas { get; set; }
    public List<ServicoHospedagem> Hospedagens { get; set; }

    public DadosPetShop()
    {
        Esteticas = new List<ServicoEstetica>();
        Hospedagens = new List<ServicoHospedagem>();
    }
    
}
