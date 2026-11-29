
public class AtividadeDeReflexao: Atividade
{
    protected  List<string> _reflexoes = new List<string>();

    protected List<string> _perguntas = new List<string>();

    public AtividadeDeReflexao(string nomedaatividade, string descricao, int duracao)
    :base(nomedaatividade, descricao, duracao) 
    {
        _reflexoes.Add("Pense em uma ocasião em que você defendeu outra pessoa.");
        _reflexoes.Add("Pense em uma ocasião em que você fez algo realmente difícil.");
        _reflexoes.Add("Pense em uma ocasião em que você ajudou alguém necessitado.");
        _reflexoes.Add("Pense em uma ocasião em que você fez algo verdadeiramente altruísta.");


         _perguntas.Add("Por que essa experiência foi significativa para você?");
         _perguntas.Add("Você já fez algo assim antes?");
         _perguntas.Add("Como você começou?");
         _perguntas.Add("Como você se sentiu quando terminou?");
         _perguntas.Add("O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?");
         _perguntas.Add("Qual é a sua coisa favorita sobre essa experiência?");
         _perguntas.Add("O que você pode aprender com essa experiência que se aplica a outras situações?");
         _perguntas.Add("O que você aprendeu sobre si mesmo por meio dessa experiência?");
        _perguntas.Add("Como você pode manter essa experiência em mente no futuro?");

    }

    public void Executar()
    {

        ObterMensagemInicial();
       
        ExibirReflexao();

          int TempoDecorrido = 0;

         while (TempoDecorrido < _duracao){
           
            ExibirPerguntas();
            ExibirContagemRegressiva(5);
            TempoDecorrido += 5;   //O tempo que passou em cada exercício.
         }

       ExibirMensagemFinal();
    }

    public void ObterReflexaoAleatoria()

    {


        int indice = new Random().Next(_reflexoes.Count);  // sorteia uma posição
        //return _reflexoes[indice];  // retorna uma reflexão se não for VOID

        
    }
     public void ObterPerguntaAleatoria()
    {
        int indice = new Random().Next(_perguntas.Count);
       
    }

    public void ExibirReflexao()
    {
        
    }

    public void ExibirPerguntas()
    {
        
    }
}