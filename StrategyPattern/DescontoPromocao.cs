namespace StrategyPattern;

public class DescontoPromocao : IDescontoStrategy
{
    public double CalcularDesconto(double valorTotal)
    {
        double desconto = valorTotal * 0.50;
        Console.WriteLine($"  [Promoção] Desconto de 50%: -R${desconto:F2}");
        return valorTotal - desconto;
    }
}