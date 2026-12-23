using System.Text.Json;
using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;

namespace PetShopAT.Resolucoes.Exe11;

public static class JsonServicos
{
    public static void Salvar(List<Servico> servicos, string caminho)
    {
        DadosPetShop dados = new DadosPetShop();
        foreach (Servico servico in servicos)
        {
            if (servico is ServicoEstetica estetica)
            {
                dados.Esteticas.Add(estetica);
            }
            else if (servico is ServicoHospedagem hospedagem)
            {
                dados.Hospedagens.Add(hospedagem);
            }
            
        }

        JsonSerializerOptions opcoes = new JsonSerializerOptions { WriteIndented = true };
        using (FileStream stream = File.Create(caminho))
        {
            JsonSerializer.Serialize(stream, dados, opcoes);
        }
        
    }

    public static List<Servico> Carregar(string caminho)
    {
        using (FileStream stream = File.OpenRead(caminho))
        {
            DadosPetShop dados = JsonSerializer.Deserialize<DadosPetShop>(stream);

            List<Servico> servicos = new List<Servico>();

            foreach (ServicoEstetica estetica in dados.Esteticas)
            {
                servicos.Add(estetica);
            }

            foreach (ServicoHospedagem hospedagem in dados.Hospedagens)
            {
                servicos.Add(hospedagem);
            }

            return servicos;
            
        }
        
    }
    
}
