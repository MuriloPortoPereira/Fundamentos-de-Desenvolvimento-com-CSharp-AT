namespace PetShopAT.Resolucoes.Exe07;

public abstract class Servico : IAgendavel //
{
    private string _nome;
    private string _categoria;
    private int _anoCriacao;
    private string _codigoServico;

    protected Servico(string nome, string categoria, string codigoServico, int anoCriacao)
    {
        _nome = nome;
        _categoria = categoria;
        _codigoServico = codigoServico;
        AnoCriacao = anoCriacao;
    }

    public string Nome
    {
        get { return _nome; }
        set { _nome = value; }
    }

    public string Categoria
    {
        get { return _categoria; }
        set { _categoria = value; }
    }
    
    public string CodigoServico
    {
        get { return _codigoServico; }
        set { _codigoServico = value; }
    }
    
    public int AnoCriacao
    {
        get { return _anoCriacao; }
        set
        {
            int anoAtual = DateTime.Now.Year;
            bool anoPodeSerUsado = value <= anoAtual;

            if (anoPodeSerUsado)
            {
                _anoCriacao = value;
            }
            
        }
        
    }

    public abstract bool PodeAgendar();
    
    public abstract void ConfirmarAgendamento(); //
    
    public abstract string ResumoDisponibilidade();
    
    public override string ToString()
    {
        string resumo = $"{Nome} ({Categoria}, {AnoCriacao}) - código {CodigoServico}";

        return resumo;
    }
    
}
