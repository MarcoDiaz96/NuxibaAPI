/* scripts/init.sql
   Inicializa la base NuxibaDB con tablas y datos de ejemplo para la evaluación Nuxiba.
   Uso: ejecutar en SQL Server (docker/host) con sqlcmd o herramientas equivalentes.
*/

/* Eliminar DB si existe (para ejecuciones repetidas en dev) */
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'NuxibaDB')
BEGIN
    ALTER DATABASE NuxibaDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE NuxibaDB;
END
GO

/* Crear base de datos */
CREATE DATABASE NuxibaDB;
GO

USE NuxibaDB;
GO

/* TABLA: ccRIACat_Areas */
IF OBJECT_ID('dbo.ccRIACat_Areas', 'U') IS NOT NULL DROP TABLE dbo.ccRIACat_Areas;
GO

CREATE TABLE dbo.ccRIACat_Areas (
    IDArea INT IDENTITY(1,1) PRIMARY KEY,
    AreaName NVARCHAR(200) NOT NULL,
    StatusArea INT NULL,
    CreateDate DATETIME NULL
);
GO

/* TABLA: ccUsers */
IF OBJECT_ID('dbo.ccUsers', 'U') IS NOT NULL DROP TABLE dbo.ccUsers;
GO

CREATE TABLE dbo.ccUsers (
    User_id INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(100) NOT NULL,
    Nombres NVARCHAR(100) NULL,
    ApellidoPaterno NVARCHAR(100) NULL,
    ApellidoMaterno NVARCHAR(100) NULL,
    Password NVARCHAR(200) NULL,
    TipoUser_id INT NULL,
    Status INT NULL,
    fCreate DATETIME NULL,
    IDArea INT NULL,
    LastLoginAttempt DATETIME NULL,
    CONSTRAINT FK_ccUsers_Areas FOREIGN KEY (IDArea) REFERENCES dbo.ccRIACat_Areas(IDArea)
);
GO

/* TABLA: ccloglogin */
IF OBJECT_ID('dbo.ccloglogin', 'U') IS NOT NULL DROP TABLE dbo.ccloglogin;
GO

CREATE TABLE dbo.ccloglogin (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    User_id INT NOT NULL,
    Extension INT NOT NULL,
    TipoMov INT NOT NULL, /* 1 = login, 0 = logout */
    Fecha DATETIME NOT NULL,
    CONSTRAINT FK_ccloglogin_Users FOREIGN KEY (User_id) REFERENCES dbo.ccUsers(User_id)
);
GO

/* Insertar áreas de ejemplo */
INSERT INTO dbo.ccRIACat_Areas (AreaName, StatusArea, CreateDate) VALUES
('Default', 1, '2021-09-03 17:32:30'),
('BBVA', 1, '2022-10-03 17:32:30'),
('Banamex', 1, '2024-09-30 17:32:30');
GO

/* Insertar usuarios de ejemplo con IDs explícitos (IDENTITY_INSERT para control de IDs) */
SET IDENTITY_INSERT dbo.ccUsers ON;

INSERT INTO dbo.ccUsers (User_id, Login, Nombres, ApellidoPaterno, ApellidoMaterno, Password, TipoUser_id, Status, fCreate, IDArea, LastLoginAttempt)
VALUES
(1, 'administrator', 'Admin', 'administrator', '', '55BEA0B8D7682CEB26F9140FAF9A69CD', 2, 1, '2009-06-19 17:46:00', 1, '2024-10-03 13:28:50'),
(2, 'adriAdmin', 'Adri', 'adriAdmin', 'adriAdmin', '0CC175B9C0F1B6A831C399E269772661', 2, 2, '2024-06-04 12:55:00', 1, '2024-06-04 12:54:49'),
(70, 'user70', 'Usuario', 'Setenta', '', 'DUMMYHASH70', 1, 1, '2023-01-01 00:00:00', 1, NULL),
(90, 'user90', 'Usuario', 'Noventa', '', 'DUMMYHASH90', 1, 1, '2023-01-01 00:00:00', 2, NULL),
(92, 'user92', 'Usuario', 'NoventaDos', '', 'DUMMYHASH92', 1, 1, '2023-01-01 00:00:00', 2, NULL);

SET IDENTITY_INSERT dbo.ccUsers OFF;
GO

/* Insertar registros de ccloglogin (ejemplos) */
/* Ejemplos originales proporcionados y algunos adicionales para pruebas */
INSERT INTO dbo.ccloglogin (User_id, Extension, TipoMov, Fecha) VALUES
(70, -8, 1, '2023-01-05 18:02:44'),
(70, 9, 0, '2023-01-06 16:32:30'),
(70, -7, 1, '2023-01-07 21:13:27'),

(70, -7, 0, '2023-01-08 02:10:00'), /* ejemplo logout emparejado */
(70, 10, 1, '2023-02-01 08:00:00'),
(70, 10, 0, '2023-02-01 16:00:00'),

(90, 100, 1, '2023-06-10 09:00:00'),
(90, 100, 0, '2023-06-10 17:00:00'),

(92, 200, 1, '2023-07-15 08:30:00'),
(92, 200, 0, '2023-07-15 12:45:00');

-- Agregar algunos registros para users admin / adriAdmin para probar CSV y consultas
INSERT INTO dbo.ccloglogin (User_id, Extension, TipoMov, Fecha) VALUES
(1, 101, 1, '2024-10-03 08:00:00'),
(1, 101, 0, '2024-10-03 17:00:00'),
(2, 102, 1, '2024-06-04 08:30:00'),
(2, 102, 0, '2024-06-04 12:30:00');

GO

/* Índices recomendados para rendimiento (opcionales) */
CREATE INDEX IX_ccloglogin_UserId_Fecha ON dbo.ccloglogin(User_id, Fecha);
GO

/* Comprobación rápida: mostrar recuento de registros insertados */
PRINT 'Inicialización completada. Resumen:';
PRINT 'Áreas:';
SELECT COUNT(*) AS AreasCount FROM dbo.ccRIACat_Areas;
PRINT 'Usuarios:';
SELECT COUNT(*) AS UsersCount FROM dbo.ccUsers;
PRINT 'Logins:';
SELECT COUNT(*) AS LoginsCount FROM dbo.ccloglogin;
GO
