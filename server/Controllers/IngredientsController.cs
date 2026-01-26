using Microsoft.AspNetCore.Mvc;
using server.DTOs;
using server.Interfaces;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngredientsController : ControllerBase
{
    private readonly IIngredientService _ingredientService;

    public IngredientsController(IIngredientService ingredientService)
    {
        _ingredientService = ingredientService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IngredientDto>>> GetAllIngredients()
    {
        var ingredients = await _ingredientService.GetAllIngredientsAsync();
        return Ok(ingredients);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IngredientDto>> GetIngredient(int id)
    {
        var ingredient = await _ingredientService.GetIngredientByIdAsync(id);
        if (ingredient == null)
            return NotFound();

        return Ok(ingredient);
    }

    [HttpGet("by-name/{name}")]
    public async Task<ActionResult<IngredientDto>> GetIngredientByName(string name)
    {
        var ingredient = await _ingredientService.GetIngredientByNameAsync(name);
        if (ingredient == null)
            return NotFound();

        return Ok(ingredient);
    }

    [HttpPost]
    public async Task<ActionResult<IngredientDto>> CreateIngredient(CreateIngredientDto createDto)
    {
        var ingredient = await _ingredientService.CreateIngredientAsync(createDto);
        return CreatedAtAction(nameof(GetIngredient), new { id = ingredient.Id }, ingredient);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<IngredientDto>> UpdateIngredient(int id, UpdateIngredientDto updateDto)
    {
        var ingredient = await _ingredientService.UpdateIngredientAsync(id, updateDto);
        if (ingredient == null)
            return NotFound();

        return Ok(ingredient);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteIngredient(int id)
    {
        var result = await _ingredientService.DeleteIngredientAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
