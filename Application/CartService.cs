using ShoppingCartBackend.Domain;

namespace ShoppingCartBackend.Application;

/// <summary>
/// Caso de Uso (Application Layer) — Servicio de Carrito de Compras.
/// Mantiene los carritos en memoria (Dictionary) durante la sesion del servidor.
/// Integra el Historial de Acciones mediante ActionLogService (Patron Observer/Command).
///
/// NOTA: En produccion el carrito se persistiria en BD o Redis.
/// Para el taller, la memoria es suficiente y simplifica la demostracion.
/// </summary>
public class CartService
{
    // Almacenamiento en memoria: userId -> lista de items
    private static readonly Dictionary<Guid, List<CartItem>> _carts = new();

    private readonly ActionLogService _logService;

    public CartService(ActionLogService logService)
    {
        _logService = logService;
    }

    // ── Agregar producto al carrito ───────────────────────────────────────────
    public async Task AddToCartAsync(Guid userId, AddToCartRequest request)
    {
        if (!_carts.ContainsKey(userId))
            _carts[userId] = new List<CartItem>();

        var existing = _carts[userId].FirstOrDefault(x => x.ProductId == request.ProductId);

        if (existing != null)
        {
            existing.Quantity = request.Quantity;  // Actualiza cantidad si ya existe
            await _logService.LogAsync(userId, "UPDATE",
                $"Actualizada cantidad de '{request.ProductName}' a {request.Quantity} unidades en el carrito.");
        }
        else
        {
            _carts[userId].Add(new CartItem
            {
                ProductId   = request.ProductId,
                ProductName = request.ProductName,
                Price       = request.Price,
                Quantity    = request.Quantity
            });
            await _logService.LogAsync(userId, "ADD",
                $"Agregado '{request.ProductName}' x{request.Quantity} al carrito (precio unit: {request.Price:C}).");
        }
    }

    // ── Eliminar producto del carrito ─────────────────────────────────────────
    public async Task<bool> RemoveFromCartAsync(Guid userId, Guid productId)
    {
        if (!_carts.ContainsKey(userId)) return false;

        var item = _carts[userId].FirstOrDefault(x => x.ProductId == productId);
        if (item == null) return false;

        _carts[userId].Remove(item);
        await _logService.LogAsync(userId, "REMOVE",
            $"Eliminado '{item.ProductName}' del carrito.");

        return true;
    }

    // ── Modificar cantidad de un producto ─────────────────────────────────────
    public async Task<bool> UpdateQuantityAsync(Guid userId, Guid productId, int newQuantity)
    {
        if (newQuantity <= 0) throw new ArgumentException("La cantidad debe ser mayor a 0.");

        if (!_carts.ContainsKey(userId)) return false;

        var item = _carts[userId].FirstOrDefault(x => x.ProductId == productId);
        if (item == null) return false;

        var oldQty = item.Quantity;
        item.Quantity = newQuantity;

        await _logService.LogAsync(userId, "UPDATE",
            $"Cantidad de '{item.ProductName}' cambiada de {oldQty} a {newQuantity}.");

        return true;
    }

    // ── Ver carrito completo ──────────────────────────────────────────────────
    public List<CartItem> GetCart(Guid userId)
        => _carts.GetValueOrDefault(userId, new List<CartItem>());

    // ── Calcular total ────────────────────────────────────────────────────────
    public decimal GetTotal(Guid userId) => GetCart(userId).Sum(x => x.Subtotal);

    // ── Vaciar carrito (post-checkout) ────────────────────────────────────────
    public void ClearCart(Guid userId) => _carts.Remove(userId);
}
