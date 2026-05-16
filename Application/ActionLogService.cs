using ShoppingCartBackend.Domain;
using ShoppingCartBackend.Infrastructure;

namespace ShoppingCartBackend.Application;

/// <summary>
/// Caso de Uso (Application Layer) — Servicio de Historial de Acciones.
/// Patron Command: cada accion del carrito es registrada y persistida.
/// El CartService llama a este servicio para trazar cada operacion.
/// </summary>
public class ActionLogService
{
    private readonly ActionLogRepository _logRepo;

    public ActionLogService(ActionLogRepository logRepo)
    {
        _logRepo = logRepo;
    }

    // ── Registrar una accion ──────────────────────────────────────────────────
    public async Task LogAsync(Guid? userId, string actionType, string description)
        => await _logRepo.LogAsync(userId, actionType, description);

    // ── Obtener todo el historial ─────────────────────────────────────────────
    public async Task<IEnumerable<ActionLog>> GetAllAsync()
        => await _logRepo.GetAllAsync();

    // ── Historial por usuario ─────────────────────────────────────────────────
    public async Task<IEnumerable<ActionLog>> GetByUserAsync(Guid userId)
        => await _logRepo.GetByUserAsync(userId);

    // ── Limpiar historial completo ───────────────────────────────────────────
    public async Task ClearAsync()
        => await _logRepo.ClearAsync();
}
