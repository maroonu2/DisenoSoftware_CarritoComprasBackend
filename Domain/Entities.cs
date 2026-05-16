namespace ShoppingCartBackend.Domain;

// Entidades de Dominio - Arquitectura Hexagonal + DDD
// Nucleo del negocio: no depende de ninguna capa externa

public record Product(Guid Id, string Name, decimal Price, string Category, int Stock);

public class User
{
    public Guid   Id      { get; set; }
    public string Names   { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone   { get; set; } = string.Empty;
    public string Status  { get; set; } = "Active";
}

public class CartItem
{
    public Guid    ProductId   { get; set; }
    public string  ProductName { get; set; } = string.Empty;
    public int     Quantity    { get; set; }
    public decimal Price       { get; set; }
    public decimal Subtotal    => Price * Quantity;
}

public class ActionLog
{
    public int      Id          { get; set; }
    public Guid?    UserId      { get; set; }
    public string   ActionType  { get; set; } = string.Empty;
    public string   Description { get; set; } = string.Empty;
    public DateTime CreatedAt   { get; set; } = DateTime.UtcNow;
}

public class CreateUserRequest
{
    public string Names   { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone   { get; set; } = string.Empty;
}

public class UpdateStatusRequest
{
    public string Status { get; set; } = string.Empty;
}

public class AddToCartRequest
{
    public Guid    ProductId   { get; set; }
    public string  ProductName { get; set; } = string.Empty;
    public decimal Price       { get; set; }
    public int     Quantity    { get; set; }
}

public class UpdateQuantityRequest
{
    public int Quantity { get; set; }
}
