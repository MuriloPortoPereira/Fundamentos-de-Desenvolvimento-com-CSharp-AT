namespace PetShopAT.Resolucoes.Exe06;

public class Servico
{
    private string _nome;
    private string _categoria;
    private int _anoCriacao;
    private string _codigoServico;

    public Servico(string nome, string categoria, string codigoServico, int anoCriacao)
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

    public override string ToString()
    {
        string resumo = $"Serviço: {Nome}" +
                        $" | Categoria: {Categoria}" +
                        $" | Ano: {AnoCriacao}" +
                        $" | Código: {CodigoServico}";
        return resumo;
    }
    
}
