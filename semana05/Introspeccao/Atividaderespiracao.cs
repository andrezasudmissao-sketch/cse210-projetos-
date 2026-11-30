

public class AtividadeDeRespiracao : Atividade
{

    public AtividadeDeRespiracao(string nomedaatividade, string descricao, int duracao)
    : base(nomedaatividade, descricao, duracao)
        
    {
      
    }

    public void Executar()

    {

      ObterMensagemInicial();
      
      int TempoDecorrido = 0;
    
       while (TempoDecorrido < _duracao){ //while já vai fazer o loop, não preciso escrever o ciclo mais de uma vez. 

         Console.WriteLine("Inspire profundamente...."); 
         ExibirContagemRegressiva(5);
         Console.WriteLine("Expire devagar...");
         ExibirContagemRegressiva(5); 
         TempoDecorrido += 10;   //O tempo que passou em cada exercício.

    
       }

       ExibirMensagemFinal();
      
    }

}