using Microsoft.AspNetCore.Mvc;
using server.DTOs;
using server.Interfaces;

namespace server.Controllers;

[ApiController]
[Route("api/recipes/{recipeId}/[controller]")]
public class UsagesController : ControllerBase
{
    private readonly IRecipeUsageService _usageService;

    public UsagesController(IRecipeUsageService usageService)
    {
        _usageService = usageService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RecipeUsageDto>>> GetUsagesForRecipe(int recipeId)
    {
        var usages = await _usageService.GetUsagesByRecipeIdAsync(recipeId);
        return Ok(usages);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RecipeUsageDto>> GetUsage(int recipeId, int id)
    {
        var usage = await _usageService.GetUsageByIdAsync(id);
        if (usage == null || usage.RecipeId != recipeId)
            return NotFound();

        return Ok(usage);
    }

    [HttpPost]
    public async Task<ActionResult<RecipeUsageDto>> CreateUsage(int recipeId, CreateRecipeUsageDto createDto)
    {
        // Ensure the RecipeId in the DTO matches the route parameter
        if (createDto.RecipeId != recipeId)
            return BadRequest("RecipeId in body must match route parameter");

        var usage = await _usageService.CreateUsageAsync(createDto);
        return CreatedAtAction(nameof(GetUsage), new { recipeId, id = usage.Id }, usage);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RecipeUsageDto>> UpdateUsage(int recipeId, int id, UpdateRecipeUsageDto updateDto)
    {
        var usage = await _usageService.UpdateUsageAsync(id, updateDto);
        if (usage == null || usage.RecipeId != recipeId)
            return NotFound();

        return Ok(usage);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUsage(int recipeId, int id)
    {
        var usage = await _usageService.GetUsageByIdAsync(id);
        if (usage == null || usage.RecipeId != recipeId)
            return NotFound();

        var result = await _usageService.DeleteUsageAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
