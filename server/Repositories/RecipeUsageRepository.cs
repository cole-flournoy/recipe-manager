using server.Interfaces;
using server.Models;

namespace server.Repositories;

public class RecipeUsageRepository : IRecipeUsageRepository
{
    // In-memory storage for now - replace with database later
    private static readonly List<RecipeUsage> _usages = new();
    private static int _nextId = 1;

    public Task<IEnumerable<RecipeUsage>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<RecipeUsage>>(_usages);
    }

    public Task<IEnumerable<RecipeUsage>> GetByRecipeIdAsync(int recipeId)
    {
        var usages = _usages.Where(u => u.RecipeId == recipeId).OrderByDescending(u => u.UsedAt);
        return Task.FromResult<IEnumerable<RecipeUsage>>(usages.ToList());
    }

    public Task<RecipeUsage?> GetByIdAsync(int id)
    {
        var usage = _usages.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(usage);
    }

    public Task<RecipeUsage> CreateAsync(RecipeUsage recipeUsage)
    {
        recipeUsage.Id = _nextId++;
        _usages.Add(recipeUsage);
        return Task.FromResult(recipeUsage);
    }

    public Task<RecipeUsage?> UpdateAsync(int id, RecipeUsage recipeUsage)
    {
        var existingUsage = _usages.FirstOrDefault(u => u.Id == id);
        if (existingUsage == null)
            return Task.FromResult<RecipeUsage?>(null);

        existingUsage.UsedAt = recipeUsage.UsedAt;
        existingUsage.Notes = recipeUsage.Notes;

        return Task.FromResult<RecipeUsage?>(existingUsage);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var usage = _usages.FirstOrDefault(u => u.Id == id);
        if (usage == null)
            return Task.FromResult(false);

        _usages.Remove(usage);
        return Task.FromResult(true);
    }
}
