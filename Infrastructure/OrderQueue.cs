namespace ShoppingCartBackend.Infrastructure;

public record Order(Guid Id, Guid UserId, decimal Total, string Status, DateTime CreatedAt);

/// <summary>
/// Adaptador de Infraestructura — Cola de Pedidos en Memoria.
/// Patron Queue: los pedidos se encolan al confirmar la compra
/// y se procesan de forma FIFO (primero en entrar, primero en salir).
/// En produccion se reemplazaria por RabbitMQ o Azure Service Bus
/// sin cambiar la capa de Aplicacion (principio de Arquitectura Hexagonal).
/// </summary>
public class OrderQueue
{
    private static readonly Queue<Order> _pendingOrders = new();
    private static readonly object _sync = new();

    // Encolar pedido y retornar su ID para trazabilidad
    public Guid EnqueueOrder(Guid userId, decimal total)
    {
        var order = new Order(Guid.NewGuid(), userId, total, "Pending", DateTime.UtcNow);
        lock (_sync)
        {
            _pendingOrders.Enqueue(order);
        }
        Console.WriteLine($"[OrderQueue] Pedido encolado: {order.Id} - Total: {total:C}");
        return order.Id;
    }

    public bool TryDequeue(out Order? order)
    {
        lock (_sync)
        {
            if (_pendingOrders.Count == 0)
            {
                order = null;
                return false;
            }

            order = _pendingOrders.Dequeue();
            return true;
        }
    }

    public List<Order> GetPendingOrders()
    {
        lock (_sync)
        {
            return _pendingOrders.ToList();
        }
    }

    public int Count
    {
        get
        {
            lock (_sync)
            {
                return _pendingOrders.Count;
            }
        }
    }
}
