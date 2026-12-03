
public class Quadrado : Figura
{
    private double _Lado;

    public Quadrado(string cor, double lado) : base(cor)
    {
        _Lado = lado;
    }

    public override double ObterArea()
    {
        return _Lado * _Lado;
    }
}