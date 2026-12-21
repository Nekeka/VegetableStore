using Microsoft.EntityFrameworkCore;
using VegetableStore.Models;
using VegetableStore.Validation;
namespace VegetableStore.Data;

public class AppDbContext  : DbContext
{


    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    } 
    
    public DbSet<VegetableModel> Vegetables => Set<VegetableModel>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var vegetable = modelBuilder.Entity<VegetableModel>();

        // валідацію даних
        vegetable.Property(v => v.Name)
            .IsRequired()
            .HasMaxLength(VegetableValidator.MaxNameLength);

        vegetable.Property(v => v.Type)
            .IsRequired()
            .HasMaxLength(VegetableValidator.MaxTypeLength);

        vegetable.HasData(
            new VegetableModel(1, "Cucumber", "Vegetable", 3.5m),
            new VegetableModel(2, "Carrot",   "Crop",      2.50m),
            new VegetableModel(3, "Potato",   "Vegetable", 1.50m),
            new VegetableModel(4, "Pumpkin",  "Vegetable", 8m),
            new VegetableModel(5, "Pea",      "Beans",     1m));
    }
}