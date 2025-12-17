using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShipShopCore.Entities;

namespace ShipShopPersistence.DataContext;

public class DataContext: DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) {}
    
    //DbSet is used to map between models and tables
    public DbSet<Shipment> Shipments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("ShipShop");
        
        modelBuilder.Entity<Shipment>()
            .ToTable("Shipments", schema:"ShipShop")
            .HasKey(s => s.ShipmentId);;
    }
}