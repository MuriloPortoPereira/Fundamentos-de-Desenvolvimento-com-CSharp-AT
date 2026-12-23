using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;
using PetShopAT.Resolucoes.Exe11;
using PetShopAT.Resolucoes.Exe12;

namespace PetShopAT.Resolucoes.Exe13;

public class Exercicio13
{
    public static void Executar()
    {
        string pastaArquivos = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");
        
        if (!Directory.Exists(pastaArquivos))
        {
            Directory.CreateDirectory(pastaArquivos);
        }

        string caminhoJson = Path.Combine(pastaArquivos, "petshop.json");
        string caminhoLog = Path.Combine(pastaArquivos, "log.txt");

        ContadorAgendamentos contadorAgendamentos = new ContadorAgendamentos();
        LogDeAgendamentos logAgendamentos = new LogDeAgendamentos(caminhoLog);
        MenuPetShop menuPetShop = new MenuPetShop(caminhoJson);

        menuPetShop.ItemProcessado += logAgendamentos.GravarAgendamento;
        menuPetShop.ItemProcessado += contadorAgendamentos.ContarAgendamento;

        menuPetShop.Executar();

        Console.WriteLine();
        Console.WriteLine($"Agendamentos registrados hoje: {contadorAgendamentos.TotalAgendamentos}");
    }
    
}

