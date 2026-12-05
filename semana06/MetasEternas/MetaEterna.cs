
public class MetaEterna : Meta
{
    protected bool _estaConcluida;

    public MetaEterna(string nome, string descricao, int pontos) : base(nome, descricao, pontos)
    {
      
    }

    public override void RegistrarEvento()
   {
     //....
   }
    

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterRepresentacaoEmTexto()

    {
       return $"{_nome} {_descricao} {_pontos}";
    }
  }
