-- =============================================
-- Script: 03_InsertInitialData.sql
-- Descripcion: Inserta datos iniciales en las tablas
-- =============================================

USE TurismoCentroRecreativo
GO

-- =============================================
-- Insertar Tipos de Tarjeta
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Tipo_Tarjeta)
BEGIN
    INSERT INTO Tipo_Tarjeta (descripcion) VALUES ('Visa')
    INSERT INTO Tipo_Tarjeta (descripcion) VALUES ('Maestro')
    INSERT INTO Tipo_Tarjeta (descripcion) VALUES ('Cabal')
    PRINT 'Tipos de Tarjeta insertados.'
END
GO

-- =============================================
-- Insertar Tipos de Persona
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Tipo_Persona)
BEGIN
    INSERT INTO Tipo_Persona (descripcion) VALUES ('Afiliado')
    INSERT INTO Tipo_Persona (descripcion) VALUES ('Invitado')
    INSERT INTO Tipo_Persona (descripcion) VALUES ('Externo')
    PRINT 'Tipos de Persona insertados.'
END
GO

-- =============================================
-- Insertar Motivos de Pago
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Motivo)
BEGIN
    INSERT INTO Motivo (descripcion) VALUES ('Entrada')
    INSERT INTO Motivo (descripcion) VALUES ('Pileta')
    INSERT INTO Motivo (descripcion) VALUES ('Entrada + Pileta')
    INSERT INTO Motivo (descripcion) VALUES ('Alquiler de Salones')
    INSERT INTO Motivo (descripcion) VALUES ('Alquiler de Quinchos')
    INSERT INTO Motivo (descripcion) VALUES ('Tenis')
    INSERT INTO Motivo (descripcion) VALUES ('Uso de Instalaciones')
    PRINT 'Motivos de Pago insertados.'
END
GO

-- =============================================
-- Insertar Medios de Pago
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Medio_Pago)
BEGIN
    INSERT INTO Medio_Pago (descripcion, id_tarjeta) VALUES ('Efectivo', NULL)
    INSERT INTO Medio_Pago (descripcion, id_tarjeta) VALUES ('Debito', 1) -- Visa
    INSERT INTO Medio_Pago (descripcion, id_tarjeta) VALUES ('Debito', 2) -- Maestro
    INSERT INTO Medio_Pago (descripcion, id_tarjeta) VALUES ('Debito', 3) -- Cabal
    PRINT 'Medios de Pago insertados.'
END
GO

-- =============================================
-- Insertar Tarifas de Ejemplo
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Tarifas)
BEGIN
    -- Tarifas vigentes desde 15/12/2025 hasta 01/03/2026
    INSERT INTO Tarifas (id_motivo, monto, desde, hasta) VALUES (1, 5000, '2025-12-15', '2026-03-01')
    INSERT INTO Tarifas (id_motivo, monto, desde, hasta) VALUES (2, 8000, '2025-12-15', '2026-03-01')
    INSERT INTO Tarifas (id_motivo, monto, desde, hasta) VALUES (3, 13000, '2025-12-15', '2026-03-01')

    -- Tarifas vigentes desde 01/12/2025 hasta 31/12/2026
    INSERT INTO Tarifas (id_motivo, monto, desde, hasta) VALUES (4, 100000, '2025-12-01', '2026-12-31')
    INSERT INTO Tarifas (id_motivo, monto, desde, hasta) VALUES (5, 60000, '2025-12-01', '2026-12-31')
    INSERT INTO Tarifas (id_motivo, monto, desde, hasta) VALUES (6, 4500, '2025-12-01', '2026-12-31')
    INSERT INTO Tarifas (id_motivo, monto, desde, hasta) VALUES (7, 15000, '2025-12-01', '2026-12-31')

    PRINT 'Tarifas de ejemplo insertadas.'
END
GO

PRINT 'Datos iniciales insertados exitosamente.'
GO
