namespace PetShopAT.Resolucoes.Exe04;

public class Exercicio04
{
    public static void Executar()
    {
        bool entradaEmAndamento = true;
        Console.WriteLine("Envie uma linha vazia para encerrar.");
        Console.WriteLine("Digite um serviço no formato: (Nome;Categoria;Ano;Código) ");
        Console.Write("Insira Serviço: ");

        while (entradaEmAndamento)
        {
            string linha = Console.ReadLine();

            if (string.IsNullOrEmpty(linha))
            {
                entradaEmAndamento = false;
            }
            else
            {
                string[] camposServico = linha.Split(';');

                if (camposServico.Length < 4)
                {
                    Console.WriteLine($"Erro: foram informados {camposServico.Length} campos. São necessários 4.");
                }
                else
                {
                    Console.Write($"Inserido com Sucesso!\n" + 
                        $"Serviço: {camposServico[0]} | Categoria: {camposServico[1]} | " +
                        $"Ano: {camposServico[2]} | Código: {camposServico[3]}");
                }
                
            }
            
        }
        
    }
    
}

