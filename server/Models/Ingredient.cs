namespace server.Models;

public class Ingredient
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<string> Types { get; set; } = new(); // vegetable, fruit, grain, protein
    
    // Use only if item can only be purchased at specific store(s)
    public List<string>? GroceryStoreLimitations { get; set; }
}
