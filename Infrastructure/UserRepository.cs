using Dapper;
using Npgsql;
using ShoppingCartBackend.Domain;
using System.Data;

namespace ShoppingCartBackend.Infrastructure;

/// <summary>
/// Adaptador de Infraestructura — Repositorio de Usuarios (Puerto implementado con Dapper + PostgreSQL).
/// Patron Repository: desacopla la capa de Aplicacion del motor de base de datos.
/// Si manana cambiamos a SQL Server, solo modificamos este archivo.
/// </summary>
public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);

    // ── Crear usuario ─────────────────────────────────────────────────────────
    public async Task<User> CreateAsync(User user)
    {
        using var db = CreateConnection();
        var sql = @"INSERT INTO users (id, names, address, phone, status)
                    VALUES (@Id, @Names, @Address, @Phone, @Status)
                    RETURNING *";
        return await db.QuerySingleAsync<User>(sql, user);
    }

    // ── Obtener por ID ────────────────────────────────────────────────────────
    public async Task<User?> GetByIdAsync(Guid id)
    {
        using var db = CreateConnection();
        return await db.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM users WHERE id = @Id", new { Id = id });
    }

    // ── Listar todos ──────────────────────────────────────────────────────────
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        using var db = CreateConnection();
        return await db.QueryAsync<User>("SELECT * FROM users ORDER BY names");
    }

    // ── Actualizar estado ─────────────────────────────────────────────────────
    public async Task<bool> UpdateStatusAsync(Guid id, string status)
    {
        using var db = CreateConnection();
        var rows = await db.ExecuteAsync(
            "UPDATE users SET status = @Status WHERE id = @Id",
            new { Id = id, Status = status });
        return rows > 0;
    }

    // ── Eliminar usuario ──────────────────────────────────────────────────────
    public async Task<bool> DeleteAsync(Guid id)
    {
        using var db = CreateConnection();
        var rows = await db.ExecuteAsync(
            "DELETE FROM users WHERE id = @Id", new { Id = id });
        return rows > 0;
    }
}
