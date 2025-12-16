-- =============================================
-- Script: 01_CreateDatabase.sql
-- Descripcion: Crea la base de datos TurismoCentroRecreativo
-- =============================================

USE master
GO

-- Verificar si existe la base de datos y eliminarla
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'TurismoCentroRecreativo')
BEGIN
    ALTER DATABASE TurismoCentroRecreativo SET SINGLE_USER WITH ROLLBACK IMMEDIATE
    DROP DATABASE TurismoCentroRecreativo
END
GO

-- Crear la base de datos
CREATE DATABASE TurismoCentroRecreativo
GO

USE TurismoCentroRecreativo
GO

PRINT 'Base de datos TurismoCentroRecreativo creada exitosamente.'
GO
