namespace PetShopAT.Resolucoes.Exe02;

public class Exercicio02
{
    public static void Executar()
    {
        int diaCheckIn = 0, diaCheckOut = 15;
        byte diariasContratadas = 10;
        int diariasUtilizadas = diaCheckOut - diaCheckIn;
        int excedeuDias = diariasUtilizadas - diariasContratadas;

        if (diariasUtilizadas > diariasContratadas)
        {
            Console.WriteLine($"O pet ficou {diariasUtilizadas} dias hospedado.");
            Console.WriteLine($"Diárias contratadas: {diariasContratadas} dias");
            Console.Write($"Excedeu as diaria em {excedeuDias} dia(s).");
        }
        
    }

}
