using ShoppingCartBackend.Domain;
using ShoppingCartBackend.Infrastructure;

namespace ShoppingCartBackend.Application;

/// <summary>
/// Caso de Uso (Application Layer) — Servicio de Usuarios.
/// Orquesta la logica de negocio relacionada con usuarios.
/// No conoce HTTP ni SQL: solo habla con el repositorio.
/// </summary>
public class UserService
{
    private readonly UserRepository _userRepo;

    public UserService(UserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    // ── Crear un nuevo usuario ────────────────────────────────────────────────
    public async Task<User> CreateUserAsync(CreateUserRequest request)
    {
        // Validacion de negocio en la capa correcta (no en el controller)
        if (string.IsNullOrWhiteSpace(request.Names))
            throw new ArgumentException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.Address))
            throw new ArgumentException("La direccion es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.Phone))
            throw new ArgumentException("El telefono es obligatorio.");

        var user = new User
        {
            Id      = Guid.NewGuid(),
            Names   = request.Names.Trim(),
            Address = request.Address.Trim(),
            Phone   = request.Phone.Trim(),
            Status  = "Active"
        };

        return await _userRepo.CreateAsync(user);
    }

    // ── Actualizar estado (Active / Inactive) ─────────────────────────────────
    public async Task<bool> UpdateStatusAsync(Guid userId, string status)
    {
        var allowed = new[] { "Active", "Inactive" };
        if (!allowed.Contains(status))
            throw new ArgumentException("Estado invalido. Use 'Active' o 'Inactive'.");

        return await _userRepo.UpdateStatusAsync(userId, status);
    }

    // ── Obtener usuario por ID ────────────────────────────────────────────────
    public async Task<User?> GetByIdAsync(Guid userId)
        => await _userRepo.GetByIdAsync(userId);

    // ── Listar todos los usuarios ─────────────────────────────────────────────
    public async Task<IEnumerable<User>> GetAllAsync()
        => await _userRepo.GetAllAsync();

    // ── Eliminar usuario ──────────────────────────────────────────────────────
    public async Task<bool> DeleteAsync(Guid userId)
        => await _userRepo.DeleteAsync(userId);
}
