namespace StrategyPattern;

public class Carrinho
{
    private IDescontoStrategy _strategy;
    public double ValorTotal { get; set; }

    public Carrinho(double valorTotal)
    {
        ValorTotal = valorTotal;
        _strategy = new SemDesconto();
    }

    public void DefinirEstrategia(IDescontoStrategy strategy)
    {
        _strategy = strategy;
        Console.WriteLine($"[Carrinho] Estratégia alterada para: {strategy.GetType().Name}");
    }

    public void FinalizarCompra()
    {
        Console.WriteLine($"\n[Carrinho] Valor original: R${ValorTotal:F2}");
        double valorFinal = _strategy.CalcularDesconto(ValorTotal);
        Console.WriteLine($"  Valor final: R${valorFinal:F2}");
    }
}