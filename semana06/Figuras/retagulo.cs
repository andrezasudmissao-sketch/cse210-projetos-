
using System.Security.Cryptography.X509Certificates;

public class Retangulo: Figura
{
    protected double _cumprimento;

    protected double _largura;

     public Retangulo(string cor, double cumprimento, double largura) : base(cor)
    {
        _cumprimento = cumprimento;
        _largura = largura;
    }

    public override double ObterArea()
    {
        return _cumprimento * _largura;
    }

}