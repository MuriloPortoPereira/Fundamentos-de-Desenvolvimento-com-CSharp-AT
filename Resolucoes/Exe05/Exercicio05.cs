namespace PetShopAT.Resolucoes.Exe05;

public class Exercicio05
{
    private static (bool Valida, string MensagemErro, string Nome, string Categoria, string Ano, string Codigo) ParsearLinha(string linha)
    {
        string[] campos = linha.Split(';');

        if (campos.Length < 4)
        {
            string erro = $"A linha tem {campos.Length} campos; são necessários 4.";
            return (false, erro, "", "", "", "");
        }

        return (true, "", campos[0], campos[1], campos[2], campos[3]);
        
    }

    private static string FormatarResumo(string nome, string categoria, string ano, string codigo)
    {
        return FormatarResumo(nome, categoria, ano, codigo, false);
    }

    private static string FormatarResumo(string nome, string categoria, string ano, string codigo, bool incluirCodigo)
    {
        if (incluirCodigo)
        {
            return $"{nome} ({categoria}, {ano}) - código {codigo}";
        }
        
        return $"{nome} ({categoria}, {ano})";
        
    }

    public static void Executar()
    {
        string[] linhas =
        {
            "Consulta Clinica;Veterinario",
            "Banho e Tosa;Estetica;2015;0000000000001",
            "Hotel Canino;Hospedagem;2018;0000000000100",
        };

        foreach (string linha in linhas)
        {
            var resultado = ParsearLinha(linha);

            if (!resultado.Valida)
            {
                Console.WriteLine(resultado.MensagemErro);
            }
            else
            {
                Console.WriteLine(FormatarResumo(resultado.Nome, resultado.Categoria, resultado.Ano, resultado.Codigo));
                Console.WriteLine(FormatarResumo(resultado.Nome, resultado.Categoria, resultado.Ano, resultado.Codigo, true));
            }
            
        }
        
    }
    
}
