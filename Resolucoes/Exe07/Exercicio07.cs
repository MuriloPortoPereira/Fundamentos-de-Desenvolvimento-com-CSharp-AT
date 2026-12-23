namespace PetShopAT.Resolucoes.Exe07;

// Justificativa
//
// Is é mais legível quando verifico o tipo e uso a variável dentro do mesmo if.
//
// As fica melhor quando guardo o resultado da conversão e verifico se ele é null antes de usar.
// Se for null, o if não executa e o código entra no else.

public class Exercicio07
{
    //  Estudo: 
    //  O is verifica se o serviço é do tipo ServicoEstetica
    // 
    //     if (servico      is       ServicoEstetica                estetica)
    //          |            |              |                           |
    //     Objeto Nome /  É "is"  / TipoClasse ServicoEstetica / Variavel Criada
    //
    // Se for cria a variável estetica e usa no if.
    //
    // Se sim, if é acionado e retorna mensagem.
    
    private static void MostrarIs(Servico servico)
    {
        if (servico is ServicoEstetica estetica)
        {
            Console.WriteLine($"{servico.Nome} atende na estação {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"{servico.Nome} não tem estação (é hospedagem)");
        }
    }
    
    //  Estudo: 
    //  O as tenta converter o serviço para estética e se não for desse tipo, retorna null (Verifica se faz parte ou não)
    //  Então verifica antes de chamar a estação de Atendimento.
    //
    //     servico    as     ServicoEstetica
    //       |        |        |
    // Objeto Nome / "as" / Tipo procurado
    //
    //     if (estetica != null)
    //
    // A checagem de null confirma se pode acessar EstacaoAtendimento.
    
    private static void MostrarAs(Servico servico)
    {
        ServicoEstetica estetica = servico as ServicoEstetica;
        
        if (estetica != null)
        {
            Console.WriteLine($"{servico.Nome} atende na estação {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"{servico.Nome} não tem estação (é hospedagem)");
        }
    }

    public static void Executar()
    {
        Servico banho = new ServicoEstetica("Banho e Tosa", "Estetica", "0000000000001", "1", 2015);
        Servico hotel = new ServicoHospedagem("Hotel Canino", "Hospedagem", "0000000000101", DateTime.Today.AddDays(30), 2018);
        
        Console.WriteLine("Usando is");
        Console.WriteLine();
        
        MostrarIs(banho);
        MostrarIs(hotel);
        
        banho.ConfirmarAgendamento();
        hotel.ConfirmarAgendamento();
        
        Console.WriteLine();
        Console.WriteLine("Disponibilidade após o agendamento");
        
        Console.WriteLine(banho.ResumoDisponibilidade());
        Console.WriteLine(hotel.ResumoDisponibilidade());
        
        Console.WriteLine();
        Console.WriteLine("Usando as");
        Console.WriteLine();
        
        MostrarAs(banho);
        MostrarAs(hotel);
        
        banho.ConfirmarAgendamento();
        hotel.ConfirmarAgendamento();
        
        Console.WriteLine();
        Console.WriteLine("Disponibilidade após confirmar novamente");
        Console.WriteLine(banho.ResumoDisponibilidade());
        Console.WriteLine(hotel.ResumoDisponibilidade());
    }
}
