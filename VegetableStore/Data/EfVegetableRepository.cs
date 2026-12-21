using Microsoft.EntityFrameworkCore;
using VegetableStore.Models;

namespace VegetableStore.Data;

/// <summary>
/// Сховище овочів у базі SQLite через Entity Framework Core.
/// Живе один HTTP-запит (Scoped), як і AppDbContext, який воно отримує через DI.
/// </summary>
public class EfVegetableRepository : IVegetableRepository
{
    private readonly AppDbContext _db;

    public EfVegetableRepository(AppDbContext db)
    {
        _db = db;
    }


    
    public async Task<IReadOnlyList<VegetableModel>> GetAllAsync()
    {
        return await _db.Vegetables.ToListAsync();
    }

    public async Task<VegetableModel?> GetByIdAsync(int id)
    {
        // FindAsync шукає за первинним ключем
        return await _db.Vegetables.FindAsync(id);
    }

    public async Task<VegetableModel> AddAsync(string name, string type, decimal price)
    {
        // Id = 0 означає "ще не збережено": справжній Id видасть база
        var vegetable = new VegetableModel(0, name, type, price);
        _db.Vegetables.Add(vegetable);      // Add, а не AddAsync: тут немає звернення до бази
        await _db.SaveChangesAsync();       // а тут є: INSERT
        return vegetable;   // після SaveChanges тут уже справжній Id
    }

    public async Task<bool> UpdateAsync(int id, string name, string type, decimal price)
    {
        var vegetable = await _db.Vegetables.FindAsync(id);
        if (vegetable is null)
            return false;

        // EF Core сам помітить, які властивості змінились, і згенерує UPDATE
        vegetable.Name = name;
        vegetable.Type = type;
        vegetable.Price = price;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vegetable = await _db.Vegetables.FindAsync(id);
        if (vegetable is null)
            return false;

        _db.Vegetables.Remove(vegetable);
        await _db.SaveChangesAsync();
        return true;
    }
}