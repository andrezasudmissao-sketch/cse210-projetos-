
public abstract class Meta 

{
    protected string _nome;

    protected string _descricao;

    protected int _pontos;

    public Meta(string nome, string descricao, int pontos) 
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public abstract void RegistrarEvento(); //método abstrato → não possui implementação na classe base, mas deve ser implementado nas classes derivadas. Sem {}.
    

    public abstract bool EstaConcluida();
    
    public virtual string ObterDetalhesEmTexto()
    {
      
    string status;

    if (EstaConcluida())
    {
        status = "[x]"; //ou "[concluída]"
    }
    else
    {
        status = "[ ]"; //ou "[não concluída]"
    }

    return $"{_nome} {_descricao} {status}";
    }
    
    

    public abstract string ObterRepresentacaoEmTexto();
    
   
}

//private → somente a própria classe.
//protected → a própria classe e suas classes derivadas.
//public → qualquer lugar.