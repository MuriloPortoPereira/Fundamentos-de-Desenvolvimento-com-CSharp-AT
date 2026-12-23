using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;

namespace PetShopAT.Resolucoes.Exe09;

public class Exercicio09
{
    public static void Executar()
    {
        TestarAgendamento();
        TestarCodigos();
    }

    private static void TestarAgendamento()
    {
        Console.WriteLine("Agendamento:");

        ServicoAgendamento agendamento = new ServicoAgendamento();
        ServicoEstetica banho = new ServicoEstetica("Banho e Tosa", "Estetica", "0000000000001", "1", 2015);

        try
        {
            agendamento.Agendar(banho);

            Console.WriteLine();
            Console.WriteLine("Nova tentativa com o mesmo serviço");
            agendamento.Agendar(banho);
        }
        catch (AtendimentoJaAgendadoException erro)
        {
            Console.WriteLine("O segundo agendamento foi recusado.");
            Console.WriteLine(erro.Message);
        }
        finally
        {
            Console.WriteLine("Atendimento encerrado.");
        }
    }

    private static void TestarCodigos()
    {
        Console.WriteLine();
        Console.WriteLine("Validação de códigos:");
        
        // Codigos a serem testados:
        string[] testes = { "0000000000001", "123", "78910001000AB" };
        
        foreach (string teste in testes)
        {
            if (ValidadorCodigo.TryConferirCodigo(teste, out string codigo))
            {
                Console.WriteLine($"Código {codigo} está válido.");
            }
            else
            {
                Console.WriteLine($"Código {teste} está inválido.");
            }
            
        }
        
    }
    
}
