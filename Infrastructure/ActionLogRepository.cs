using Dapper;
using Npgsql;
using ShoppingCartBackend.Domain;
using System.Data;

namespace ShoppingCartBackend.Infrastructure;

/// <summary>
/// Adaptador de Infraestructura — Repositorio de Historial de Acciones.
/// Patron Repository + Command: persiste cada accion del carrito en BD.
/// </summary>
public class ActionLogRepository
{
    private readonly string _connectionString;

    public ActionLogRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);

    // ── Guardar una accion ────────────────────────────────────────────────────
    public async Task LogAsync(Guid? userId, string actionType, string description)
    {
        using var db = CreateConnection();
        var sql = @"INSERT INTO action_logs (user_id, action_type, description, created_at)
                    VALUES (@UserId, @ActionType, @Description, @CreatedAt)";
        await db.ExecuteAsync(sql, new
        {
            UserId      = userId,
            ActionType  = actionType,
            Description = description,
            CreatedAt   = DateTime.UtcNow
        });
    }

    // ── Obtener todo el historial ─────────────────────────────────────────────
    public async Task<IEnumerable<ActionLog>> GetAllAsync()
    {
        using var db = CreateConnection();
        return await db.QueryAsync<ActionLog>(
            "SELECT * FROM action_logs ORDER BY created_at DESC");
    }

    // ── Obtener historial de un usuario ───────────────────────────────────────
    public async Task<IEnumerable<ActionLog>> GetByUserAsync(Guid userId)
    {
        using var db = CreateConnection();
        return await db.QueryAsync<ActionLog>(
            "SELECT * FROM action_logs WHERE user_id = @UserId ORDER BY created_at DESC",
            new { UserId = userId });
    }

    // ── Limpiar historial completo ───────────────────────────────────────────
    public async Task ClearAsync()
    {
        using var db = CreateConnection();
        await db.ExecuteAsync("DELETE FROM action_logs");
    }
}
