using server.DTOs;
using server.Models;

namespace server.Interfaces;

public interface IIngredientService
{
    Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync();
    Task<IngredientDto?> GetIngredientByIdAsync(int id);
    Task<IngredientDto?> GetIngredientByNameAsync(string name);
    Task<IngredientDto> CreateIngredientAsync(CreateIngredientDto createDto);
    Task<IngredientDto?> UpdateIngredientAsync(int id, UpdateIngredientDto updateDto);
    Task<bool> DeleteIngredientAsync(int id);
    Task<Ingredient?> GetOrCreateIngredientAsync(string name, List<string> types, List<string>? groceryStoreLimitations);
}
