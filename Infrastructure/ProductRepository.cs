using Dapper;
using Npgsql;
using ShoppingCartBackend.Domain;
using System.Data;

namespace ShoppingCartBackend.Infrastructure;

public class ProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        using var db = CreateConnection();
        return await db.QueryAsync<Product>("SELECT * FROM products");
    }

    public async Task SaveBulkAsync(IEnumerable<Product> products)
    {
        using var db = CreateConnection();
        db.Open();
        using var tx = db.BeginTransaction();
        await db.ExecuteAsync("DELETE FROM products", transaction: tx);
        var sql = @"INSERT INTO products (id, name, price, category, stock)
                    VALUES (@Id, @Name, @Price, @Category, @Stock)";
        await db.ExecuteAsync(sql, products, transaction: tx);
        tx.Commit();
    }
}
