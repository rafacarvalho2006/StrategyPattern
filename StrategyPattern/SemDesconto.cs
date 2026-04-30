namespace StrategyPattern;

public class SemDesconto : IDescontoStrategy
{
    public double CalcularDesconto(double valorTotal)
    {
        Console.WriteLine("  [Sem Desconto] Nenhum desconto aplicado.");
        return valorTotal;
    }
}