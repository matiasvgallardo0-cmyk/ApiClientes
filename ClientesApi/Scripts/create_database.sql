IF DB_ID('ClientesDb') IS NULL
BEGIN
    CREATE DATABASE ClientesDb;
END
GO

USE ClientesDb;
GO

IF OBJECT_ID('dbo.Clientes', 'U') IS NOT NULL DROP TABLE dbo.Clientes;
IF OBJECT_ID('dbo.Paises', 'U') IS NOT NULL DROP TABLE dbo.Paises;
GO

CREATE TABLE dbo.Paises (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    IsoCode NVARCHAR(10) NULL
);

CREATE TABLE dbo.Clientes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(200) NOT NULL,
    Telefono NVARCHAR(32) NOT NULL,
    PaisId INT NOT NULL,
    CONSTRAINT FK_Clientes_Paises FOREIGN KEY (PaisId) REFERENCES dbo.Paises(Id)
);

INSERT INTO dbo.Paises (Nombre, IsoCode) VALUES
('Chile', 'CL'), ('Argentina', 'AR'), ('Perú', 'PE'), ('México', 'MX'), ('España', 'ES');

INSERT INTO dbo.Clientes (Nombre, Telefono, PaisId) VALUES
('Ana Torres',  '+56912345678', 1),
('Luis García', '+54911223344', 2),
('Carla Pérez', '+51999888777', 3),
('Juan Soto',   '+525511223344', 4),
('María Ruiz',  '+34111222333', 5),
('Pedro Silva', '+56987654321', 1),
('Lucía Ríos',  '+549114445566', 2),
('César Díaz',  '+51999111222', 3),
('Marta Gil',   '+34999888777', 5),
('Diego Luna',  '+525566778899', 4),
('Sofía León',  '+56911112222', 1),
('Bruno Paz',   '+549117778888', 2);

IF OBJECT_ID('dbo.sp_GetClientesPaged', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetClientesPaged;
GO

CREATE PROCEDURE dbo.sp_GetClientesPaged
    @Page INT = 1,
    @PageSize INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Page < 1) SET @Page = 1;
    IF (@PageSize < 1) SET @PageSize = 10;

    ;WITH CTE AS (
        SELECT c.Id, c.Nombre, c.Telefono, p.Nombre AS Pais
        FROM dbo.Clientes c
        INNER JOIN dbo.Paises p ON p.Id = c.PaisId
    )
    SELECT Id, Nombre, Telefono, Pais
    FROM CTE
    ORDER BY Id
    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    SELECT COUNT(*) AS TotalCount FROM dbo.Clientes;
END
GO