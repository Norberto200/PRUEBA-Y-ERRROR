/*
-------------------------------------------------------------------------------
-- ARQUITECTURA DE BASE DE DATOS: UTM MARKET
-- ROL: Senior Database Architect
-- MOTOR: Microsoft SQL Server 2022 Express
-- DESCRIPCIÓN: Script DDL idempotente para la creación de la estructura base.
--              Incluye optimización de tipos de datos y restricciones de integridad.
-------------------------------------------------------------------------------
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Nota: Asegúrese de que la base de datos [utm_market] esté seleccionada.
-- USE [utm_market];
-- GO

PRINT 'Iniciando creación de estructura de base de datos...';

-------------------------------------------------------------------------------
-- 1. TABLA: Producto
-- Almacena el catálogo de productos con control de SKU y stock.
-------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100)     NOT NULL,
        [SKU]        VARCHAR(20)       NOT NULL,
        [Marca]      NVARCHAR(50)      NULL,
        [Precio]     DECIMAL(19,4)     NOT NULL,
        [Stock]      INT               NOT NULL,
        
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock]  CHECK ([Stock] >= 0)
    );
    PRINT 'OK: Tabla [Producto] creada.';
END
ELSE
BEGIN
    PRINT 'INFO: La tabla [Producto] ya existe.';
END
GO

-------------------------------------------------------------------------------
-- 2. TABLA: Venta
-- Encabezado de la transacción comercial.
-------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID]        INT IDENTITY(1,1) NOT NULL,
        [Folio]          VARCHAR(20)       NOT NULL,
        [FechaVenta]     DATETIME          NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT               NOT NULL,
        [TotalVenta]     DECIMAL(19,4)     NOT NULL,
        [Estatus]        TINYINT           NOT NULL, 
        
        /* 
           Estatus enumeración:
           1: Pendiente
           2: Completada
           3: Cancelada
        */

        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3)),
        CONSTRAINT [CK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0),
        CONSTRAINT [CK_Venta_TotalArticulos] CHECK ([TotalArticulos] >= 0)
    );
    PRINT 'OK: Tabla [Venta] creada.';
END
ELSE
BEGIN
    PRINT 'INFO: La tabla [Venta] ya existe.';
END
GO

-------------------------------------------------------------------------------
-- 3. TABLA: DetalleVenta
-- Relación N:N entre Productos y Ventas con desglose de importes.
-------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT               NOT NULL,
        [ProductoID]     INT               NOT NULL,
        [PrecioUnitario] DECIMAL(19,4)     NOT NULL,
        [Cantidad]       INT               NOT NULL,
        [TotalDetalle]   DECIMAL(19,4)     NOT NULL,
        
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) 
            REFERENCES [dbo].[Venta] ([VentaID]),
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) 
            REFERENCES [dbo].[Producto] ([ProductoID]),
        CONSTRAINT [CK_DetalleVenta_PrecioUnitario] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CK_DetalleVenta_Cantidad]       CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_TotalDetalle]   CHECK ([TotalDetalle] >= 0)
    );
    PRINT 'OK: Tabla [DetalleVenta] creada.';
END
ELSE
BEGIN
    PRINT 'INFO: La tabla [DetalleVenta] ya existe.';
END
GO

PRINT 'Proceso de creación finalizado.';
