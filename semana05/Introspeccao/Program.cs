using System;

class Program
{
    static void Main(string[] args)
    {
     while(true)
     {

            Console.WriteLine("Escolha uma opção:");  //Mostrar menu
            Console.WriteLine("1. Executa Respiração.");
            Console.WriteLine("2. Executar Reflexão.");
            Console.WriteLine("3. Executar Listagem");
            Console.WriteLine("4. Encerra");

             string opcao = Console.ReadLine(); // Ler opção
     

     if (opcao == "1")   //escolher 
            {
           AtividadeDeRespiracao atividade = new AtividadeDeRespiracao("Respiração", "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração.", 0); 
           atividade.Executar();
            }

   else if (opcao == "2")
            {
             AtividadeDeReflexao atividade = new AtividadeDeReflexao("Reflexão", "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida.", 0); 
             atividade.Executar();
            }
    else if (opcao == "3")
            {
            AtividadeDeListagem atividade = new AtividadeDeListagem("Listagem", "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área.", 0); 
            atividade.Executar();
            }

   else if (opcao == "4")
            {
                AtividadeDeFeedback atividade = new AtividadeDeFeedback("Feedback", "Esta atividade ajudará você a registrar suas impressões sobre as atividades realizadas e fornecer sugestões para torná-las ainda melhores.", 0);
                atividade.Executar();
            }

   else if (opcao == "5")
           {
    Console.WriteLine("A atividade foi encerrada");
    break;
           }
            
    else
            {
               Console.WriteLine("A atividade foi encerrada");
            }
   
     
        
    }
}
}