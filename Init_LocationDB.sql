USE master;
GO

IF DB_ID('LocationDB') IS NULL
BEGIN
    CREATE DATABASE LocationDB;
    PRINT 'Database LocationDB created.';
END
ELSE
BEGIN
    PRINT 'Database LocationDB already exists.';
END
GO

USE LocationDB;
GO

-- Table Clients
IF OBJECT_ID('Clients') IS NULL 
BEGIN
    CREATE TABLE Clients(
        Id INT IDENTITY PRIMARY KEY,
        Nom NVARCHAR(100),
        Email NVARCHAR(100)
    );
    PRINT 'Table Clients created.';
END
GO

-- Table Vehicules
IF OBJECT_ID('Vehicules') IS NULL 
BEGIN
    CREATE TABLE Vehicules(
        Id INT IDENTITY PRIMARY KEY,
        Marque NVARCHAR(100),
        Modele NVARCHAR(100),
        Disponible BIT
    );
    PRINT 'Table Vehicules created.';
END
GO

-- MIGRATION: Ajout colonne Photo si pas existe
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Vehicules' AND COLUMN_NAME = 'Photo')
BEGIN
    ALTER TABLE Vehicules ADD Photo NVARCHAR(255);
    PRINT 'Column Photo added to Vehicules.';
END
GO

-- MIGRATION: Ajout colonne TarifJournalier si pas existe
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Vehicules' AND COLUMN_NAME = 'TarifJournalier')
BEGIN
    ALTER TABLE Vehicules ADD TarifJournalier DECIMAL(18,2) DEFAULT 0;
    PRINT 'Column TarifJournalier added to Vehicules.';
END
GO

-- Table Locations
IF OBJECT_ID('Locations') IS NULL 
BEGIN
    CREATE TABLE Locations(
        Id INT IDENTITY PRIMARY KEY,
        ClientId INT FOREIGN KEY REFERENCES Clients(Id),
        VehiculeId INT FOREIGN KEY REFERENCES Vehicules(Id),
        DateLocation DATETIME
    );
    PRINT 'Table Locations created.';
END
GO
