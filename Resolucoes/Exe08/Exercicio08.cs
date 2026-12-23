// A herança deixa os dados e comportamentos comuns na classe Servico.
// ServicoEstetica e ServicoHospedagem herdam essa base e aplicam suas próprias regras.
// A interface IAgendavel define o contrato de disponibilidade e agendamento.
// Com a interface, a central pode chamar esses comportamentos sem verificar o subtipo.
// Se tudo ficasse somente na classe base, as regras específicas dos subtipos ficariam misturadas nela.
// Neste exemplo, Banho Terapêutico e Internação Felina estão indisponíveis.
// Por isso, o evento chama MostrarAviso para os dois; Banho e Tosa e Hotel Canino não geram aviso.

using PetShopAT.Resolucoes.Exe07;

namespace PetShopAT.Resolucoes.Exe08;

public class Exercicio08
{
    private static void MostrarAviso(Servico servico)
    {
        Console.WriteLine($"Aviso - código {servico.CodigoServico} não pode ser agendado.");
    }

    private static void AdicionarServicos(CentralAtendimento central)
    {
        ServicoEstetica banho = new ServicoEstetica( "Banho e Tosa", "Estetica", "0000000000001", "1", 2015);
        central.ColocarNaFila(banho);

        ServicoEstetica terapeutico = new ServicoEstetica("Banho Terapêutico", "Veterinario", "0000000000201", "2", 2019);
        terapeutico.EstacaoOcupada = true;
        central.ColocarNaFila(terapeutico);

        ServicoHospedagem hotel = new ServicoHospedagem("Hotel Canino", "Hospedagem", "0000000000101", DateTime.Today.AddDays(30), 2018);
        central.ColocarNaFila(hotel);

        ServicoHospedagem internacao = new ServicoHospedagem("Internação Felina", "Veterinario", "0000000000203", new DateTime(2020, 1, 15), 2020);
        central.ColocarNaFila(internacao);
    }

    public static void Executar()
    {
        CentralAtendimento central = new CentralAtendimento();
        central.NotificarIndisponibilidade += MostrarAviso;

        AdicionarServicos(central);
        central.AtenderFila();
    }
    
}

