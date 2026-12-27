namespace Hub.Api;
public enum OrderStatus { Received, Validated, StockReserved, SentToErp, LabelCreated, Failed }
public class OrderItem { public int Id{get;set;} public string Sku{get;set;}=""; public int Quantity{get;set;} public decimal UnitPrice{get;set;} public decimal WeightKg{get;set;} }
public class TimelineEvent { public int Id{get;set;} public string Step{get;set;}=""; public string Detail{get;set;}=""; public DateTimeOffset At{get;set;}=DateTimeOffset.UtcNow; }
public class Order {
 public Guid Id{get;set;}=Guid.NewGuid(); public string ExternalId{get;set;}=""; public string Channel{get;set;}="";
 public string CustomerDocument{get;set;}=""; public string Region{get;set;}=""; public OrderStatus Status{get;set;}
 public decimal Total{get;set;} public decimal Freight{get;set;} public int DeliveryDays{get;set;} public int RetryCount{get;set;}
 public List<OrderItem> Items{get;set;}=new(); public List<TimelineEvent> Timeline{get;set;}=new();
}
public record CreateOrderItem(string Sku,int Quantity,decimal UnitPrice,decimal WeightKg,int Stock);
public record CreateOrderRequest(string ExternalId,string Channel,string CustomerDocument,string Region,List<CreateOrderItem> Items,bool SimulateErpFailure=false);
public static class OrderRules {
 public static string? Validate(CreateOrderRequest r){
  if(string.IsNullOrWhiteSpace(r.ExternalId)) return "externalId obrigatório";
  if(r.Items is null || r.Items.Count==0) return "pedido sem item";
  var doc=new string(r.CustomerDocument.Where(char.IsDigit).ToArray());
  if(doc.Length!=11 && doc.Length!=14) return "documento inválido";
  if(r.Items.Any(i=>i.Quantity<=0)) return "quantidade inválida";
  if(r.Items.Any(i=>i.Quantity>i.Stock)) return "estoque insuficiente";
  return null;
 }
 public static (decimal freight,int days) Freight(string region,decimal weight){
  var baseFreight=region.ToUpperInvariant() switch {"SUDESTE"=>14.9m,"SUL"=>19.9m,"CENTRO-OESTE"=>24.9m,"NORDESTE"=>34.9m,"NORTE"=>44.9m,_=>29.9m};
  var days=region.ToUpperInvariant() switch {"SUDESTE"=>2,"SUL"=>3,"CENTRO-OESTE"=>4,"NORDESTE"=>6,"NORTE"=>8,_=>5};
  return (baseFreight+Math.Max(0,weight-1)*3.5m,days);
 }
 public static bool CanRetry(Order o)=>o.Status==OrderStatus.Failed && o.RetryCount<3;
}
