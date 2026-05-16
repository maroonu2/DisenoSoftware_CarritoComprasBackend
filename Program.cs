using Npgsql;
using ShoppingCartBackend.Application;
using ShoppingCartBackend.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ══════════════════════════════════════════════════════════════════════════════
// 1. REGISTRO DE SERVICIOS (Inyeccion de Dependencias — Arquitectura Hexagonal)
// ══════════════════════════════════════════════════════════════════════════════

builder.Services.AddControllers();

// Habilitar CORS para que React (frontend) pueda conectarse al backend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Infraestructura — Repositorios (uno por peticion HTTP = Scoped)
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<ActionLogRepository>();

// Infraestructura — Servicios utilitarios
builder.Services.AddSingleton<FileService>();

// Infraestructura — Cola de pedidos (Singleton: una sola cola para toda la app)
builder.Services.AddSingleton<OrderQueue>();

// Aplicacion — Casos de Uso
builder.Services.AddScoped<UserService>();

// ActionLogService como Singleton porque CartService (tambien Singleton) lo necesita.
// Los Singleton no pueden recibir dependencias Scoped directamente en .NET.
builder.Services.AddSingleton<ActionLogService>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var repo = new ActionLogRepository(config);
    return new ActionLogService(repo);
});

// CartService como Singleton: mantiene el estado del carrito en memoria entre requests
builder.Services.AddSingleton<CartService>();

// ══════════════════════════════════════════════════════════════════════════════
// 2. INICIALIZACION AUTOMATICA DE BASE DE DATOS
// Crea todas las tablas necesarias al iniciar la aplicacion
// ══════════════════════════════════════════════════════════════════════════════
var connStr = builder.Configuration.GetConnectionString("DefaultConnection");

using (var conn = new NpgsqlConnection(connStr))
{
    conn.Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS users (
            id      UUID PRIMARY KEY,
            names   VARCHAR(100) NOT NULL,
            address TEXT,
            phone   VARCHAR(20),
            status  VARCHAR(10) CHECK (status IN ('Active', 'Inactive')) DEFAULT 'Active'
        );

        CREATE TABLE IF NOT EXISTS products (
            id       UUID PRIMARY KEY,
            name     VARCHAR(150) NOT NULL,
            price    DECIMAL(10,2) NOT NULL,
            category VARCHAR(50),
            stock    INTEGER NOT NULL
        );

        CREATE TABLE IF NOT EXISTS action_logs (
            id          SERIAL PRIMARY KEY,
            user_id     UUID REFERENCES users(id) ON DELETE SET NULL,
            action_type VARCHAR(50),
            description TEXT,
            created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS orders_queue (
            id           UUID PRIMARY KEY,
            user_id      UUID REFERENCES users(id),
            total_amount DECIMAL(10,2),
            status       VARCHAR(20) DEFAULT 'Pending',
            created_at   TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        );
    ";
    cmd.ExecuteNonQuery();
    Console.WriteLine("✓ Todas las tablas verificadas/creadas correctamente.");
}

// ══════════════════════════════════════════════════════════════════════════════
// 3. CONFIGURACION DEL PIPELINE HTTP
// ══════════════════════════════════════════════════════════════════════════════
var app = builder.Build();

// ORDEN CRITICO: CORS antes de MapControllers
app.UseCors("AllowReact");
app.UseAuthorization();
app.MapControllers();

Console.WriteLine("✓ Shopping Cart Backend listo. Escuchando en http://localhost:5096");
app.Run();
