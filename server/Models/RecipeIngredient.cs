namespace server.Models;

public class RecipeIngredient
{
    public int RecipeId { get; set; }
    public int IngredientId { get; set; }
    public required string Quantity { get; set; }
    
    // Navigation properties
    public Recipe? Recipe { get; set; }
    public Ingredient? Ingredient { get; set; }
}
