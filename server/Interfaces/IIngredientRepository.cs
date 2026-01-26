using server.Models;

namespace server.Interfaces;

public interface IIngredientRepository
{
    Task<IEnumerable<Ingredient>> GetAllAsync();
    Task<Ingredient?> GetByIdAsync(int id);
    Task<Ingredient?> GetByNameAsync(string name);
    Task<Ingredient> CreateAsync(Ingredient ingredient);
    Task<Ingredient?> UpdateAsync(int id, Ingredient ingredient);
    Task<bool> DeleteAsync(int id);
}
