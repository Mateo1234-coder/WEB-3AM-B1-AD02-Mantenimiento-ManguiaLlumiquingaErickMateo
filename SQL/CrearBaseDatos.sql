
IF DB_ID('TallerMecanicoAD02') IS NULL
    CREATE DATABASE TallerMecanicoAD02;
GO
USE TallerMecanicoAD02;
GO

IF OBJECT_ID('dbo.Vehiculos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Placa NVARCHAR(10) NOT NULL UNIQUE,
        Marca NVARCHAR(40) NOT NULL,
        Modelo NVARCHAR(50) NOT NULL,
        Anio SMALLINT NOT NULL CHECK (Anio BETWEEN 1950 AND 2100),
        Kilometraje INT NOT NULL CHECK (Kilometraje >= 0)
    );
END;

IF OBJECT_ID('dbo.TiposMantenimiento', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposMantenimiento (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(60) NOT NULL UNIQUE,
        Descripcion NVARCHAR(200) NULL
    );
END;

IF OBJECT_ID('dbo.Mantenimientos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mantenimientos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        IdVehiculo INT NOT NULL,
        IdTipoMantenimiento INT NOT NULL,
        Fecha DATE NOT NULL,
        Hora TIME NOT NULL,
        Kilometraje INT NOT NULL CHECK (Kilometraje >= 0),
        Estado NVARCHAR(30) NOT NULL CHECK (Estado IN (N'Pendiente', N'En proceso', N'Finalizado')),
        Observaciones NVARCHAR(500) NULL,
        CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (IdVehiculo) REFERENCES dbo.Vehiculos(Id),
        CONSTRAINT FK_Mantenimientos_Tipos FOREIGN KEY (IdTipoMantenimiento) REFERENCES dbo.TiposMantenimiento(Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'ABC123')
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES (N'ABC123', N'Toyota', N'Corolla', 2019, 52000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'PQR456')
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES (N'PQR456', N'Chevrolet', N'Spark', 2018, 68000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'XYZ789')
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES (N'XYZ789', N'Kia', N'Rio', 2021, 31000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'LMN234')
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES (N'LMN234', N'Hyundai', N'Tucson', 2020, 45000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'DEF567')
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES (N'DEF567', N'Mazda', N'3', 2017, 79000);

IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Cambio de aceite')
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Cambio de aceite', N'Reemplazo de aceite y filtro.');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Revisión de frenos')
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Revisión de frenos', N'Inspección de pastillas y discos.');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Alineación')
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Alineación', N'Alineación de dirección y ruedas.');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Revisión general')
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Revisión general', N'Inspección preventiva del vehículo.');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Cambio de batería')
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Cambio de batería', N'Revisión o reemplazo de batería.');
GO
