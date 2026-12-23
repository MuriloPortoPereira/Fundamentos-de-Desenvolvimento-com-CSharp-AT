using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;

namespace PetShopAT.Resolucoes.Exe10;

public class Exercicio10
{
    public static void Executar()
    {
        SalasAtendimento salas = new SalasAtendimento();

        //Sala 1
        ServicoEstetica banho = new ServicoEstetica("Banho e Tosa", "Estetica", "0000000000001", "1", 2015);
        ServicoEstetica banhoPremium = new ServicoEstetica("Banho Premium", "Estetica", "0000000000002", "2", 2022);
        ServicoEstetica terapeutico = new ServicoEstetica("Banho Terapêutico", "Veterinario", "0000000000201", "3", 2019);

        //Sala 2
        ServicoEstetica tosaHigienica = new ServicoEstetica("Tosa Higiênica", "Estetica", "0000000000004", "5", 2021);
        ServicoEstetica tosaCompleta = new ServicoEstetica("Tosa Completa", "Estetica", "0000000000005", "6", 2023);
        ServicoEstetica limpeza = new ServicoEstetica("Limpeza de Ouvido", "Veterinario", "0000000000202", "7", 2021);

        //Sala 3
        ServicoEstetica corteUnhas = new ServicoEstetica("Corte de Unhas", "Estetica", "0000000000007", "9", 2020);
        ServicoEstetica escovacaoDentaria = new ServicoEstetica("Escovação Dentária", "Estetica", "0000000000008", "10", 2022);
        ServicoEstetica hidratacaoPelagem = new ServicoEstetica("Hidratação da Pelagem", "Estetica", "0000000000009", "11", 2024);
        ServicoEstetica finalizacaoPelagem = new ServicoEstetica("Finalização da Pelagem", "Estetica", "0000000000010", "12", 2024);
        
        //Registro
        salas.RegistrarServico(banho);
        salas.RegistrarServico(banhoPremium);
        salas.RegistrarServico(terapeutico);
        salas.RegistrarServico(tosaHigienica);
        salas.RegistrarServico(tosaCompleta);
        salas.RegistrarServico(limpeza);
        salas.RegistrarServico(corteUnhas);
        salas.RegistrarServico(escovacaoDentaria);
        salas.RegistrarServico(hidratacaoPelagem);
        salas.RegistrarServico(finalizacaoPelagem);
        salas.Exibir();

        Console.Write("Digite o código do serviço para buscar: ");
        string codigoBuscado = Console.ReadLine();
        Console.WriteLine("");
        Console.WriteLine($"Busca do código: {codigoBuscado}");
        Console.WriteLine(salas.BuscarServico(codigoBuscado));
        
    }
    
}
