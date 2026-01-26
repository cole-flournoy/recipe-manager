using server.DTOs;
using server.Interfaces;
using server.Models;

namespace server.Services;

public class RecipeService : IRecipeService
{
    private readonly IRecipeRepository _repository;

    public RecipeService(IRecipeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RecipeDto>> GetAllRecipesAsync()
    {
        var recipes = await _repository.GetAllAsync();
        return recipes.Select(MapToDto);
    }

    public async Task<RecipeDto?> GetRecipeByIdAsync(int id)
    {
        var recipe = await _repository.GetByIdAsync(id);
        return recipe != null ? MapToDto(recipe) : null;
    }

    public async Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto createDto)
    {
        var recipe = new Recipe
        {
            Name = createDto.Name,
            Description = createDto.Description,
            Ingredients = createDto.Ingredients,
            Instructions = createDto.Instructions,
            PrepTimeMinutes = createDto.PrepTimeMinutes,
            CookTimeMinutes = createDto.CookTimeMinutes,
            Servings = createDto.Servings
        };

        var createdRecipe = await _repository.CreateAsync(recipe);
        return MapToDto(createdRecipe);
    }

    public async Task<RecipeDto?> UpdateRecipeAsync(int id, UpdateRecipeDto updateDto)
    {
        var existingRecipe = await _repository.GetByIdAsync(id);
        if (existingRecipe == null)
            return null;

        var recipe = new Recipe
        {
            Name = updateDto.Name ?? existingRecipe.Name,
            Description = updateDto.Description ?? existingRecipe.Description,
            Ingredients = updateDto.Ingredients ?? existingRecipe.Ingredients,
            Instructions = updateDto.Instructions ?? existingRecipe.Instructions,
            PrepTimeMinutes = updateDto.PrepTimeMinutes ?? existingRecipe.PrepTimeMinutes,
            CookTimeMinutes = updateDto.CookTimeMinutes ?? existingRecipe.CookTimeMinutes,
            Servings = updateDto.Servings ?? existingRecipe.Servings
        };

        var updatedRecipe = await _repository.UpdateAsync(id, recipe);
        return updatedRecipe != null ? MapToDto(updatedRecipe) : null;
    }

    public async Task<bool> DeleteRecipeAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static RecipeDto MapToDto(Recipe recipe)
    {
        return new RecipeDto(
            recipe.Id,
            recipe.Name,
            recipe.Description,
            recipe.Ingredients,
            recipe.Instructions,
            recipe.PrepTimeMinutes,
            recipe.CookTimeMinutes,
            recipe.Servings,
            recipe.PrepTimeMinutes + recipe.CookTimeMinutes
        );
    }
}
