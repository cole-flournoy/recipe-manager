namespace server.Models;

public class RecipeUsage
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public DateTime UsedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
    
    // Navigation property
    public Recipe? Recipe { get; set; }
}
