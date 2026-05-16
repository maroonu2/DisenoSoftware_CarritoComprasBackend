using Microsoft.AspNetCore.Mvc;
using ShoppingCartBackend.Application;
using ShoppingCartBackend.Domain;

namespace ShoppingCartBackend.Controllers;

/// <summary>
/// Controlador REST del Carrito de Compras (Adaptador de Entrada — Arquitectura Hexagonal).
/// Cubre todas las operaciones requeridas:
///   - Agregar producto       POST   api/cart/{userId}/add
///   - Eliminar producto      DELETE api/cart/{userId}/items/{productId}
///   - Modificar cantidad     PUT    api/cart/{userId}/items/{productId}/quantity
///   - Ver carrito + total    GET    api/cart/{userId}
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService) => _cartService = cartService;

    // GET api/cart/{userId}
    // Ver el carrito completo con el total calculado
    [HttpGet("{userId:guid}")]
    public IActionResult GetCart(Guid userId)
    {
        var items = _cartService.GetCart(userId);
        var total = _cartService.GetTotal(userId);
        return Ok(new { items, total, itemCount = items.Count });
    }

    // POST api/cart/{userId}/add
    // Agregar un producto al carrito (si ya existe, actualiza la cantidad)
    [HttpPost("{userId:guid}/add")]
    public async Task<IActionResult> Add(Guid userId, [FromBody] AddToCartRequest request)
    {
        if (request.Quantity <= 0)
            return BadRequest(new { error = "La cantidad debe ser mayor a 0." });

        await _cartService.AddToCartAsync(userId, request);
        return Ok(new { message = $"'{request.ProductName}' agregado al carrito.", total = _cartService.GetTotal(userId) });
    }

    // DELETE api/cart/{userId}/items/{productId}
    // Eliminar un producto del carrito por su ID
    [HttpDelete("{userId:guid}/items/{productId:guid}")]
    public async Task<IActionResult> Remove(Guid userId, Guid productId)
    {
        var removed = await _cartService.RemoveFromCartAsync(userId, productId);
        if (!removed)
            return NotFound(new { error = "Producto no encontrado en el carrito." });

        return Ok(new { message = "Producto eliminado del carrito.", total = _cartService.GetTotal(userId) });
    }

    // PUT api/cart/{userId}/items/{productId}/quantity
    // Modificar la cantidad de un producto ya existente en el carrito
    [HttpPut("{userId:guid}/items/{productId:guid}/quantity")]
    public async Task<IActionResult> UpdateQuantity(
        Guid userId, Guid productId, [FromBody] UpdateQuantityRequest request)
    {
        try
        {
            var updated = await _cartService.UpdateQuantityAsync(userId, productId, request.Quantity);
            if (!updated)
                return NotFound(new { error = "Producto no encontrado en el carrito." });

            return Ok(new { message = $"Cantidad actualizada a {request.Quantity}.", total = _cartService.GetTotal(userId) });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
