
public class AtividadeDeReflexao: Atividade
{
    protected  List<string> _reflexoes = new List<string>();

    protected List<string> _perguntas = new List<string>();

    public AtividadeDeReflexao(string nomedaatividade, string descricao, int duracao)
    :base(nomedaatividade, descricao, duracao) 
    {
        
    }

    public void Executar()
    {

        ObterMensagemInicial();
       r
        Console.WriteLine(ObterReflexaoAleatoria());

          int TempoDecorrido = 0;

         while (TempoDecorrido < _duracao){
           
            Console.WriteLine(ObterPerguntaAleatoria());
            ExibirContagemRegressiva(5);
            TempoDecorrido += 5;   //O tempo que passou em cada exercício.
         }

       ExibirMensagemFinal();
    }

    public string ObterReflexaoAleatoria()
    {
        int indice = new Random().Next(_reflexoes.Count);
        return _reflexoes[indice];
    }

    public string ObterPerguntaAleatoria()
    {
        
    }

    public void ExibirReflexao()
    {
        
    }

    public void ExibirPerguntas()
    {
        
    }
}