
public class MetaDeListaDeTarefas : Meta
{
    protected int _concluidas;

    protected int _total;

    protected int _bonus;

      public MetaDeListaDeTarefas(string nome, string descricao, int pontos, int total, int bonus)  : base(nome, descricao, pontos)
    {
       _concluidas = 0;  //Construtor inicializando _concluidas = 0.
       _total = total;
       _bonus = bonus;
    }

    public override void RegistrarEvento()
    {
        if (_concluidas < _total)
        {
            _concluidas++;
        }
    }

    public override bool EstaConcluida()
    {
        return _concluidas >= _total;
    }
    public override string ObterDetalhesEmTexto()
    {
        return $"{_nome} {_descricao} ({_concluidas}/{_total}) {_pontos}";
    }

    public override string ObterRepresentacaoEmTexto()

    {
        return $"{_nome} {_descricao} {_pontos} {_concluidas}/{_total} {_bonus}";
    }
}