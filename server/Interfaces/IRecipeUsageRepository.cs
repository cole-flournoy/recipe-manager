using server.Models;

namespace server.Interfaces;

public interface IRecipeUsageRepository
{
    Task<IEnumerable<RecipeUsage>> GetAllAsync();
    Task<IEnumerable<RecipeUsage>> GetByRecipeIdAsync(int recipeId);
    Task<RecipeUsage?> GetByIdAsync(int id);
    Task<RecipeUsage> CreateAsync(RecipeUsage recipeUsage);
    Task<RecipeUsage?> UpdateAsync(int id, RecipeUsage recipeUsage);
    Task<bool> DeleteAsync(int id);
}
