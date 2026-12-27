using Hub.Api; using Xunit;
public class OrderRulesTests{
 static CreateOrderRequest Valid()=>new("PED-1","loja","12345678901","Sudeste",new(){new("SKU1",2,50m,0.5m,10)});
 [Fact] public void SemItemRecusa(){var r=Valid() with {Items=new()};Assert.Equal("pedido sem item",OrderRules.Validate(r));}
 [Fact] public void DocumentoInvalidoRecusa(){var r=Valid() with {CustomerDocument="123"};Assert.Equal("documento inválido",OrderRules.Validate(r));}
 [Fact] public void EstoqueInsuficienteRecusa(){var r=Valid() with {Items=new(){new("SKU1",5,50m,1m,2)}};Assert.Equal("estoque insuficiente",OrderRules.Validate(r));}
 [Fact] public void FreteSudeste(){var (f,d)=OrderRules.Freight("Sudeste",1m);Assert.Equal(14.9m,f);Assert.Equal(2,d);}
 [Fact] public void RetryLimite(){var o=new Order{Status=OrderStatus.Failed,RetryCount=3};Assert.False(OrderRules.CanRetry(o));}
 [Fact] public void PedidoValido(){Assert.Null(OrderRules.Validate(Valid()));}
}
