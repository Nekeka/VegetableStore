using VegetableStore.Models;
namespace VegetableStore.Data;

public interface IVegetableRepository
{
    IReadOnlyList<VegetableModel> GetAll();
    VegetableModel? GetById(int id);
    VegetableModel Add(string name, string type, decimal price);
    bool Update(int id, string name, string type, decimal price);
    bool Delete(int id);
}