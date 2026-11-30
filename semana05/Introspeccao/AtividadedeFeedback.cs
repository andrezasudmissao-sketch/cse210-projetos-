
public class AtividadeDeFeedback : Atividade
{

    protected string _Comentario;

    protected string _Recomendar;

    public AtividadeDeFeedback(string nomedaatividade, string descricao, int duracao)
  :base(nomedaatividade, descricao, duracao)
    {
        
    }

    public void Executar()
    {
        ObterMensagemInicial();
      
    

         Console.WriteLine("O que achou dessa atividade?"); 
         ExibirContagemRegressiva(5);
         _Comentario = Console.ReadLine(); //guarda a resposta apenas na variável local.

         Console.WriteLine("Recomendaria para outras pessoas? Por quê?");
         ExibirContagemRegressiva(5); 
         _Recomendar = Console.ReadLine(); 

         Console.WriteLine("Obrigada por tirar um tempo para deixar seu Feedback. Ficamos muito felizes.");

        ExibirMensagemFinal();
      
    }
        
    }

//Oberseção: Atividade elaborada por mim. 

