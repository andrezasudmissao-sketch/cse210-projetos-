
public class MetaDeEstudoSecular : Meta
{
    protected bool _estaConcluida;

    public MetaDeEstudoSecular(string nome, string descricao, int pontos) : base(nome, descricao, pontos)
    {
        _estaConcluida = false;
    }

      public override void RegistrarEvento()
    {
       
    }

    public override bool EstaConcluida()
    {
         _estaConcluida = true;
        return _estaConcluida;
    }

    public override string ObterRepresentacaoEmTexto()

    {
        
    }
}
