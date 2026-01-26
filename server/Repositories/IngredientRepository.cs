using server.Interfaces;
using server.Models;

namespace server.Repositories;

public class IngredientRepository : IIngredientRepository
{
    // In-memory storage for now - replace with database later
    private static readonly List<Ingredient> _ingredients = new();
    private static int _nextId = 1;

    public Task<IEnumerable<Ingredient>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Ingredient>>(_ingredients);
    }

    public Task<Ingredient?> GetByIdAsync(int id)
    {
        var ingredient = _ingredients.FirstOrDefault(i => i.Id == id);
        return Task.FromResult(ingredient);
    }

    public Task<Ingredient?> GetByNameAsync(string name)
    {
        var ingredient = _ingredients.FirstOrDefault(i => 
            i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(ingredient);
    }

    public Task<Ingredient> CreateAsync(Ingredient ingredient)
    {
        ingredient.Id = _nextId++;
        _ingredients.Add(ingredient);
        return Task.FromResult(ingredient);
    }

    public Task<Ingredient?> UpdateAsync(int id, Ingredient ingredient)
    {
        var existingIngredient = _ingredients.FirstOrDefault(i => i.Id == id);
        if (existingIngredient == null)
            return Task.FromResult<Ingredient?>(null);

        existingIngredient.Name = ingredient.Name;
        existingIngredient.Types = ingredient.Types;
        existingIngredient.GroceryStoreLimitations = ingredient.GroceryStoreLimitations;

        return Task.FromResult<Ingredient?>(existingIngredient);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var ingredient = _ingredients.FirstOrDefault(i => i.Id == id);
        if (ingredient == null)
            return Task.FromResult(false);

        _ingredients.Remove(ingredient);
        return Task.FromResult(true);
    }
}
