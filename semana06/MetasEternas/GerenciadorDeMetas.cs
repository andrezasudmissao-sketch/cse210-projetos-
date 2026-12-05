
using System.Reflection.Metadata.Ecma335;

public class GerenciadorDeMetas
{
    List<Meta> _meta = new List<Meta>();

    private int _pontos;

    public GerenciadorDeMetas()
    {
        _pontos = 0;
    }

    public void Iniciar()
{
    bool continuar = true;

    while (continuar)
    {
        ExibirInformacaoDoJogador();

        Console.WriteLine("Menu Principal"); //criar Menu Principal
        Console.WriteLine("1. Criar Meta");
        Console.WriteLine("2. Listar Metas");
        Console.WriteLine("3. Registrar Evento");
        Console.WriteLine("4. Salvar Metas");
        Console.WriteLine("5. Carregar Metas");
        Console.WriteLine("6. Sair");

        Console.Write("Escolha uma opção: "); //esperando a escolha do usuário
        int opcao = int.Parse(Console.ReadLine());

        if (opcao == 1)  //se a opção escolhida for 1, chama o método CriarMetas
        {
            CriarMetas();
        }
        else if (opcao == 2)
        {
            ListarDetalhesDasMetas();
        }
        else if (opcao == 3)
        {
            RegistrarMeta();
        }
        else if (opcao == 4)
        {
            SalvarMeta();
        }
        else if (opcao == 5)
        {
            CarregarMetas();
        }
        else if (opcao == 6)
        {
            continuar = false;
        }
    }
}

    public void ExibirInformacaoDoJogador()
    {
     
        Console.WriteLine($"Pontos: {_pontos}");
    }

    public void ListaDoNomesDasMetas()
    {
        //Console.Clear(); não precisa limpar a tela.
        Console.WriteLine("Metas:");
        foreach (Meta meta in _meta)
        {
            Console.WriteLine($"- {meta.Nome}");
        }
    }

    public void ListarDetalhesDasMetas()
    {
         
     Console.WriteLine("Detalhes das Metas:");
        foreach (Meta meta in _meta)
        {
            if (meta.EstaConcluida())
            {
                Console.WriteLine($"[x] {meta}");
            }
            else
            {
                Console.WriteLine($"[ ] {meta}");
            }
            Console.WriteLine($"[] {meta}");
        }

        
    }
    public void CriarMetas()
    {
        
    }
       
    public void RegistrarMeta()
    {
       
    }

    public void SalvarMeta()
    {
        Console.WriteLine("Digite o nome do arquivo para salvar as metas:");
        string nomeArquivo = Console.ReadLine();
    }

    public void CarregarMetas()
    {
        Console.WriteLine("Digite o nome do arquivo para carregar as metas:");
        string nomeArquivo = Console.ReadLine();
    }
    

}