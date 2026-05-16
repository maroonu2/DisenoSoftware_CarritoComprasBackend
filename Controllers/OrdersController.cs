using Microsoft.AspNetCore.Mvc;
using ShoppingCartBackend.Application;
using ShoppingCartBackend.Infrastructure;

namespace ShoppingCartBackend.Controllers;

/// <summary>
/// Controlador REST de Gestion de Pedidos (Adaptador de Entrada — Arquitectura Hexagonal).
/// Implementa la Cola de Pedidos: cuando el usuario confirma la compra,
/// el pedido se encola (Patron Queue) para procesamiento asincrono.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderQueue    _orderQueue;
    private readonly CartService   _cartService;
    private readonly ActionLogService _logService;

    public OrdersController(OrderQueue orderQueue, CartService cartService, ActionLogService logService)
    {
        _orderQueue   = orderQueue;
        _cartService  = cartService;
        _logService   = logService;
    }

    // POST api/orders/checkout/{userId}
    // Confirmar compra: calcula total, encola el pedido y limpia el carrito
    [HttpPost("checkout/{userId:guid}")]
    public async Task<IActionResult> Checkout(Guid userId)
    {
        var total = _cartService.GetTotal(userId);

        if (total <= 0)
            return BadRequest(new { error = "El carrito esta vacio. Agrega productos antes de comprar." });

        var orderId = _orderQueue.EnqueueOrder(userId, total);
        _cartService.ClearCart(userId);

        // Registrar la accion de checkout en el historial
        await _logService.LogAsync(userId, "CHECKOUT",
            $"Pedido #{orderId} encolado por un total de {total:C}. Carrito vaciado.");

        return Ok(new
        {
            message = "Pedido enviado a la cola de procesamiento exitosamente.",
            orderId,
            total
        });
    }

    // GET api/orders/pending
    // Consultar todos los pedidos pendientes en la cola (vista de administrador)
    [HttpGet("pending")]
    public IActionResult GetPending()
    {
        var orders = _orderQueue.GetPendingOrders();
        return Ok(new { count = orders.Count, orders });
    }

    // POST api/orders/dequeue
    // Procesar el siguiente pedido (FIFO) y removerlo de la cola
    [HttpPost("dequeue")]
    public IActionResult DequeueNext()
    {
        if (!_orderQueue.TryDequeue(out var order) || order == null)
            return NotFound(new { error = "No hay pedidos en cola." });

        return Ok(new { message = "Pedido procesado.", order });
    }
}
