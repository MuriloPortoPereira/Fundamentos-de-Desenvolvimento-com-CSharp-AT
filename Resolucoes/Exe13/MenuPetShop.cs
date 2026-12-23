using PetShopAT.Resolucoes.Exe07;
using PetShopAT.Resolucoes.Exe08;
using PetShopAT.Resolucoes.Exe09;
using PetShopAT.Resolucoes.Exe10;
using PetShopAT.Resolucoes.Exe11;
using PetShopAT.Resolucoes.Exe12;

namespace PetShopAT.Resolucoes.Exe13;

public class MenuPetShop
{
    private List<Servico> _servicos = new List<Servico>();
    private ServicoAgendamento _agendamento = new ServicoAgendamento();
    private string _caminhoJson;

    public event EventHandler<AgendamentoEventArgs> ItemProcessado;

    public MenuPetShop(string caminhoJson)
    {
        _caminhoJson = caminhoJson;
    }

    public void Executar()
    {
        int opcao = -1;
        while (opcao != 0)
        {
            Console.WriteLine();
            Console.WriteLine("PataFelizes - PetShop e Veterinaria");
            Console.WriteLine("1 - Cadastrar serviço de estética");
            Console.WriteLine("2 - Cadastrar serviço de hospedagem (hotel ou internação)");
            Console.WriteLine("3 - Listar serviços");
            Console.WriteLine("4 - Agendar um serviço");
            Console.WriteLine("5 - Buscar por código do serviço");
            Console.WriteLine("6 - Salvar em JSON");
            Console.WriteLine("7 - Carregar do JSON");
            Console.WriteLine("8 - Serviços por categoria");
            Console.WriteLine("0 - Sair");

            opcao = LerNumero("Escolha: ");

            switch (opcao)
            {
                case 1:
                    CadastrarEstetica();
                    break;
                case 2:
                    CadastrarHospedagem();
                    break;
                case 3:
                    ListarServicos();
                    break;
                case 4:
                    AgendarServico();
                    break;
                case 5:
                    BuscarServico();
                    break;
                case 6:
                    SalvarServicosJson();
                    break;
                case 7:
                    CarregarServicosJson();
                    break;
                case 8:
                    ConsultarPorCategoria();
                    break;
                case 0:
                    Console.WriteLine("Boas festas, professor! Feliz Natal e um ótimo Ano Novo para você e sua família!");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
            
        }
        
    }

    private void CadastrarEstetica()
    {
        string codigo = LerCodigoValido();
        
        if (codigo == null)
        {
            return;
        }
        
        string nome = LerEntrada("Nome: ");
        string categoria = LerEntrada("Categoria (Estetica, Hospedagem ou Veterinario): ");
        int ano = LerNumero("Ano de criação: ");
        string estacao = LerEntrada("Estação de atendimento (ex.: 2): ");

        _servicos.Add(new ServicoEstetica(nome, categoria, codigo, estacao, ano));
        Console.WriteLine("Serviço de estética cadastrado!");
        
    }

    private void CadastrarHospedagem()
    {
        string codigo = LerCodigoValido();
        
        if (codigo == null)
        {
            return;
        }
        
        string nome = LerEntrada("Nome: ");
        string categoria = LerEntrada("Categoria (Estetica, Hospedagem ou Veterinario): ");
        int ano = LerNumero("Ano de criação: ");
        int dias = LerNumero("Dias até a saída prevista (a partir de hoje): ");

        _servicos.Add(new ServicoHospedagem(nome, categoria, codigo, DateTime.Today.AddDays(dias), ano));
        Console.WriteLine("Serviço de hospedagem cadastrado!");
        
    }

    private void AgendarServico()
    {
        string codigo = LerEntrada("Código do serviço a agendar: ");

        Servico encontrado = null;
        foreach (Servico servico in _servicos)
        {
            if (servico.CodigoServico == codigo)
            {
                encontrado = servico;
                break;
            }
        }

        if (encontrado == null)
        {
            Console.WriteLine("Código não encontrado.");
            return;
        }

        try
        {
            _agendamento.Agendar(encontrado);

            if (ItemProcessado != null)
            {
                ItemProcessado(this, new AgendamentoEventArgs(encontrado));
            }
        }
        catch (AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine($"Não foi possível agendar: {ex.Message}");
        }
        
    }

    private void ListarServicos()
    {
        if (_servicos.Count == 0)
        {
            Console.WriteLine("Nenhum serviço cadastrado.");
            return;
        }

        foreach (Servico servico in _servicos)
        {
            Console.WriteLine();
            Console.WriteLine(servico);
            Console.WriteLine($"  {servico.ResumoDisponibilidade()}");
        }
        
    }

    private void BuscarServico()
    {
        string codigo = LerEntrada("Código do serviço a buscar: ");
        ResultadoDisponibilidade resultado = ConsultaServicos.BuscarPorCodigo(_servicos, codigo);
        Console.WriteLine(ConsultaServicos.DescreverMensagem(resultado));
    }

    private void ConsultarPorCategoria()
    {
        Dictionary<string, List<Servico>> porCategoria = AgrupadorDeServicos.Agrupar(_servicos);

        foreach (KeyValuePair<string, List<Servico>> par in porCategoria)
        {
            Console.WriteLine($"{par.Key} - {par.Value.Count} serviço(s)");
            foreach (Servico servico in par.Value)
            {
                Console.WriteLine($"   - {servico.Nome}");
            }
            
        }
        
    }

    private void CarregarServicosJson()
    {
        if (!File.Exists(_caminhoJson))
        {
            Console.WriteLine("Ainda não existe arquivo salvo.");
            return;
        }

        _servicos = JsonServicos.Carregar(_caminhoJson);
        Console.WriteLine($"{_servicos.Count} serviço(s) carregado(s).");
        
    }

    private void SalvarServicosJson()
    {
        JsonServicos.Salvar(_servicos, _caminhoJson);
        Console.WriteLine($"Salvo em {_caminhoJson}");
    }

    private string LerCodigoValido()
    {
        while (true)
        {
            string texto = LerEntrada("Código do serviço (13 números): ");
            if (texto == null)
            {
                return null;
            }
            if (ValidadorCodigo.TryConferirCodigo(texto, out string codigo))
            {
                return codigo;
            }
            Console.WriteLine("Código inválido. Digite exatamente 13 números.");
            
        }
        
    }

    private int LerNumero(string pergunta)
    {
        while (true)
        {
            string texto = LerEntrada(pergunta);
            if (texto == null)
            {
                return 0;
            }
            if (int.TryParse(texto, out int valor))
            {
                return valor;
            }
            Console.WriteLine("Digite um número inteiro.");
            
        }
        
    }

    private string LerEntrada(string pergunta)
    {
        Console.Write(pergunta);
        string texto = Console.ReadLine();
        
        if (texto == null)
        {
            return null;
        }
        
        return texto.Trim();
    }

}
