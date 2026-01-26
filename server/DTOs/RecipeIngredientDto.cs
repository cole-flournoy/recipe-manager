namespace server.DTOs;

public record RecipeIngredientDto(
    int IngredientId,
    string IngredientName,
    List<string> Types,
    List<string>? GroceryStoreLimitations,
    string Quantity
);

public record CreateRecipeIngredientDto(
    string IngredientName,
    List<string> Types,
    List<string>? GroceryStoreLimitations,
    string Quantity
);

public record UpdateRecipeIngredientDto(
    int? IngredientId,
    string? IngredientName,
    List<string>? Types,
    List<string>? GroceryStoreLimitations,
    string? Quantity
);
