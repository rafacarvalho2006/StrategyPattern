namespace StrategyPattern;

public class DescontoVIP : IDescontoStrategy
{
    public double CalcularDesconto(double valorTotal)
    {
        double desconto = valorTotal * 0.30;
        Console.WriteLine($"  [VIP] Desconto de 30%: -R${desconto:F2}");
        return valorTotal - desconto;
    }
}