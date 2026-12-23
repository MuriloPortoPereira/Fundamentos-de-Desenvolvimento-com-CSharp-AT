namespace PetShopAT.Resolucoes.Exe06;

public class Exercicio06
{
    public static void Executar()
    {
        Servico servico = new Servico("Banho e Tosa", "Estetica", "0000000000001", 2015);
        
        int anoOriginal = servico.AnoCriacao;
        
        Console.WriteLine($"\n---------------------------------------------------------------------------------------------------------------------\n");
        Console.WriteLine($"Serviço criado: {servico}");
        Console.WriteLine($"Ano atual no serviço: {anoOriginal}");
        Console.WriteLine($"\n---------------------------------------------------------------------------------------------------------------------\n");
        Console.Write("Digite o novo ano de criação do serviço: ");        
        int anoAlterado = int.Parse(Console.ReadLine());
        
        servico.AnoCriacao = anoAlterado;

        if (servico.AnoCriacao == anoAlterado)
        {
            Console.WriteLine($"Resultado: Alteração realizada com Sucesso. Ano: {anoAlterado} | Atualizado!.");
        }
        else
        {
            Console.WriteLine($"Resultado: tentativa recusada; o ano anterior foi mantido.");
        }

        Console.WriteLine($"Ano que ficou no serviço: {servico.AnoCriacao}");
        
        Console.WriteLine($"\n---------------------------------------------------------------------------------------------------------------------\n");
        Console.WriteLine($"Estado final do serviço: {servico}\n");
        Console.WriteLine("Pressione qualquer tecla para encerrar.");
        Console.ReadKey(true);
    }
    
}
