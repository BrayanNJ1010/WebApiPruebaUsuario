/********************************************************************
 *                    SCRIPT COMPLETO PruebaUsuariosDB
 * Objetivo: Crear la base de datos, la tabla Usuarios y el SP
 * Autor: Brayan
 * Fecha: 5/10/2025
 ********************************************************************/

/********************************************************************
 * PARTE 1: CREAR BASE DE DATOS
 ********************************************************************/
-- Cambiar a la base de datos master
USE [master]
GO

-- Crear base de datos PruebaUsuariosDB
CREATE DATABASE [PruebaUsuariosDB]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'PruebaUsuariosDB', 
  FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\PruebaUsuariosDB.mdf',
  SIZE = 8192KB, MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'PruebaUsuariosDB_log', 
  FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\PruebaUsuariosDB_log.ldf',
  SIZE = 8192KB, MAXSIZE = 2048GB, FILEGROWTH = 65536KB )
GO

-- Configuraciones básicas de la base de datos
ALTER DATABASE [PruebaUsuariosDB] SET COMPATIBILITY_LEVEL = 160
GO
ALTER DATABASE [PruebaUsuariosDB] SET RECOVERY SIMPLE
GO
ALTER DATABASE [PruebaUsuariosDB] SET MULTI_USER
GO
ALTER DATABASE [PruebaUsuariosDB] SET READ_WRITE
GO

/********************************************************************
 * PARTE 2: CREAR TABLA USUARIOS
 ********************************************************************/
-- Cambiar a la base de datos PruebaUsuariosDB
USE [PruebaUsuariosDB]
GO

-- Crear tabla Usuarios
CREATE TABLE [dbo].[Usuarios](
    [Id] [int] IDENTITY(1,1) NOT NULL,
      NOT NULL,
    [FechaNacimiento] [date] NOT NULL,
      NOT NULL,
PRIMARY KEY CLUSTERED 
(
    [Id] ASC
) ON [PRIMARY]
) ON [PRIMARY]
GO

/********************************************************************
 * PARTE 3: CREAR STORED PROCEDURE SP_Usuarios_CRUD
 ********************************************************************/
-- Stored Procedure para operaciones CRUD en la tabla Usuarios
CREATE PROCEDURE [dbo].[SP_Usuarios_CRUD]
    @Accion NVARCHAR(20),              -- Acción a realizar (INSERT, UPDATE, DELETE, SELECT, SELECTBYID)
    @Id INT = NULL,                    -- PK (solo requerido para UPDATE, DELETE, SELECTBYID)
    @Nombre NVARCHAR(100) = NULL,      -- Nombre del usuario
    @FechaNacimiento DATE = NULL,      -- Fecha de nacimiento
    @Sexo CHAR(1) = NULL               -- Sexo (M/F)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- INSERT
        IF @Accion = 'INSERT'
        BEGIN
            IF (@Nombre IS NULL OR @FechaNacimiento IS NULL OR @Sexo IS NULL)
            BEGIN
                RAISERROR('Faltan parámetros obligatorios para INSERT', 16, 1);
                RETURN;
            END
            INSERT INTO Usuarios (Nombre, FechaNacimiento, Sexo)
            VALUES (@Nombre, @FechaNacimiento, @Sexo);

            SELECT SCOPE_IDENTITY() AS NuevoId;
            RETURN;
        END

        -- UPDATE
        IF @Accion = 'UPDATE'
        BEGIN
            IF (@Id IS NULL OR @Nombre IS NULL OR @FechaNacimiento IS NULL OR @Sexo IS NULL)
            BEGIN
                RAISERROR('Faltan parámetros obligatorios para UPDATE', 16, 1);
                RETURN;
            END
            UPDATE Usuarios
            SET Nombre = @Nombre,
                FechaNacimiento = @FechaNacimiento,
                Sexo = @Sexo
            WHERE Id = @Id;

            IF @@ROWCOUNT = 0
                RAISERROR('No se encontró el usuario a actualizar', 16, 1);

            RETURN;
        END

        -- DELETE
        IF @Accion = 'DELETE'
        BEGIN
            IF (@Id IS NULL)
            BEGIN
                RAISERROR('Se requiere el Id para eliminar', 16, 1);
                RETURN;
            END
            DELETE FROM Usuarios WHERE Id = @Id;

            IF @@ROWCOUNT = 0
                RAISERROR('No se encontró el usuario a eliminar', 16, 1);

            RETURN;
        END

        -- SELECT (todos)
        IF @Accion = 'SELECT'
        BEGIN
            SELECT Id, Nombre, FechaNacimiento, Sexo
            FROM Usuarios
            ORDER BY Id DESC;
            RETURN;
        END

        -- SELECTBYID (uno solo)
        IF @Accion = 'SELECTBYID'
        BEGIN
            IF (@Id IS NULL)
            BEGIN
                RAISERROR('Se requiere el Id para consultar', 16, 1);
                RETURN;
            END
            SELECT Id, Nombre, FechaNacimiento, Sexo
            FROM Usuarios
            WHERE Id = @Id;
            RETURN;
        END

        -- Acción inválida
        RAISERROR('La acción enviada no es válida. Use INSERT, UPDATE, DELETE, SELECT, SELECTBYID.', 16, 1);
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO
