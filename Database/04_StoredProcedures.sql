-- =============================================
-- Script: 04_StoredProcedures.sql
-- Descripcion: Stored Procedures del sistema
-- =============================================

USE TurismoCentroRecreativo
GO

-- =============================================
-- SP: sp_ObtenerNuevoNumeroTransaccion
-- Descripcion: Obtiene el siguiente numero de transaccion
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ObtenerNuevoNumeroTransaccion')
    DROP PROCEDURE sp_ObtenerNuevoNumeroTransaccion
GO

CREATE PROCEDURE sp_ObtenerNuevoNumeroTransaccion
    @NuevoNumero INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Contador_Transacciones
    SET ultimo_numero = ultimo_numero + 1
    WHERE id = 1

    SELECT @NuevoNumero = ultimo_numero
    FROM Contador_Transacciones
    WHERE id = 1
END
GO

-- =============================================
-- SP: sp_BuscarAfiliado
-- Descripcion: Busca un afiliado por DNI o numero de afiliado
-- Nota: Debe conectarse a AFILIADOS.dbo.Afil_Samaeafi
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_BuscarAfiliado')
    DROP PROCEDURE sp_BuscarAfiliado
GO

CREATE PROCEDURE sp_BuscarAfiliado
    @Criterio VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Este SP debe adaptarse a la estructura real de la tabla de afiliados
    -- Por ahora retorna una estructura de ejemplo
    -- En produccion debe consultar: AFILIADOS.dbo.Afil_Samaeafi

    -- Ejemplo de consulta real (descomentar en produccion):
    /*
    SELECT
        a.id_afiliado,
        a.numero_afiliado,
        a.dni,
        a.nombre,
        a.apellido,
        a.fecha_baja,
        CASE WHEN a.fecha_baja IS NOT NULL THEN 1 ELSE 0 END as esta_baja
    FROM AFILIADOS.dbo.Afil_Samaeafi a
    WHERE a.dni = @Criterio OR a.numero_afiliado = @Criterio
    */

    -- Estructura de respuesta esperada (para desarrollo)
    SELECT
        0 as id_afiliado,
        '' as numero_afiliado,
        '' as dni,
        '' as nombre,
        '' as apellido,
        NULL as fecha_baja,
        0 as esta_baja
    WHERE 1 = 0  -- No retorna datos, solo estructura
END
GO

-- =============================================
-- SP: sp_InsertarExterno
-- Descripcion: Inserta o actualiza un externo/invitado
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertarExterno')
    DROP PROCEDURE sp_InsertarExterno
GO

CREATE PROCEDURE sp_InsertarExterno
    @DNI VARCHAR(20),
    @Nombre VARCHAR(100),
    @Apellido VARCHAR(100),
    @IdExterno INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Verificar si ya existe
    SELECT @IdExterno = id_externo
    FROM Externos
    WHERE dni = @DNI

    IF @IdExterno IS NULL
    BEGIN
        INSERT INTO Externos (dni, nombre, apellido)
        VALUES (@DNI, @Nombre, @Apellido)

        SET @IdExterno = SCOPE_IDENTITY()
    END
    ELSE
    BEGIN
        -- Actualizar datos si ya existe
        UPDATE Externos
        SET nombre = @Nombre,
            apellido = @Apellido
        WHERE id_externo = @IdExterno
    END
END
GO

-- =============================================
-- SP: sp_InsertarTransaccion
-- Descripcion: Inserta una linea de transaccion
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertarTransaccion')
    DROP PROCEDURE sp_InsertarTransaccion
GO

CREATE PROCEDURE sp_InsertarTransaccion
    @IdTransaccion INT,
    @IdPersona INT,
    @TipoPersona INT,
    @IdMotivo INT,
    @IdMedio INT,
    @NroCupon VARCHAR(50) = NULL,
    @IdTarifa INT,
    @Fecha DATETIME,
    @Observa VARCHAR(500) = NULL,
    @Usuario VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Transacciones (
        id_transaccion,
        id_persona,
        tipo_persona,
        id_motivo,
        id_medio,
        nro_cupon,
        id_tarifa,
        fecha,
        observa,
        usuario_registro
    )
    VALUES (
        @IdTransaccion,
        @IdPersona,
        @TipoPersona,
        @IdMotivo,
        @IdMedio,
        @NroCupon,
        @IdTarifa,
        @Fecha,
        @Observa,
        @Usuario
    )

    SELECT SCOPE_IDENTITY() as id_registro
END
GO

-- =============================================
-- SP: sp_ListarTransaccionesPorFecha
-- Descripcion: Lista transacciones por rango de fechas
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ListarTransaccionesPorFecha')
    DROP PROCEDURE sp_ListarTransaccionesPorFecha
GO

CREATE PROCEDURE sp_ListarTransaccionesPorFecha
    @FechaDesde DATE,
    @FechaHasta DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.id_transaccion as NroTransaccion,
        CASE
            WHEN t.tipo_persona = 1 THEN 'Afiliado'
            WHEN t.tipo_persona = 2 THEN 'Invitado'
            ELSE 'Externo'
        END as TipoPersona,
        CASE
            WHEN t.tipo_persona = 1 THEN
                -- En produccion usar: (SELECT nombre + ' ' + apellido FROM AFILIADOS.dbo.Afil_Samaeafi WHERE id_afiliado = t.id_persona)
                'Afiliado ID: ' + CAST(t.id_persona AS VARCHAR)
            ELSE
                (SELECT nombre + ' ' + apellido FROM Externos WHERE id_externo = t.id_persona)
        END as NombreApellido,
        m.descripcion as MotivoPago,
        mp.descripcion + ISNULL(' - ' + tt.descripcion, '') as MedioPago,
        tar.monto as Importe,
        t.nro_cupon as NroCupon,
        t.fecha as Fecha,
        t.observa as Observaciones
    FROM Transacciones t
    INNER JOIN Motivo m ON t.id_motivo = m.id_motivo
    INNER JOIN Medio_Pago mp ON t.id_medio = mp.id_medio
    LEFT JOIN Tipo_Tarjeta tt ON mp.id_tarjeta = tt.id_tarjeta
    INNER JOIN Tarifas tar ON t.id_tarifa = tar.id_tarifa
    WHERE CAST(t.fecha AS DATE) BETWEEN @FechaDesde AND @FechaHasta
    ORDER BY t.id_transaccion, t.id_registro
END
GO

-- =============================================
-- SP: sp_ResumenTransaccionesPorMedioPago
-- Descripcion: Resumen de transacciones agrupadas por medio de pago
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ResumenTransaccionesPorMedioPago')
    DROP PROCEDURE sp_ResumenTransaccionesPorMedioPago
GO

CREATE PROCEDURE sp_ResumenTransaccionesPorMedioPago
    @FechaDesde DATE,
    @FechaHasta DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        mp.descripcion + ISNULL(' - ' + tt.descripcion, '') as MedioPago,
        COUNT(*) as CantidadTransacciones,
        SUM(tar.monto) as Subtotal
    FROM Transacciones t
    INNER JOIN Medio_Pago mp ON t.id_medio = mp.id_medio
    LEFT JOIN Tipo_Tarjeta tt ON mp.id_tarjeta = tt.id_tarjeta
    INNER JOIN Tarifas tar ON t.id_tarifa = tar.id_tarifa
    WHERE CAST(t.fecha AS DATE) BETWEEN @FechaDesde AND @FechaHasta
    GROUP BY mp.descripcion, tt.descripcion

    -- Total general
    SELECT SUM(tar.monto) as TotalGeneral
    FROM Transacciones t
    INNER JOIN Tarifas tar ON t.id_tarifa = tar.id_tarifa
    WHERE CAST(t.fecha AS DATE) BETWEEN @FechaDesde AND @FechaHasta
END
GO

-- =============================================
-- SP: sp_ObtenerTarifaVigente
-- Descripcion: Obtiene la tarifa vigente para un motivo
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ObtenerTarifaVigente')
    DROP PROCEDURE sp_ObtenerTarifaVigente
GO

CREATE PROCEDURE sp_ObtenerTarifaVigente
    @IdMotivo INT,
    @Fecha DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Fecha IS NULL
        SET @Fecha = CAST(GETDATE() AS DATE)

    SELECT TOP 1
        id_tarifa,
        id_motivo,
        monto,
        desde,
        hasta
    FROM Tarifas
    WHERE id_motivo = @IdMotivo
      AND activo = 1
      AND @Fecha BETWEEN desde AND hasta
    ORDER BY id_tarifa DESC
END
GO

-- =============================================
-- SP: sp_ListarMotivos
-- Descripcion: Lista todos los motivos activos
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ListarMotivos')
    DROP PROCEDURE sp_ListarMotivos
GO

CREATE PROCEDURE sp_ListarMotivos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id_motivo, descripcion
    FROM Motivo
    WHERE activo = 1
    ORDER BY id_motivo
END
GO

-- =============================================
-- SP: sp_ListarMediosPago
-- Descripcion: Lista todos los medios de pago activos
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ListarMediosPago')
    DROP PROCEDURE sp_ListarMediosPago
GO

CREATE PROCEDURE sp_ListarMediosPago
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        mp.id_medio,
        mp.descripcion,
        mp.id_tarjeta,
        tt.descripcion as descripcion_tarjeta
    FROM Medio_Pago mp
    LEFT JOIN Tipo_Tarjeta tt ON mp.id_tarjeta = tt.id_tarjeta
    WHERE mp.activo = 1
    ORDER BY mp.id_medio
END
GO

-- =============================================
-- SP: sp_ListarTiposTarjeta
-- Descripcion: Lista todos los tipos de tarjeta
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ListarTiposTarjeta')
    DROP PROCEDURE sp_ListarTiposTarjeta
GO

CREATE PROCEDURE sp_ListarTiposTarjeta
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id_tarjeta, descripcion
    FROM Tipo_Tarjeta
    ORDER BY id_tarjeta
END
GO

-- =============================================
-- ABM TARIFAS
-- =============================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ListarTarifas')
    DROP PROCEDURE sp_ListarTarifas
GO

CREATE PROCEDURE sp_ListarTarifas
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.id_tarifa,
        t.id_motivo,
        m.descripcion as motivo_descripcion,
        t.monto,
        t.desde,
        t.hasta,
        t.activo
    FROM Tarifas t
    INNER JOIN Motivo m ON t.id_motivo = m.id_motivo
    ORDER BY t.id_tarifa DESC
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertarTarifa')
    DROP PROCEDURE sp_InsertarTarifa
GO

CREATE PROCEDURE sp_InsertarTarifa
    @IdMotivo INT,
    @Monto DECIMAL(18,2),
    @Desde DATE,
    @Hasta DATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Tarifas (id_motivo, monto, desde, hasta, activo)
    VALUES (@IdMotivo, @Monto, @Desde, @Hasta, 1)

    SELECT SCOPE_IDENTITY() as id_tarifa
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ActualizarTarifa')
    DROP PROCEDURE sp_ActualizarTarifa
GO

CREATE PROCEDURE sp_ActualizarTarifa
    @IdTarifa INT,
    @IdMotivo INT,
    @Monto DECIMAL(18,2),
    @Desde DATE,
    @Hasta DATE,
    @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Tarifas
    SET id_motivo = @IdMotivo,
        monto = @Monto,
        desde = @Desde,
        hasta = @Hasta,
        activo = @Activo
    WHERE id_tarifa = @IdTarifa
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_EliminarTarifa')
    DROP PROCEDURE sp_EliminarTarifa
GO

CREATE PROCEDURE sp_EliminarTarifa
    @IdTarifa INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Baja logica
    UPDATE Tarifas
    SET activo = 0
    WHERE id_tarifa = @IdTarifa
END
GO

-- =============================================
-- ABM MOTIVOS
-- =============================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ListarMotivosCompleto')
    DROP PROCEDURE sp_ListarMotivosCompleto
GO

CREATE PROCEDURE sp_ListarMotivosCompleto
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id_motivo, descripcion, activo
    FROM Motivo
    ORDER BY id_motivo
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertarMotivo')
    DROP PROCEDURE sp_InsertarMotivo
GO

CREATE PROCEDURE sp_InsertarMotivo
    @Descripcion VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Motivo (descripcion, activo)
    VALUES (@Descripcion, 1)

    SELECT SCOPE_IDENTITY() as id_motivo
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ActualizarMotivo')
    DROP PROCEDURE sp_ActualizarMotivo
GO

CREATE PROCEDURE sp_ActualizarMotivo
    @IdMotivo INT,
    @Descripcion VARCHAR(100),
    @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Motivo
    SET descripcion = @Descripcion,
        activo = @Activo
    WHERE id_motivo = @IdMotivo
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_EliminarMotivo')
    DROP PROCEDURE sp_EliminarMotivo
GO

CREATE PROCEDURE sp_EliminarMotivo
    @IdMotivo INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Baja logica
    UPDATE Motivo
    SET activo = 0
    WHERE id_motivo = @IdMotivo
END
GO

-- =============================================
-- ABM MEDIOS DE PAGO
-- =============================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ListarMediosPagoCompleto')
    DROP PROCEDURE sp_ListarMediosPagoCompleto
GO

CREATE PROCEDURE sp_ListarMediosPagoCompleto
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        mp.id_medio,
        mp.descripcion,
        mp.id_tarjeta,
        tt.descripcion as descripcion_tarjeta,
        mp.activo
    FROM Medio_Pago mp
    LEFT JOIN Tipo_Tarjeta tt ON mp.id_tarjeta = tt.id_tarjeta
    ORDER BY mp.id_medio
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertarMedioPago')
    DROP PROCEDURE sp_InsertarMedioPago
GO

CREATE PROCEDURE sp_InsertarMedioPago
    @Descripcion VARCHAR(100),
    @IdTarjeta INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Medio_Pago (descripcion, id_tarjeta, activo)
    VALUES (@Descripcion, @IdTarjeta, 1)

    SELECT SCOPE_IDENTITY() as id_medio
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ActualizarMedioPago')
    DROP PROCEDURE sp_ActualizarMedioPago
GO

CREATE PROCEDURE sp_ActualizarMedioPago
    @IdMedio INT,
    @Descripcion VARCHAR(100),
    @IdTarjeta INT = NULL,
    @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Medio_Pago
    SET descripcion = @Descripcion,
        id_tarjeta = @IdTarjeta,
        activo = @Activo
    WHERE id_medio = @IdMedio
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_EliminarMedioPago')
    DROP PROCEDURE sp_EliminarMedioPago
GO

CREATE PROCEDURE sp_EliminarMedioPago
    @IdMedio INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Baja logica
    UPDATE Medio_Pago
    SET activo = 0
    WHERE id_medio = @IdMedio
END
GO

-- =============================================
-- SP: sp_ContarInvitadosPorAfiliado
-- Descripcion: Cuenta invitados registrados para un afiliado en una fecha
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ContarInvitadosPorAfiliado')
    DROP PROCEDURE sp_ContarInvitadosPorAfiliado
GO

CREATE PROCEDURE sp_ContarInvitadosPorAfiliado
    @IdAfiliado INT,
    @Fecha DATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Contar invitados (tipo_persona = 2) asociados al afiliado en la misma transaccion del dia
    SELECT COUNT(*) as CantidadInvitados
    FROM Transacciones t1
    WHERE t1.tipo_persona = 2  -- Invitado
      AND CAST(t1.fecha AS DATE) = @Fecha
      AND t1.id_transaccion IN (
          SELECT DISTINCT t2.id_transaccion
          FROM Transacciones t2
          WHERE t2.id_persona = @IdAfiliado
            AND t2.tipo_persona = 1  -- Afiliado
            AND CAST(t2.fecha AS DATE) = @Fecha
      )
END
GO

PRINT 'Todos los Stored Procedures han sido creados exitosamente.'
GO
