
using System.Reflection.PortableExecutable;

public abstract class Figura
{
    protected string _cor;

    public Figura(string cor) 
    {
        _cor = cor;
    }


    public string ObterCor()
    {
        return _cor;
    }

    public void DefinirCor(string _cor)
    {
        this._cor = _cor;
    }

    // Como não faz sentido definir um corpo padrão para este método na classe base,
    // em vez de criar uma função "virtual" aqui, como:
    //
    // public virtual double GetArea()
    // {
    //     return 0;
    // }
    //
    // Podemos, em vez disso, declarar a função como uma função "abstrata". Isso significa
    // que ela é uma função virtual vazia que deve ser implementada ou "preenchida" por
    // qualquer classe que herde de Forma. Então, qualquer classe que tenha um método abstrato
    // também deve ser declarada como abstrata.
    public abstract double ObterArea();


}

//abstract em C# serve para definir algo que não tem uma implementação completa e que deve ser implementado pelas classes filhas.

//virtual → já tem uma implementação, mas pode ser alterada.
//abstract → não tem implementação e obriga a classe filha a criar uma.
//Em C#, this é uma referência para a instância atual da classe, ou seja, para o próprio objeto que está executando o método.