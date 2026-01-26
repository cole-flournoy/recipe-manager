namespace server.DTOs;

public record IngredientDto(
    int Id,
    string Name,
    List<string> Types,
    List<string>? GroceryStoreLimitations
);

public record CreateIngredientDto(
    string Name,
    List<string> Types,
    List<string>? GroceryStoreLimitations
);

public record UpdateIngredientDto(
    string? Name,
    List<string>? Types,
    List<string>? GroceryStoreLimitations
);
