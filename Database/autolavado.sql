-- =====================================================================
-- Autolavado - Script único de base de datos (MySQL 8 / MariaDB 10.5+)
-- Crea la base desde cero con su estructura y datos de ejemplo.
--
-- ATENCIÓN: si ya existe una base "autolavado", la BORRA y la vuelve a crear.
-- Ejecutar completo como script (en DBeaver: Ctrl+A y luego Alt+X).
--
-- El primer usuario del sistema NO se crea acá: la aplicación te pide
-- crear el administrador la primera vez que se abre.
-- Si no querés datos de ejemplo, borrá la sección "DATOS DE EJEMPLO".
-- =====================================================================
DROP DATABASE IF EXISTS autolavado;
CREATE DATABASE autolavado CHARACTER SET utf8mb4;
USE autolavado;

-- ============================ TABLAS ============================
CREATE TABLE cliente (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(100) NOT NULL,
  telefono VARCHAR(20) UNIQUE
);

CREATE TABLE vehiculo (
  id INT AUTO_INCREMENT PRIMARY KEY,
  patente VARCHAR(10) NOT NULL UNIQUE,
  marca_modelo VARCHAR(100),
  id_cliente INT NOT NULL,
  FOREIGN KEY (id_cliente) REFERENCES cliente(id)
);

CREATE TABLE servicio (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(100) NOT NULL UNIQUE,
  precio DECIMAL(10,2) NOT NULL,
  CHECK (precio > 0)
);

CREATE TABLE empleado (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(100) NOT NULL,
  telefono VARCHAR(20) UNIQUE
);

CREATE TABLE trabajo (
  id INT AUTO_INCREMENT PRIMARY KEY,
  fecha DATETIME NOT NULL,                 -- cuándo se registró
  fecha_fin DATETIME NULL,                 -- cuándo se terminó (NULL si está pendiente)
  id_vehiculo INT NOT NULL,
  id_servicio INT NOT NULL,
  id_empleado INT NOT NULL,
  precio DECIMAL(10,2) NOT NULL,           -- precio cobrado (copia del servicio al registrar)
  estado VARCHAR(20) NOT NULL DEFAULT 'Pendiente',
  FOREIGN KEY (id_vehiculo) REFERENCES vehiculo(id),
  FOREIGN KEY (id_servicio) REFERENCES servicio(id),
  FOREIGN KEY (id_empleado) REFERENCES empleado(id),
  CHECK (estado IN ('Pendiente', 'Terminado')),
  CHECK (precio > 0),
  INDEX idx_trabajo_fecha_fin (fecha_fin)
);

-- Usuarios del login. La contraseña se guarda hasheada (PBKDF2), nunca en texto plano.
CREATE TABLE usuario (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nombre_usuario VARCHAR(30) NOT NULL UNIQUE,
  clave_hash VARCHAR(200) NOT NULL
);

-- ========================= DATOS DE EJEMPLO =========================
INSERT INTO servicio (nombre, precio) VALUES
  ('Lavado simple', 8000.00),
  ('Lavado completo', 15000.00),
  ('Lavado de motor', 12000.00),
  ('Encerado', 20000.00),
  ('Limpieza de tapizado', 25000.00);

INSERT INTO empleado (nombre, telefono) VALUES
  ('Carlos Gómez', '2915550001'),
  ('Lucía Fernández', '2915550002'),
  ('Martín Acosta', '2915550003');

INSERT INTO cliente (nombre, telefono) VALUES
  ('María Pérez', '2915551001'),
  ('Juan Rodríguez', '2915551002'),
  ('Ana López', '2915551003'),
  ('Pedro Sánchez', '2915551004');

INSERT INTO vehiculo (patente, marca_modelo, id_cliente) VALUES
  ('AB123CD', 'Volkswagen Gol', 1),
  ('AC456EF', 'Ford Ka', 2),
  ('AD789GH', 'Toyota Hilux', 3),
  ('ABC123', 'Renault Clio', 4),
  ('XYZ789', 'Fiat Palio', 1);

-- Trabajos: algunos de días anteriores, dos terminados hoy y dos pendientes
INSERT INTO trabajo (fecha, fecha_fin, id_vehiculo, id_servicio, id_empleado, precio, estado) VALUES
  (DATE_SUB(NOW(), INTERVAL 3 DAY), DATE_SUB(NOW(), INTERVAL 3 DAY), 1, 2, 1, 15000.00, 'Terminado'),
  (DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY), 3, 4, 2, 20000.00, 'Terminado'),
  (DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY), 4, 1, 3, 8000.00,  'Terminado'),
  (NOW(), NOW(), 2, 2, 1, 15000.00, 'Terminado'),
  (NOW(), NOW(), 5, 3, 2, 12000.00, 'Terminado'),
  (NOW(), NULL,  1, 5, 3, 25000.00, 'Pendiente'),
  (NOW(), NULL,  3, 1, 1, 8000.00,  'Pendiente');
