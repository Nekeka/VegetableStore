using VegetableStore.Models;
namespace VegetableStore.Data;

public interface IVegetableRepository
{
    Task<IReadOnlyList<VegetableModel>> GetAllAsync();
    Task<VegetableModel?> GetByIdAsync(int id);
    Task<VegetableModel> AddAsync(string name, string type, decimal price);
    Task<bool> UpdateAsync(int id, string name, string type, decimal price);
    Task<bool> DeleteAsync(int id);
}