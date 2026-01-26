namespace server.DTOs;

public record RecipeDto(
    int Id,
    string Name,
    string? Description,
    List<RecipeIngredientDto> Ingredients,
    List<string> Instructions,
    int PrepTimeMinutes,
    int CookTimeMinutes,
    int Servings,
    int TotalTimeMinutes
);

public record CreateRecipeDto(
    string Name,
    string? Description,
    List<CreateRecipeIngredientDto> Ingredients,
    List<string> Instructions,
    int PrepTimeMinutes,
    int CookTimeMinutes,
    int Servings
);

public record UpdateRecipeDto(
    string? Name,
    string? Description,
    List<UpdateRecipeIngredientDto>? Ingredients,
    List<string>? Instructions,
    int? PrepTimeMinutes,
    int? CookTimeMinutes,
    int? Servings
);
