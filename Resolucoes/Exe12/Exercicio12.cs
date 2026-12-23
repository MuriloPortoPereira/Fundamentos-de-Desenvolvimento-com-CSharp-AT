using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;
using PetShopAT.Resolucoes.Exe11;

namespace PetShopAT.Resolucoes.Exe12;

public class Exercicio12
{
    public static void Executar()
    {
        ServicoAgendamento agendamento = new ServicoAgendamento();
        ServicoEstetica banho = new ServicoEstetica("Banho e Tosa", "Estetica", "0000000000001", "1", 2015);
        ServicoHospedagem hotel = new ServicoHospedagem("Hotel Canino", "Hospedagem", "0000000000101", DateTime.Today.AddDays(30), 2018);

        Console.WriteLine("Antes do agendamento");
        Console.WriteLine(DescritorDeLocal.Descrever(banho));
        Console.WriteLine(DescritorDeLocal.Descrever(hotel));

        agendamento.Agendar(banho);
        agendamento.Agendar(hotel);

        try
        {
            agendamento.Agendar(banho);
        }
        catch (AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine($"Não foi possível agendar: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Disponibilidade após os agendamentos");
        Console.WriteLine(banho.ResumoDisponibilidade());
        Console.WriteLine(hotel.ResumoDisponibilidade());
        
    }
    
}
