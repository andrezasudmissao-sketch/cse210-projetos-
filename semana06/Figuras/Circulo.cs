
public class Circulo: Figura
{
    private double _raio;
 
    public Circulo(string cor, double raio) : base(cor) //// chama construtor da classe base
    {
        _raio = raio;
    }

    public override double ObterArea() 
    {
        return Math.PI * _raio * _raio;
    }
}

//Em C#, a palavra-chave override é usada para sobrescrever um método, propriedade ou evento de uma classe base em uma classe derivada.
///Ela permite que uma classe filha forneça uma implementação diferente para um membro que foi declarado como virtual, abstract ou já override na classe pai.