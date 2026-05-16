-- ============================================================
-- SISTEMA CARRITO DE COMPRAS - Script Completo PostgreSQL
-- Incluye: Creacion de tablas + Datos de prueba
-- Ejecutar en pgAdmin o psql contra la BD configurada
-- ============================================================

-- Si la base de datos no existe, crearla primero (como superusuario):
-- CREATE DATABASE inventory;

-- ── Tabla de Usuarios ─────────────────────────────────────────
CREATE TABLE IF NOT EXISTS users (
    id      UUID PRIMARY KEY,
    names   VARCHAR(100) NOT NULL,
    address TEXT,
    phone   VARCHAR(20),
    status  VARCHAR(10) CHECK (status IN ('Active', 'Inactive')) DEFAULT 'Active'
);

-- ── Tabla de Productos ────────────────────────────────────────
CREATE TABLE IF NOT EXISTS products (
    id       UUID PRIMARY KEY,
    name     VARCHAR(150) NOT NULL,
    price    DECIMAL(10,2) NOT NULL,
    category VARCHAR(50),
    stock    INTEGER NOT NULL
);

-- ── Tabla de Historial de Acciones (Patron Command / Audit Log)
CREATE TABLE IF NOT EXISTS action_logs (
    id          SERIAL PRIMARY KEY,
    user_id     UUID REFERENCES users(id) ON DELETE SET NULL,
    action_type VARCHAR(50),          -- ADD | REMOVE | UPDATE | CHECKOUT
    description TEXT,
    created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ── Tabla de Cola de Pedidos (Patron Queue) ───────────────────
CREATE TABLE IF NOT EXISTS orders_queue (
    id           UUID PRIMARY KEY,
    user_id      UUID REFERENCES users(id),
    total_amount DECIMAL(10,2),
    status       VARCHAR(20) DEFAULT 'Pending',
    created_at   TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================
-- DATOS DE PRUEBA
-- ============================================================

-- Usuarios del Grupo 7
INSERT INTO users (id, names, address, phone, status) VALUES
    ('11111111-1111-1111-1111-111111111111', 'Mauro Erazo Vera',       'Av. Amazonas 123, Quito',    '0991234567', 'Active'),
    ('22222222-2222-2222-2222-222222222222', 'Jimmy Mueses Robles',    'Calle Sucre 456, Cuenca',    '0987654321', 'Active'),
    ('33333333-3333-3333-3333-333333333333', 'Mateo Rojas Ortiz',      'Av. 6 de Diciembre, Quito',  '0961111222', 'Inactive'),
    ('44444444-4444-4444-4444-444444444444', 'Frederick Torres Cando', 'Av. Patria 789, Guayaquil',  '0993344556', 'Active')
ON CONFLICT (id) DO NOTHING;

-- Productos del catalogo
INSERT INTO products (id, name, price, category, stock) VALUES
    (gen_random_uuid(), 'Laptop ProBook 15',            1299.99, 'Electronica',    10),
    (gen_random_uuid(), 'Mouse Inalambrico Logitech',     29.99, 'Perifericos',    50),
    (gen_random_uuid(), 'Teclado Mecanico RGB',            89.90, 'Perifericos',    30),
    (gen_random_uuid(), 'Monitor 24 Full HD',             349.00, 'Electronica',    15),
    (gen_random_uuid(), 'Silla Ergonomica Ejecutiva',     399.00, 'Mobiliario',      8),
    (gen_random_uuid(), 'Auriculares Bluetooth Sony',      79.99, 'Audio',          25),
    (gen_random_uuid(), 'Camara Web HD 1080p',             65.00, 'Perifericos',    20),
    (gen_random_uuid(), 'Disco SSD 500GB',                 89.00, 'Almacenamiento', 35),
    (gen_random_uuid(), 'Memoria USB 64GB',                12.50, 'Almacenamiento',100),
    (gen_random_uuid(), 'Cargador Universal USB-C',        24.99, 'Accesorios',     60)
ON CONFLICT DO NOTHING;

-- ============================================================
-- VERIFICACION: Contar registros insertados
-- ============================================================
SELECT 'Usuarios'    AS tabla, count(*) AS total FROM users
UNION ALL
SELECT 'Productos',   count(*) FROM products
UNION ALL
SELECT 'Historial',   count(*) FROM action_logs
UNION ALL
SELECT 'Cola Pedidos',count(*) FROM orders_queue;
