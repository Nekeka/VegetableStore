using VegetableStore.Models;

namespace VegetableStore.Data;

/// <summary>
/// Сховище в пам'яті. Чекати тут нічого (немає диска чи мережі),
/// тому методи не async: результат одразу загортаємо в готовий Task.
/// </summary>
public class InMemoryVegetableRepository : IVegetableRepository
{
    private int _nextId = 6;
    private readonly object _lock = new();

    private readonly List<VegetableModel> _vegetables = new()
    {
        new(1, "Cucumber", "Vegetable", 3.5m),
        new(2, "Carrot",   "Crop",      2.50m),
        new(3, "Potato",   "Vegetable", 1.50m),
        new(4, "Pumpkin",  "Vegetable", 8m),
        new(5, "Pea",      "Beans",     1m)
    };

    public Task<IReadOnlyList<VegetableModel>> GetAllAsync()
    {
        lock (_lock)
        {
            // <IReadOnlyList<...>> вказуємо явно, інакше вийде Task<List<...>>
            return Task.FromResult<IReadOnlyList<VegetableModel>>(_vegetables.ToList());
        }
    }

    public Task<VegetableModel?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(FindById(id));
        }
    }

    public Task<VegetableModel> AddAsync(string name, string type, decimal price)
    {
        lock (_lock)
        {
            var vegetable = new VegetableModel(_nextId++, name, type, price);
            _vegetables.Add(vegetable);
            return Task.FromResult(vegetable);
        }
    }

    public Task<bool> UpdateAsync(int id, string name, string type, decimal price)
    {
        lock (_lock)
        {
            var vegetable = FindById(id);
            if (vegetable is null)
                return Task.FromResult(false);

            vegetable.Name = name;
            vegetable.Type = type;
            vegetable.Price = price;
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_vegetables.RemoveAll(v => v.Id == id) > 0);
        }
    }

    // Синхронний помічник: викликається вже всередині lock
    private VegetableModel? FindById(int id)
    {
        return _vegetables.FirstOrDefault(v => v.Id == id);
    }
}
