using Hub.Api; using Microsoft.EntityFrameworkCore;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
var cs=builder.Configuration.GetConnectionString("Default");
if(string.IsNullOrWhiteSpace(cs)) builder.Services.AddDbContext<HubDb>(o=>o.UseInMemoryDatabase("hub"));
else builder.Services.AddDbContext<HubDb>(o=>o.UseNpgsql(cs));
var app=builder.Build(); app.UseSwagger(); app.UseSwaggerUI();
using(var scope=app.Services.CreateScope()){ scope.ServiceProvider.GetRequiredService<HubDb>().Database.EnsureCreated(); }
app.MapGet("/api/health",() => Results.Ok(new{status="ok",fictional=true}));
app.MapGet("/api/integrations/status",async(HubDb db)=>Results.Ok(new{erp="simulated",carrier="simulated",orders=await db.Orders.CountAsync(),failed=await db.Orders.CountAsync(o=>o.Status==OrderStatus.Failed)}));
app.MapGet("/api/orders",async(HubDb db)=>await db.Orders.OrderByDescending(o=>o.ExternalId).ToListAsync());
app.MapGet("/api/orders/{id:guid}",async(Guid id,HubDb db)=>await db.Orders.FindAsync(id) is Order o?Results.Ok(o):Results.NotFound());
app.MapPost("/api/orders",async(CreateOrderRequest r,HubDb db)=>{
 var error=OrderRules.Validate(r); if(error is not null) return Results.BadRequest(new{error});
 var existing=await db.Orders.FirstOrDefaultAsync(o=>o.ExternalId==r.ExternalId);
 if(existing is not null) return Results.Ok(existing);
 var weight=r.Items.Sum(i=>i.WeightKg*i.Quantity); var (freight,days)=OrderRules.Freight(r.Region,weight);
 var order=new Order{ExternalId=r.ExternalId,Channel=r.Channel,CustomerDocument=r.CustomerDocument,Region=r.Region,Freight=freight,DeliveryDays=days,Total=r.Items.Sum(i=>i.Quantity*i.UnitPrice)+freight,Items=r.Items.Select(i=>new OrderItem{Sku=i.Sku,Quantity=i.Quantity,UnitPrice=i.UnitPrice,WeightKg=i.WeightKg}).ToList()};
 order.Timeline.Add(new(){Step="Recebido",Detail="Pedido fictício recebido"});
 order.Timeline.Add(new(){Step="Validado",Detail="Documento, itens e estoque validados"});
 order.Timeline.Add(new(){Step="Estoque reservado",Detail="Reserva simulada"});
 if(r.SimulateErpFailure){order.Status=OrderStatus.Failed;order.Timeline.Add(new(){Step="Erro ERP",Detail="Falha simulada, retry disponível"});}
 else{order.Status=OrderStatus.LabelCreated;order.Timeline.Add(new(){Step="Enviado ao ERP",Detail="Integração simulada"});order.Timeline.Add(new(){Step="Etiqueta gerada",Detail="Transportadora simulada"});}
 db.Orders.Add(order); await db.SaveChangesAsync(); return Results.Created($"/api/orders/{order.Id}",order);
});
app.MapPost("/api/orders/{id:guid}/retry",async(Guid id,HubDb db)=>{
 var o=await db.Orders.FindAsync(id); if(o is null)return Results.NotFound();
 if(!OrderRules.CanRetry(o))return Results.BadRequest(new{error="retry não disponível ou limite atingido"});
 o.RetryCount++; o.Status=OrderStatus.LabelCreated; o.Timeline.Add(new(){Step="Retry",Detail=$"Tentativa {o.RetryCount} concluída"}); await db.SaveChangesAsync(); return Results.Ok(o);
});
app.MapPost("/api/webhooks/erp",async(WebhookPayload p,HubDb db)=>await ApplyWebhook(p,db,"Webhook ERP"));
app.MapPost("/api/webhooks/carrier",async(WebhookPayload p,HubDb db)=>await ApplyWebhook(p,db,"Webhook transportadora"));
app.Run();
static async Task<IResult> ApplyWebhook(WebhookPayload p,HubDb db,string step){
 var o=await db.Orders.FirstOrDefaultAsync(x=>x.ExternalId==p.ExternalId); if(o is null)return Results.NotFound();
 o.Timeline.Add(new(){Step=step,Detail=p.Detail}); await db.SaveChangesAsync(); return Results.Ok(o);
}
public record WebhookPayload(string ExternalId,string Detail);
public partial class Program {}
