using PetShopAT.Resolucoes.Exe01;
using PetShopAT.Resolucoes.Exe02;
using PetShopAT.Resolucoes.Exe03;
using PetShopAT.Resolucoes.Exe04;
using PetShopAT.Resolucoes.Exe05;
using PetShopAT.Resolucoes.Exe06;
using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;
using PetShopAT.Resolucoes.Exe11;
using PetShopAT.Resolucoes.Exe12;
using PetShopAT.Resolucoes.Exe13;

public class Program
{
    public static void Main(string[] args)
    {
        
        // COMO USAR ESTE ARQUIVO
        // 1) Crie as classes, interfaces e arquivos de cada exercício dentro da pasta
        //    Resolucoes/ExeXX correspondente (um arquivo por classe ou interface).
        // 2) Aqui no Program.cs, o método ExeXX só CHAMA o que você criou na pasta.
        //    Exemplo: faça o Exercício 1 em Resolucoes/Exe01 e chame esse código dentro do método Exe01().
        // 3) Para testar um exercício por vez, comente as chamadas dos outros aqui no Main.
        // 4) Se o Visual Studio não reconhecer o nome de uma classe, use Ctrl+. e escolha o using sugerido.
        
        //Exe01();
        //Exe02();
        //Exe03();   // pede digitação: descomente para testar
        //Exe04();   // pede digitação: descomente para testar
        //Exe05();
        //Exe06();
        //Exe07();
        //Exe08();
        //Exe09();
        //Exe10();
        //Exe11();
        //Exe12();
        Exe13();   // abre o menu: descomente para testar todo o código
        
        // Testes
        // ServicoEstetica banhoFilhote = new ServicoEstetica("Banho de Filhote", "Estetica", "0000000000003", "4", 2024);
        // salas.RegistrarServico(banhoFilhote);
        // ServicoEstetica tratamentoPelagem = new ServicoEstetica("Tratamento de Pelagem", "Estetica", "0000000000006", "8", 2024);
        // salas.RegistrarServico(tratamentoPelagem);
        
    }

    public static void Exe01()
    {
        Exercicio01.Executar();
    }

    public static void Exe02()
    {
        Exercicio02.Executar();
    }

    public static void Exe03()
    {
        Exercicio03.Executar();
    }

    public static void Exe04()
    {
        Exercicio04.Executar();
    }

    public static void Exe05()
    {
        Exercicio05.Executar();
    }

    public static void Exe06()
    {
        Exercicio06.Executar();
    }

    public static void Exe07()
    {
        Exercicio07.Executar();
    }

    public static void Exe08()
    {
        Exercicio08.Executar();
    }

    public static void Exe09()
    {
        Exercicio09.Executar();
    }

    public static void Exe10()
    {
        Exercicio10.Executar();
    }

    public static void Exe11()
    {
        Exercicio11.Executar();
    }

    public static void Exe12()
    {
        Exercicio12.Executar();
    }

    public static void Exe13()
    {
        Exercicio13.Executar();
    }
}
