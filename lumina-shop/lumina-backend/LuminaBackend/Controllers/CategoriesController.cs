using LuminaBackend.Models.DTOs;
using LuminaBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LuminaBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    /// <summary>
    /// Get all categories with product counts
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoryListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoryListDto>>> GetCategories()
    {
        var categories = await categoryService.GetCategoriesAsync();
        return Ok(categories);
    }

    /// <summary>
    /// Get a single category by ID
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> GetCategory(int id)
    {
        var category = await categoryService.GetCategoryByIdAsync(id);
        
        if (category == null)
        {
            return NotFound(new { message = $"Category with ID {id} not found" });
        }

        return Ok(category);
    }
}
