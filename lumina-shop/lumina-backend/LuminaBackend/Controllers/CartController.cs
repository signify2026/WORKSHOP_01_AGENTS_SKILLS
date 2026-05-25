using LuminaBackend.Models.DTOs;
using LuminaBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LuminaBackend.Controllers;

[ApiController]
[Route("api/cart")]
[Produces("application/json")]
public class CartController(ICartService cartService) : ControllerBase
{
    /// <summary>
    /// Get cart by ID. Creates empty cart if not found.
    /// </summary>
    [HttpGet("{cartId}")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CartDto>> GetCart(string cartId)
    {
        var cart = await cartService.GetCartAsync(cartId);
        return Ok(cart);
    }

    /// <summary>
    /// Add an item to the cart
    /// </summary>
    [HttpPost("{cartId}/items")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CartDto>> AddItem(string cartId, [FromBody] AddToCartRequest request)
    {
        try
        {
            var cart = await cartService.AddItemAsync(cartId, request);
            return CreatedAtAction(nameof(GetCart), new { cartId }, cart);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Update item quantity in cart
    /// </summary>
    [HttpPut("{cartId}/items/{productId:int}")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CartDto>> UpdateItem(
        string cartId, 
        int productId, 
        [FromBody] UpdateCartItemRequest request)
    {
        try
        {
            var cart = await cartService.UpdateItemAsync(cartId, productId, request);
            return Ok(cart);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Remove an item from the cart
    /// </summary>
    [HttpDelete("{cartId}/items/{productId:int}")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CartDto>> RemoveItem(string cartId, int productId)
    {
        try
        {
            var cart = await cartService.RemoveItemAsync(cartId, productId);
            return Ok(cart);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Clear all items from the cart
    /// </summary>
    [HttpDelete("{cartId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ClearCart(string cartId)
    {
        await cartService.ClearCartAsync(cartId);
        return NoContent();
    }
}
