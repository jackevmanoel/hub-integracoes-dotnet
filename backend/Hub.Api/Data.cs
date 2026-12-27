using Microsoft.EntityFrameworkCore;
namespace Hub.Api;
public class HubDb(DbContextOptions<HubDb> options):DbContext(options){
 public DbSet<Order> Orders=>Set<Order>();
 protected override void OnModelCreating(ModelBuilder b){
  b.Entity<Order>().HasIndex(o=>o.ExternalId).IsUnique();
  b.Entity<Order>().OwnsMany(o=>o.Items); b.Entity<Order>().OwnsMany(o=>o.Timeline);
  b.Entity<Order>().Property(o=>o.Total).HasPrecision(18,2); b.Entity<Order>().Property(o=>o.Freight).HasPrecision(18,2);
 }
}
