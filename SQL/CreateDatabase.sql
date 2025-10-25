USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'FerreteriaAmericana_TSS')
BEGIN
    CREATE DATABASE FerreteriaAmericana_TSS;
END
GO

USE FerreteriaAmericana_TSS;
GO

IF OBJECT_ID('dbo.Encabezado', 'U') IS NOT NULL
    DROP TABLE dbo.Encabezado;
GO

CREATE TABLE dbo.Encabezado (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TipoRegistro CHAR(1) NOT NULL DEFAULT 'E',
    RNCEmpresa VARCHAR(11) NOT NULL,
    FechaProceso DATE NOT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CHK_TipoRegistro_E CHECK (TipoRegistro = 'E')
);
GO

-- Tabla de Detalle (Información de empleados y movimientos)
IF OBJECT_ID('dbo.Detalle', 'U') IS NOT NULL
    DROP TABLE dbo.Detalle;
GO

CREATE TABLE dbo.Detalle (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EncabezadoId INT NOT NULL,
    TipoRegistro CHAR(1) NOT NULL DEFAULT 'D',
    Cedula VARCHAR(11) NOT NULL,
    Empleado VARCHAR(10) NOT NULL,
    SalarioCotizable DECIMAL(10,2) NOT NULL,
    AFP VARCHAR(10) NOT NULL,
    ARS VARCHAR(10) NOT NULL,
    TipoMovimiento CHAR(1) NOT NULL,
    FechaMovimiento DATE NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Detalle_Encabezado FOREIGN KEY (EncabezadoId) REFERENCES dbo.Encabezado(Id) ON DELETE CASCADE,
    CONSTRAINT CHK_TipoRegistro_D CHECK (TipoRegistro = 'D'),
    CONSTRAINT CHK_TipoMovimiento CHECK (TipoMovimiento IN ('C', 'V', 'B'))
);
GO

-- Tabla de Sumario (Resumen de totales)
IF OBJECT_ID('dbo.Sumario', 'U') IS NOT NULL
    DROP TABLE dbo.Sumario;
GO

CREATE TABLE dbo.Sumario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EncabezadoId INT NOT NULL,
    TipoRegistro CHAR(1) NOT NULL DEFAULT 'S',
    TotalEmpleados INT NOT NULL,
    TotalCotizable DECIMAL(18,2) NOT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Sumario_Encabezado FOREIGN KEY (EncabezadoId) REFERENCES dbo.Encabezado(Id) ON DELETE CASCADE,
    CONSTRAINT CHK_TipoRegistro_S CHECK (TipoRegistro = 'S')
);
GO

CREATE INDEX IX_Detalle_EncabezadoId ON dbo.Detalle(EncabezadoId);
CREATE INDEX IX_Detalle_Cedula ON dbo.Detalle(Cedula);
CREATE INDEX IX_Sumario_EncabezadoId ON dbo.Sumario(EncabezadoId);
GO
DECLARE @EncabezadoId INT;

INSERT INTO dbo.Encabezado (TipoRegistro, RNCEmpresa, FechaProceso)
VALUES ('E', '10019876543', '2025-10-09');

SET @EncabezadoId = SCOPE_IDENTITY();

INSERT INTO dbo.Detalle (EncabezadoId, TipoRegistro, Cedula, Empleado, SalarioCotizable, AFP, ARS, TipoMovimiento, FechaMovimiento)
VALUES 
    (@EncabezadoId, 'D', '00123456789', 'Juan Pérez', 25000.00, 'POPULAR', 'UNIVERSAL', 'C', NULL),
    (@EncabezadoId, 'D', '00234567890', 'María Gómez', 35000.00, 'RESERVAS', 'HUMANO', 'V', '2025-05-09'),
    (@EncabezadoId, 'D', '00345678901', 'Carlos Rodríguez', 28000.00, 'POPULAR', 'SENASA', 'B', '2025-08-09');

INSERT INTO dbo.Sumario (EncabezadoId, TipoRegistro, TotalEmpleados, TotalCotizable)
VALUES (@EncabezadoId, 'S', 3, 88000.00);
GO

IF OBJECT_ID('dbo.vw_ReporteTSS', 'V') IS NOT NULL
    DROP VIEW dbo.vw_ReporteTSS;
GO

CREATE VIEW dbo.vw_ReporteTSS AS
SELECT 
    e.Id AS EncabezadoId,
    e.TipoRegistro AS TipoRegistroEncabezado,
    e.RNCEmpresa,
    e.FechaProceso,
    d.Id AS DetalleId,
    d.TipoRegistro AS TipoRegistroDetalle,
    d.Cedula,
    d.Empleado,
    d.SalarioCotizable,
    d.AFP,
    d.ARS,
    d.TipoMovimiento,
    d.FechaMovimiento,
    s.TotalEmpleados,
    s.TotalCotizable
FROM dbo.Encabezado e
LEFT JOIN dbo.Detalle d ON e.Id = d.EncabezadoId
LEFT JOIN dbo.Sumario s ON e.Id = s.EncabezadoId;
GO

IF OBJECT_ID('dbo.sp_GetReporteTSS', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetReporteTSS;
GO

CREATE PROCEDURE dbo.sp_GetReporteTSS
    @EncabezadoId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @EncabezadoId IS NULL
    BEGIN
        SELECT TOP 1 
            Id,
            TipoRegistro,
            RNCEmpresa,
            FechaProceso,
            FechaCreacion
        FROM dbo.Encabezado
        ORDER BY FechaProceso DESC;
        
        SELECT @EncabezadoId = Id FROM (
            SELECT TOP 1 Id FROM dbo.Encabezado ORDER BY FechaProceso DESC
        ) AS LastEncabezado;
    END
    ELSE
    BEGIN
        SELECT 
            Id,
            TipoRegistro,
            RNCEmpresa,
            FechaProceso,
            FechaCreacion
        FROM dbo.Encabezado
        WHERE Id = @EncabezadoId;
    END

    SELECT 
        Id,
        EncabezadoId,
        TipoRegistro,
        Cedula,
        Empleado,
        SalarioCotizable,
        AFP,
        ARS,
        TipoMovimiento,
        FechaMovimiento,
        FechaCreacion
    FROM dbo.Detalle
    WHERE EncabezadoId = @EncabezadoId;

    SELECT 
        Id,
        EncabezadoId,
        TipoRegistro,
        TotalEmpleados,
        TotalCotizable,
        FechaCreacion
    FROM dbo.Sumario
    WHERE EncabezadoId = @EncabezadoId;
END
GO