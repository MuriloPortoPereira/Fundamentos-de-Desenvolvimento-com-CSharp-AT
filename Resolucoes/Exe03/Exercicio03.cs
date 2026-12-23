namespace PetShopAT.Resolucoes.Exe03;

public class Exercicio03
{
    public static void Executar()
    {
        double multaDiaria = 60;
        Console.Write("Digite número negativo para finalizar");
        Console.Write("\nDias de atraso da retirada Hospede: ");
        int diasAtraso = int.Parse(Console.ReadLine());

        while (diasAtraso >= 0)
        {
            string estadoTutor;
            
            Console.Write("Atrasos anteriores: ");
            int atrasosAnteriores = int.Parse(Console.ReadLine());
            
            if (diasAtraso == 0) 
            {
                estadoTutor = "regular";
            } 
            else if (atrasosAnteriores >= 2) 
            {
                estadoTutor = "suspenso";
            } 
            else 
            {
                estadoTutor = "em alerta";
            }

            double penalidadeMulta = diasAtraso * multaDiaria;

            if (atrasosAnteriores >= 2)
            {
                penalidadeMulta *= 2;
            }

            Console.WriteLine($"Estado do tutor: {estadoTutor} | Penalidade: R$ {penalidadeMulta:F2} \n");
            Console.Write("Dias de atraso na retirada do pet (número negativo para encerrar): ");
            diasAtraso = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Encerrado.");
        
    }
}
