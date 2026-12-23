using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;

namespace PetShopAT.Resolucoes.Exe10;

public class SalasAtendimento
{
    private string[,] _nomesServicos = new string[3, 4];
    private string[,] _codigosServicos = new string[3, 4];

    public void RegistrarServico(ServicoEstetica servico)
    {
        int numeroEstacao = int.Parse(servico.EstacaoAtendimento);
        int indiceEstacao = numeroEstacao - 1;

        int sala = indiceEstacao / 4;
        int mesa = indiceEstacao % 4;

        _nomesServicos[sala, mesa] = servico.Nome;
        _codigosServicos[sala, mesa] = servico.CodigoServico;
    }

    public void Exibir()
    {
        for (int sala = 0; sala < _codigosServicos.GetLength(0); sala++)
        {
            Console.WriteLine($"Sala {sala + 1}:");

            for (int mesa = 0; mesa < _codigosServicos.GetLength(1); mesa++)
            {
                string codigo = _codigosServicos[sala, mesa];

                if (codigo == null)
                {
                    Console.WriteLine($"- Mesa {mesa + 1}: Disponível / Livre.");
                }
                else
                {
                    string nomeServico = _nomesServicos[sala, mesa];
                    Console.WriteLine($"- Mesa {mesa + 1}: {nomeServico} | Cod. {codigo}");
                }
            }

            Console.WriteLine();
        }
    }

    public string BuscarServico(string codigoProcurado)
    {
        for (int sala = 0; sala < _codigosServicos.GetLength(0); sala++)
        {
            for (int mesa = 0; mesa < _codigosServicos.GetLength(1); mesa++)
            {
                string codigoAtual = _codigosServicos[sala, mesa];

                if (codigoAtual == codigoProcurado)
                {
                    string nomeServico = _nomesServicos[sala, mesa];
                    return $"Serviço encontrado: {nomeServico}. Local: Sala {sala + 1}, mesa {mesa + 1}";
                }
            }
        }

        return "Nenhum serviço cadastrado com esse código.";
        
    }
    
}
