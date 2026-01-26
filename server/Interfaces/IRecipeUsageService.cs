using server.DTOs;

namespace server.Interfaces;

public interface IRecipeUsageService
{
    Task<IEnumerable<RecipeUsageDto>> GetAllUsagesAsync();
    Task<IEnumerable<RecipeUsageDto>> GetUsagesByRecipeIdAsync(int recipeId);
    Task<RecipeUsageDto?> GetUsageByIdAsync(int id);
    Task<RecipeUsageDto> CreateUsageAsync(CreateRecipeUsageDto createDto);
    Task<RecipeUsageDto?> UpdateUsageAsync(int id, UpdateRecipeUsageDto updateDto);
    Task<bool> DeleteUsageAsync(int id);
}
