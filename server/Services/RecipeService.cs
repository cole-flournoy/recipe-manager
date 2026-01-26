using server.DTOs;
using server.Interfaces;
using server.Models;

namespace server.Services;

public class RecipeService : IRecipeService
{
    private readonly IRecipeRepository _repository;
    private readonly IIngredientService _ingredientService;
    private readonly IRecipeUsageService _usageService;

    public RecipeService(IRecipeRepository repository, IIngredientService ingredientService, IRecipeUsageService usageService)
    {
        _repository = repository;
        _ingredientService = ingredientService;
        _usageService = usageService;
    }

    public async Task<IEnumerable<RecipeDto>> GetAllRecipesAsync()
    {
        var recipes = await _repository.GetAllAsync();
        var recipeDtos = new List<RecipeDto>();
        
        foreach (var recipe in recipes)
        {
            var usages = await _usageService.GetUsagesByRecipeIdAsync(recipe.Id);
            recipeDtos.Add(MapToDto(recipe, usages));
        }
        
        return recipeDtos;
    }

    public async Task<RecipeDto?> GetRecipeByIdAsync(int id)
    {
        var recipe = await _repository.GetByIdAsync(id);
        if (recipe == null)
            return null;
        
        var usages = await _usageService.GetUsagesByRecipeIdAsync(id);
        return MapToDto(recipe, usages);
    }

    public async Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto createDto)
    {
        // Get or create ingredients
        var recipeIngredients = new List<RecipeIngredient>();
        foreach (var ingredientDto in createDto.Ingredients)
        {
            var ingredient = await _ingredientService.GetOrCreateIngredientAsync(
                ingredientDto.IngredientName,
                ingredientDto.Types,
                ingredientDto.GroceryStoreLimitations
            );

            if (ingredient != null)
            {
                recipeIngredients.Add(new RecipeIngredient
                {
                    IngredientId = ingredient.Id,
                    Ingredient = ingredient,
                    Quantity = ingredientDto.Quantity
                });
            }
        }

        var recipe = new Recipe
        {
            Name = createDto.Name,
            Description = createDto.Description,
            RecipeIngredients = recipeIngredients,
            Instructions = createDto.Instructions,
            PrepTimeMinutes = createDto.PrepTimeMinutes,
            CookTimeMinutes = createDto.CookTimeMinutes,
            Servings = createDto.Servings
        };

        var createdRecipe = await _repository.CreateAsync(recipe);
        return MapToDto(createdRecipe, new List<RecipeUsageDto>());
    }

    public async Task<RecipeDto?> UpdateRecipeAsync(int id, UpdateRecipeDto updateDto)
    {
        var existingRecipe = await _repository.GetByIdAsync(id);
        if (existingRecipe == null)
            return null;

        // Handle ingredient updates
        List<RecipeIngredient>? recipeIngredients = null;
        if (updateDto.Ingredients != null)
        {
            recipeIngredients = new List<RecipeIngredient>();
            foreach (var ingredientDto in updateDto.Ingredients)
            {
                // If IngredientId is provided, use existing ingredient, otherwise create/find by name
                Ingredient? ingredient;
                if (ingredientDto.IngredientId.HasValue)
                {
                    var ingredientDtoResult = await _ingredientService.GetIngredientByIdAsync(ingredientDto.IngredientId.Value);
                    ingredient = ingredientDtoResult != null ? new Ingredient 
                    { 
                        Id = ingredientDtoResult.Id, 
                        Name = ingredientDtoResult.Name,
                        Types = ingredientDtoResult.Types,
                        GroceryStoreLimitations = ingredientDtoResult.GroceryStoreLimitations
                    } : null;
                }
                else if (!string.IsNullOrEmpty(ingredientDto.IngredientName))
                {
                    ingredient = await _ingredientService.GetOrCreateIngredientAsync(
                        ingredientDto.IngredientName,
                        ingredientDto.Types ?? new List<string>(),
                        ingredientDto.GroceryStoreLimitations
                    );
                }
                else
                {
                    continue;
                }

                if (ingredient != null)
                {
                    recipeIngredients.Add(new RecipeIngredient
                    {
                        IngredientId = ingredient.Id,
                        Ingredient = ingredient,
                        Quantity = ingredientDto.Quantity ?? string.Empty
                    });
                }
            }
        }

        var recipe = new Recipe
        {
            Name = updateDto.Name ?? existingRecipe.Name,
            Description = updateDto.Description ?? existingRecipe.Description,
            RecipeIngredients = recipeIngredients ?? existingRecipe.RecipeIngredients,
            Instructions = updateDto.Instructions ?? existingRecipe.Instructions,
            PrepTimeMinutes = updateDto.PrepTimeMinutes ?? existingRecipe.PrepTimeMinutes,
            CookTimeMinutes = updateDto.CookTimeMinutes ?? existingRecipe.CookTimeMinutes,
            Servings = updateDto.Servings ?? existingRecipe.Servings
        };

        var updatedRecipe = await _repository.UpdateAsync(id, recipe);
        if (updatedRecipe == null)
            return null;
        
        var usages = await _usageService.GetUsagesByRecipeIdAsync(id);
        return MapToDto(updatedRecipe, usages);
    }

    public async Task<bool> DeleteRecipeAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static RecipeDto MapToDto(Recipe recipe, IEnumerable<RecipeUsageDto> usages)
    {
        return new RecipeDto(
            recipe.Id,
            recipe.Name,
            recipe.Description,
            recipe.RecipeIngredients.Select(ri => new RecipeIngredientDto(
                ri.IngredientId,
                ri.Ingredient?.Name ?? string.Empty,
                ri.Ingredient?.Types ?? new List<string>(),
                ri.Ingredient?.GroceryStoreLimitations,
                ri.Quantity
            )).ToList(),
            recipe.Instructions,
            recipe.PrepTimeMinutes,
            recipe.CookTimeMinutes,
            recipe.Servings,
            recipe.PrepTimeMinutes + recipe.CookTimeMinutes,
            usages.ToList()
        );
    }
}
