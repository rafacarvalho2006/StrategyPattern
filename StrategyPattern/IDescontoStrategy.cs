namespace StrategyPattern;

public interface IDescontoStrategy
{
    double CalcularDesconto(double valorTotal);
}