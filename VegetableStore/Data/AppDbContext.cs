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
        vegetable.Property(v => v.Name).IsRequired();
        
        // 

        vegetable.HasData(new VegetableModel(1, "Cucumber", "Vegetable", 3.5m));
    }
}