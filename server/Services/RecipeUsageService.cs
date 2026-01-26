using server.DTOs;
using server.Interfaces;
using server.Models;

namespace server.Services;

public class RecipeUsageService : IRecipeUsageService
{
    private readonly IRecipeUsageRepository _repository;

    public RecipeUsageService(IRecipeUsageRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RecipeUsageDto>> GetAllUsagesAsync()
    {
        var usages = await _repository.GetAllAsync();
        return usages.Select(MapToDto);
    }

    public async Task<IEnumerable<RecipeUsageDto>> GetUsagesByRecipeIdAsync(int recipeId)
    {
        var usages = await _repository.GetByRecipeIdAsync(recipeId);
        return usages.Select(MapToDto);
    }

    public async Task<RecipeUsageDto?> GetUsageByIdAsync(int id)
    {
        var usage = await _repository.GetByIdAsync(id);
        return usage != null ? MapToDto(usage) : null;
    }

    public async Task<RecipeUsageDto> CreateUsageAsync(CreateRecipeUsageDto createDto)
    {
        var usage = new RecipeUsage
        {
            RecipeId = createDto.RecipeId,
            UsedAt = createDto.UsedAt ?? DateTime.UtcNow,
            Notes = createDto.Notes
        };

        var createdUsage = await _repository.CreateAsync(usage);
        return MapToDto(createdUsage);
    }

    public async Task<RecipeUsageDto?> UpdateUsageAsync(int id, UpdateRecipeUsageDto updateDto)
    {
        var existingUsage = await _repository.GetByIdAsync(id);
        if (existingUsage == null)
            return null;

        var usage = new RecipeUsage
        {
            RecipeId = existingUsage.RecipeId,
            UsedAt = updateDto.UsedAt ?? existingUsage.UsedAt,
            Notes = updateDto.Notes ?? existingUsage.Notes
        };

        var updatedUsage = await _repository.UpdateAsync(id, usage);
        return updatedUsage != null ? MapToDto(updatedUsage) : null;
    }

    public async Task<bool> DeleteUsageAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static RecipeUsageDto MapToDto(RecipeUsage usage)
    {
        return new RecipeUsageDto(
            usage.Id,
            usage.RecipeId,
            usage.UsedAt,
            usage.Notes
        );
    }
}
