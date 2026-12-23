using PetShopAT.Resolucoes.Exe07;

namespace PetShopAT.Resolucoes.Exe08;

public class CentralAtendimento
{
    private List<Servico> _fila = new List<Servico>();

    public event Action<Servico> NotificarIndisponibilidade;

    public void ColocarNaFila(Servico servico)
    {
        _fila.Add(servico);
    }

    public void AtenderFila()
    {
        foreach (Servico servico in _fila)
        {
            Console.WriteLine();
            Console.WriteLine($"{servico.Nome} - ({servico.CodigoServico})");
            Console.WriteLine($"{servico.ResumoDisponibilidade()}");

            AvisarSeIndisponivel(servico);
        }
        
    }

    private void AvisarSeIndisponivel(Servico servico)
    {
        if (servico.PodeAgendar())
        {
            return;
        }

        if (NotificarIndisponibilidade != null)
        {
            NotificarIndisponibilidade(servico);
        }
        
    }
    
}
