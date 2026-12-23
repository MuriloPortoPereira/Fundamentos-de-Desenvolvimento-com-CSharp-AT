using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;

namespace PetShopAT.Resolucoes.Exe11;

public static class AgrupadorDeServicos
{
    public static Dictionary<string, List<Servico>> Agrupar(List<Servico> servicos)
    {
        Dictionary<string, List<Servico>> porCategoria = new Dictionary<string, List<Servico>>();

        foreach (Servico servico in servicos)
        {
            string categoria = servico.Categoria;

            if (porCategoria.ContainsKey(categoria))
            {
                porCategoria[categoria].Add(servico);
            }
            else
            {
                List<Servico> servicosDaCategoria = new List<Servico>();
                servicosDaCategoria.Add(servico);
                porCategoria.Add(categoria, servicosDaCategoria);
            }
        }

        return porCategoria;
        
    }
    
}
