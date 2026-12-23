using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;

namespace PetShopAT.Resolucoes.Exe11;

public class Exercicio11
{
    private static void DemonstrarAgrupamento(List<Servico> servicos)
    {
        Dictionary<string, List<Servico>> porCategoria = AgrupadorDeServicos.Agrupar(servicos);

        string categoriaMaisComum = "";
        int maiorQuantidade = 0;
        foreach (KeyValuePair<string, List<Servico>> grupo in porCategoria)
        {
            int quantidadeNaCategoria = grupo.Value.Count;
            Console.WriteLine($"- {grupo.Key}: {quantidadeNaCategoria} serviço(s)");
            if (quantidadeNaCategoria > maiorQuantidade)
            {
                maiorQuantidade = quantidadeNaCategoria;
                categoriaMaisComum = grupo.Key;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Categoria com mais serviços: {categoriaMaisComum}");
        
    }

    private static void DemonstrarJson(List<Servico> servicos)
    {
        string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");
        Directory.CreateDirectory(pasta);
        string caminho = Path.Combine(pasta, "servicos.json");

        JsonServicos.Salvar(servicos, caminho);
        List<Servico> servicosCarregados = JsonServicos.Carregar(caminho);
        
        Console.WriteLine($"Serviços antes de salvar: {servicos.Count}");
        Console.WriteLine($"Serviços carregados: {servicosCarregados.Count}");
        Console.WriteLine();
        Console.WriteLine("Primeiro serviço carregado:");
        Console.WriteLine($"- {servicosCarregados[0]}");
        
    }

    private static void DemonstrarRecord(List<Servico> servicos, ServicoEstetica servicoEmAtendimento)
    {
        servicoEmAtendimento.EstacaoOcupada = true;
        
        ResultadoDisponibilidade resultadoBanho = ConsultaServicos.BuscarPorCodigo(servicos, "0000000000001");
        Console.WriteLine(ConsultaServicos.DescreverMensagem(resultadoBanho));
        Console.WriteLine();
        
        ResultadoDisponibilidade resultadoBanhoTerapeutico = ConsultaServicos.BuscarPorCodigo(servicos, "0000000000201");
        Console.WriteLine(ConsultaServicos.DescreverMensagem(resultadoBanhoTerapeutico));
        Console.WriteLine();
        
        ResultadoDisponibilidade resultadoCodigoInexistente = ConsultaServicos.BuscarPorCodigo(servicos, "0000000000000");
        Console.WriteLine(ConsultaServicos.DescreverMensagem(resultadoCodigoInexistente));
        Console.WriteLine();
        
        ResultadoDisponibilidade resultadoReservado = new ResultadoDisponibilidade("Limpeza de Ouvido", "Reservado");
        Console.WriteLine(ConsultaServicos.DescreverMensagem(resultadoReservado));
        
    }

    private static void DemonstrarLambdas(List<Servico> servicos)
    {
        Func<Servico, bool> ehServicoVeterinario = servico => servico.Categoria == "Veterinario";
        Action<Servico> mostrarResumo = servico => Console.WriteLine($"- {servico.Nome} ({servico.AnoCriacao})");
        
        List<Servico> servicosFiltrados = new List<Servico>();
        
        foreach (Servico servicoAtual in servicos)
        {
            if (ehServicoVeterinario(servicoAtual))
            {
                servicosFiltrados.Add(servicoAtual);
            }
        }

        servicosFiltrados.Sort((servicoA, servicoB) => servicoA.AnoCriacao.CompareTo(servicoB.AnoCriacao));

        foreach (Servico servicoAtual in servicosFiltrados)
        {
            mostrarResumo(servicoAtual);
        }
        
    }

    public static void Executar()
    {
        ServicoEstetica banhoETosa = new ServicoEstetica("Banho e Tosa", "Estetica", "0000000000001", "1", 2015);
        ServicoEstetica banhoTerapeutico = new ServicoEstetica("Banho Terapêutico", "Veterinario", "0000000000201", "2", 2019);
        ServicoEstetica limpezaDeOuvido = new ServicoEstetica("Limpeza de Ouvido", "Veterinario", "0000000000202", "3", 2021);
        ServicoHospedagem hotelCanino = new ServicoHospedagem("Hotel Canino", "Hospedagem", "0000000000101", DateTime.Today.AddDays(30), 2018);
        ServicoHospedagem internacaoFelina = new ServicoHospedagem("Internação Felina", "Veterinario", "0000000000203", new DateTime(2020, 1, 15), 2020);
        
        List<Servico> servicos = new List<Servico>();
        
        servicos.Add(banhoETosa);
        servicos.Add(banhoTerapeutico);
        servicos.Add(limpezaDeOuvido);
        servicos.Add(hotelCanino);
        servicos.Add(internacaoFelina);
        
        Console.WriteLine("Agrupamento por categoria:");
        DemonstrarAgrupamento(servicos);
        Console.WriteLine();
        Console.WriteLine("Salvar e carregar em JSON:");
        DemonstrarJson(servicos);
        Console.WriteLine();
        Console.WriteLine("Consulta de disponibilidade:");
        DemonstrarRecord(servicos, banhoTerapeutico);
        Console.WriteLine();
        Console.WriteLine("Serviços veterinários em ordem de ano:");
        DemonstrarLambdas(servicos);
        
    }
    
}
