using server.DTOs;
using server.Interfaces;
using server.Models;

namespace server.Services;

public class IngredientService : IIngredientService
{
    private readonly IIngredientRepository _repository;

    public IngredientService(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync()
    {
        var ingredients = await _repository.GetAllAsync();
        return ingredients.Select(MapToDto);
    }

    public async Task<IngredientDto?> GetIngredientByIdAsync(int id)
    {
        var ingredient = await _repository.GetByIdAsync(id);
        return ingredient != null ? MapToDto(ingredient) : null;
    }

    public async Task<IngredientDto?> GetIngredientByNameAsync(string name)
    {
        var ingredient = await _repository.GetByNameAsync(name);
        return ingredient != null ? MapToDto(ingredient) : null;
    }

    public async Task<IngredientDto> CreateIngredientAsync(CreateIngredientDto createDto)
    {
        var ingredient = new Ingredient
        {
            Name = createDto.Name,
            Types = createDto.Types,
            GroceryStoreLimitations = createDto.GroceryStoreLimitations
        };

        var createdIngredient = await _repository.CreateAsync(ingredient);
        return MapToDto(createdIngredient);
    }

    public async Task<IngredientDto?> UpdateIngredientAsync(int id, UpdateIngredientDto updateDto)
    {
        var existingIngredient = await _repository.GetByIdAsync(id);
        if (existingIngredient == null)
            return null;

        var ingredient = new Ingredient
        {
            Name = updateDto.Name ?? existingIngredient.Name,
            Types = updateDto.Types ?? existingIngredient.Types,
            GroceryStoreLimitations = updateDto.GroceryStoreLimitations ?? existingIngredient.GroceryStoreLimitations
        };

        var updatedIngredient = await _repository.UpdateAsync(id, ingredient);
        return updatedIngredient != null ? MapToDto(updatedIngredient) : null;
    }

    public async Task<bool> DeleteIngredientAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<Ingredient?> GetOrCreateIngredientAsync(string name, List<string> types, List<string>? groceryStores)
    {
        // Check if ingredient already exists
        var existing = await _repository.GetByNameAsync(name);
        if (existing != null)
            return existing;

        // Create new ingredient
        var ingredient = new Ingredient
        {
            Name = name,
            Types = types,
            GroceryStoreLimitations = groceryStores
        };

        return await _repository.CreateAsync(ingredient);
    }

    private static IngredientDto MapToDto(Ingredient ingredient)
    {
        return new IngredientDto(
            ingredient.Id,
            ingredient.Name,
            ingredient.Types,
            ingredient.GroceryStoreLimitations
        );
    }
}
