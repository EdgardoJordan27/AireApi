-- ============================================================
-- Script de creacion de base de datos
-- Proyecto: API Calidad del Aire - Planta Industrial
-- Motor: MySQL 8.x
-- ============================================================

CREATE DATABASE IF NOT EXISTS aire_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE aire_db;

-- ------------------------------------------------------------
-- Tabla: sensores_calidad_aire
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS sensores_calidad_aire (
    Id        INT            NOT NULL AUTO_INCREMENT,
    Ubicacion VARCHAR(200)   NOT NULL,
    TipoGas   VARCHAR(100)   NOT NULL,
    Estado    VARCHAR(50)    NOT NULL DEFAULT 'activo',
    PRIMARY KEY (Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ------------------------------------------------------------
-- Tabla: lecturas_aire
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS lecturas_aire (
    Id        INT            NOT NULL AUTO_INCREMENT,
    SensorId  INT            NOT NULL,
    PM2_5     DOUBLE         NOT NULL DEFAULT 0,
    PM10      DOUBLE         NOT NULL DEFAULT 0,
    CO2       DOUBLE         NOT NULL DEFAULT 0,
    FechaHora DATETIME       NOT NULL,
    PRIMARY KEY (Id),
    CONSTRAINT fk_lectura_sensor
        FOREIGN KEY (SensorId)
        REFERENCES sensores_calidad_aire (Id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ------------------------------------------------------------
-- Tabla: alertas_aire
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS alertas_aire (
    Id        INT            NOT NULL AUTO_INCREMENT,
    SensorId  INT            NOT NULL,
    Nivel     VARCHAR(50)    NOT NULL,
    Mensaje   VARCHAR(500)   NOT NULL,
    FechaHora DATETIME       NOT NULL,
    PRIMARY KEY (Id),
    CONSTRAINT fk_alerta_sensor
        FOREIGN KEY (SensorId)
        REFERENCES sensores_calidad_aire (Id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ------------------------------------------------------------
-- Indices adicionales para consultas frecuentes
-- ------------------------------------------------------------
CREATE INDEX idx_lecturas_sensor_fecha
    ON lecturas_aire (SensorId, FechaHora);

CREATE INDEX idx_alertas_sensor_fecha
    ON alertas_aire (SensorId, FechaHora);

-- ------------------------------------------------------------
-- Datos de ejemplo
-- ------------------------------------------------------------
INSERT INTO sensores_calidad_aire (Ubicacion, TipoGas, Estado) VALUES
    ('Zona Norte - Nave A', 'PM2.5/PM10/CO2', 'activo'),
    ('Zona Sur - Almacen',  'PM2.5/PM10/CO2', 'activo'),
    ('Zona Este - Horno 1', 'CO2',             'activo');
