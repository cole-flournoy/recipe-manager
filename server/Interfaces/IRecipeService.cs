using server.DTOs;

namespace server.Interfaces;

public interface IRecipeService
{
    Task<IEnumerable<RecipeDto>> GetAllRecipesAsync();
    Task<RecipeDto?> GetRecipeByIdAsync(int id);
    Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto createDto);
    Task<RecipeDto?> UpdateRecipeAsync(int id, UpdateRecipeDto updateDto);
    Task<bool> DeleteRecipeAsync(int id);
}
