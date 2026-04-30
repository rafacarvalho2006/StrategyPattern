using StrategyPattern;

var carrinho = new Carrinho(200.00);

carrinho.FinalizarCompra();

carrinho.DefinirEstrategia(new DescontoVIP());
carrinho.FinalizarCompra();

carrinho.DefinirEstrategia(new DescontoPromocao());
carrinho.FinalizarCompra();