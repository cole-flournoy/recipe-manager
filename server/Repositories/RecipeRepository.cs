using server.Interfaces;
using server.Models;

namespace server.Repositories;

public class RecipeRepository : IRecipeRepository
{
    // In-memory storage for now - replace with database later
    private static readonly List<Recipe> _recipes = new();
    private static int _nextRecipeId = 1;

    public Task<IEnumerable<Recipe>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Recipe>>(_recipes);
    }

    public Task<Recipe?> GetByIdAsync(int id)
    {
        var recipe = _recipes.FirstOrDefault(r => r.Id == id);
        return Task.FromResult(recipe);
    }

    public Task<Recipe> CreateAsync(Recipe recipe)
    {
        recipe.Id = _nextRecipeId++;
        recipe.CreatedAt = DateTime.UtcNow;
        
        // Set RecipeId for all RecipeIngredients
        foreach (var recipeIngredient in recipe.RecipeIngredients)
        {
            recipeIngredient.RecipeId = recipe.Id;
        }
        
        _recipes.Add(recipe);
        return Task.FromResult(recipe);
    }

    public Task<Recipe?> UpdateAsync(int id, Recipe recipe)
    {
        var existingRecipe = _recipes.FirstOrDefault(r => r.Id == id);
        if (existingRecipe == null)
            return Task.FromResult<Recipe?>(null);

        existingRecipe.Name = recipe.Name;
        existingRecipe.Description = recipe.Description;
        
        // Update RecipeIngredients
        foreach (var recipeIngredient in recipe.RecipeIngredients)
        {
            recipeIngredient.RecipeId = id;
        }
        existingRecipe.RecipeIngredients = recipe.RecipeIngredients;
        
        existingRecipe.Instructions = recipe.Instructions;
        existingRecipe.PrepTimeMinutes = recipe.PrepTimeMinutes;
        existingRecipe.CookTimeMinutes = recipe.CookTimeMinutes;
        existingRecipe.Servings = recipe.Servings;
        existingRecipe.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult<Recipe?>(existingRecipe);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var recipe = _recipes.FirstOrDefault(r => r.Id == id);
        if (recipe == null)
            return Task.FromResult(false);

        _recipes.Remove(recipe);
        return Task.FromResult(true);
    }
}
