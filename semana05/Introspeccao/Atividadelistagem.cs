
 using System.Runtime.CompilerServices;

public class AtividadeDeListagem: Atividade


{
  private int _contador;

  private List<string> _perguntas = new List<string>();

  public  AtividadeDeListagem(string nomedaatividade, string descricao, int duracao)
  :base(nomedaatividade, descricao, duracao) 
 {
   _perguntas.Add("Quem são as pessoas que você aprecia?");
   _perguntas.Add("Quais são seus pontos fortes pessoais?");
   _perguntas.Add("Quem são as pessoas que você ajudou esta semana?");
   _perguntas.Add("Quando você sentiu o Espírito Santo neste mês?");
   _perguntas.Add("Quem são alguns dos seus heróis pessoais?");
 }

 public void Executar()
 {
     _contador = 0; // Começa sem nenhum item contado

    ObterMensagemInicial(); // Mostra nome, descrição e pede a duração

    Console.WriteLine(ObterPerguntasAleatoria); // Mostra um prompt aleatório

    ExibirContagemRegressiva(5); // Dá alguns segundos para o usuário pensar

    ObterListaDoUsuario(); // Usuário começa a digitar os itens

    Console.WriteLine($"Você listou {_contador} itens."); // Mostra quantos itens foram digitados

    ExibirMensagemFinal(); // Finaliza a atividade
 }

 public void ObterPerguntasAleatoria()
 {
     int indice = new Random().Next(_perguntas.Count); // Sorteia uma posição da lista
    
 }

 public List<string> ObterListaDoUsuario()
 {
     List<string> respostas = new List<string>(); // Lista que guardará as respostas

    string resposta = Console.ReadLine(); // Lê o que o usuário digitou

    respostas.Add(resposta); // Adiciona a resposta na lista

    _contador++; // Conta mais um item digitado

    return respostas; // Retorna a lista completa
 }

}