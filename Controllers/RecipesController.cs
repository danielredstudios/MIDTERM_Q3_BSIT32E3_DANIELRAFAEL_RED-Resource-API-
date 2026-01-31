using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceApi.Data;
using ResourceApi.Models;

namespace ResourceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecipesController(ResourceDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var entities = await context.Recipes.Include(r => r.Ingredients).ToListAsync();
        var responses = entities.Select(e => new RecipeListResponse(e.Id, e.Title, e.Instruction, e.Ingredients.Select(i => new IngredientDto(i.Description, i.Quantity, i.UnitOfMeasure)).ToList()));
        return Ok(responses);
    }
}
