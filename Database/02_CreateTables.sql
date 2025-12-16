-- =============================================
-- Script: 02_CreateTables.sql
-- Descripcion: Crea las tablas del sistema de Turismo
-- =============================================

USE TurismoCentroRecreativo
GO

-- =============================================
-- Tabla: Tipo_Tarjeta
-- Descripcion: Tipos de tarjetas de debito (Visa, Maestro, Cabal)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tipo_Tarjeta')
BEGIN
    CREATE TABLE Tipo_Tarjeta (
        id_tarjeta INT IDENTITY(1,1) PRIMARY KEY,
        descripcion VARCHAR(100) NOT NULL
    )
    PRINT 'Tabla Tipo_Tarjeta creada.'
END
GO

-- =============================================
-- Tabla: Tipo_Persona
-- Descripcion: Tipos de persona (Afiliado, Invitado, Externo)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tipo_Persona')
BEGIN
    CREATE TABLE Tipo_Persona (
        id_tipo_persona INT IDENTITY(1,1) PRIMARY KEY,
        descripcion VARCHAR(100) NOT NULL
    )
    PRINT 'Tabla Tipo_Persona creada.'
END
GO

-- =============================================
-- Tabla: Motivo
-- Descripcion: Motivos de pago
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Motivo')
BEGIN
    CREATE TABLE Motivo (
        id_motivo INT IDENTITY(1,1) PRIMARY KEY,
        descripcion VARCHAR(100) NOT NULL,
        activo BIT DEFAULT 1
    )
    PRINT 'Tabla Motivo creada.'
END
GO

-- =============================================
-- Tabla: Medio_Pago
-- Descripcion: Medios de pago disponibles
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Medio_Pago')
BEGIN
    CREATE TABLE Medio_Pago (
        id_medio INT IDENTITY(1,1) PRIMARY KEY,
        descripcion VARCHAR(100) NOT NULL,
        id_tarjeta INT NULL,
        activo BIT DEFAULT 1,
        CONSTRAINT FK_MedioPago_TipoTarjeta FOREIGN KEY (id_tarjeta)
            REFERENCES Tipo_Tarjeta(id_tarjeta)
    )
    PRINT 'Tabla Medio_Pago creada.'
END
GO

-- =============================================
-- Tabla: Tarifas
-- Descripcion: Tarifas por motivo con vigencia
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tarifas')
BEGIN
    CREATE TABLE Tarifas (
        id_tarifa INT IDENTITY(1,1) PRIMARY KEY,
        id_motivo INT NOT NULL,
        monto DECIMAL(18,2) NOT NULL,
        desde DATE NOT NULL,
        hasta DATE NOT NULL,
        activo BIT DEFAULT 1,
        CONSTRAINT FK_Tarifas_Motivo FOREIGN KEY (id_motivo)
            REFERENCES Motivo(id_motivo)
    )
    PRINT 'Tabla Tarifas creada.'
END
GO

-- =============================================
-- Tabla: Externos
-- Descripcion: Registro de personas externas e invitados
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Externos')
BEGIN
    CREATE TABLE Externos (
        id_externo INT IDENTITY(1,1) PRIMARY KEY,
        dni VARCHAR(20) NOT NULL,
        nombre VARCHAR(100) NOT NULL,
        apellido VARCHAR(100) NOT NULL,
        fecha_registro DATETIME DEFAULT GETDATE(),
        activo BIT DEFAULT 1
    )
    PRINT 'Tabla Externos creada.'
END
GO

-- =============================================
-- Tabla: Transacciones
-- Descripcion: Tabla principal de transacciones
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Transacciones')
BEGIN
    CREATE TABLE Transacciones (
        id_registro INT IDENTITY(1,1) PRIMARY KEY,
        id_transaccion INT NOT NULL,
        id_persona INT NOT NULL,
        tipo_persona INT NOT NULL,
        id_motivo INT NOT NULL,
        id_medio INT NOT NULL,
        nro_cupon VARCHAR(50) NULL,
        id_tarifa INT NOT NULL,
        fecha DATETIME NOT NULL DEFAULT GETDATE(),
        observa VARCHAR(500) NULL,
        usuario_registro VARCHAR(100) NULL,
        fecha_registro DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Transacciones_TipoPersona FOREIGN KEY (tipo_persona)
            REFERENCES Tipo_Persona(id_tipo_persona),
        CONSTRAINT FK_Transacciones_Motivo FOREIGN KEY (id_motivo)
            REFERENCES Motivo(id_motivo),
        CONSTRAINT FK_Transacciones_MedioPago FOREIGN KEY (id_medio)
            REFERENCES Medio_Pago(id_medio),
        CONSTRAINT FK_Transacciones_Tarifa FOREIGN KEY (id_tarifa)
            REFERENCES Tarifas(id_tarifa)
    )

    -- Crear indice para busquedas por fecha
    CREATE NONCLUSTERED INDEX IX_Transacciones_Fecha
        ON Transacciones(fecha)

    -- Crear indice para busquedas por numero de transaccion
    CREATE NONCLUSTERED INDEX IX_Transacciones_IdTransaccion
        ON Transacciones(id_transaccion)

    PRINT 'Tabla Transacciones creada.'
END
GO

-- =============================================
-- Tabla: Contador_Transacciones
-- Descripcion: Secuencia para numeros de transaccion
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Contador_Transacciones')
BEGIN
    CREATE TABLE Contador_Transacciones (
        id INT PRIMARY KEY DEFAULT 1,
        ultimo_numero INT NOT NULL DEFAULT 0
    )
    INSERT INTO Contador_Transacciones (id, ultimo_numero) VALUES (1, 0)
    PRINT 'Tabla Contador_Transacciones creada.'
END
GO

PRINT 'Todas las tablas han sido creadas exitosamente.'
GO
