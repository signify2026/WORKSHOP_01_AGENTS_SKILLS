using LuminaBackend.Models.DTOs;
using LuminaBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LuminaBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController(IProductService productService) : ControllerBase
{
    /// <summary>
    /// Get paginated list of products with optional filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<ProductListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResult<ProductListDto>>> GetProducts(
        [FromQuery] string? search = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] int? minBrightness = null,
        [FromQuery] int? maxBrightness = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var filter = new ProductFilterDto(
            search,
            categoryId,
            minPrice,
            maxPrice,
            minBrightness,
            maxBrightness,
            page,
            pageSize
        );

        var result = await productService.GetProductsAsync(filter);
        return Ok(result);
    }

    /// <summary>
    /// Get a single product by ID
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await productService.GetProductByIdAsync(id);
        
        if (product == null)
        {
            return NotFound(new { message = $"Product with ID {id} not found" });
        }

        return Ok(product);
    }

    /// <summary>
    /// Search products by name or description
    /// </summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<ProductListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductListDto>>> SearchProducts([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return Ok(Array.Empty<ProductListDto>());
        }

        var results = await productService.SearchProductsAsync(q);
        return Ok(results);
    }
}
