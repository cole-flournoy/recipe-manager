namespace server.DTOs;

public record RecipeUsageDto(
    int Id,
    int RecipeId,
    DateTime UsedAt,
    string? Notes
);

public record CreateRecipeUsageDto(
    int RecipeId,
    DateTime? UsedAt,
    string? Notes
);

public record UpdateRecipeUsageDto(
    DateTime? UsedAt,
    string? Notes
);
