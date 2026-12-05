
public class MetaSimples : Meta
{
    protected bool _estaConcluida;

    public MetaSimples(string nome, string descricao, int pontos)  : base(nome, descricao, pontos)
    {
        _estaConcluida = false;
    }

      public override void RegistrarEvento()
    {
        _estaConcluida = true;
    }

    public override bool EstaConcluida()
    {
        return _estaConcluida;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"{_nome} {_descricao} {_estaConcluida} {_pontos}";
    }
}