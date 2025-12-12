USE master;
GO

-- Tentative de passage en mode URGENCE pour permettre la suppression
BEGIN TRY
    ALTER DATABASE LocationDB SET EMERGENCY;
END TRY
BEGIN CATCH
    PRINT 'Could not set EMERGENCY mode (expected if DB is very corrupted)';
END CATCH
GO

-- Tentative de passage en mode UTILISATEUR UNIQUE pour tuer les connexions
BEGIN TRY
    ALTER DATABASE LocationDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
END TRY
BEGIN CATCH
    PRINT 'Could not set SINGLE_USER mode';
END CATCH
GO

-- Suppression de la base corrompue
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'LocationDB')
BEGIN
    DROP DATABASE LocationDB;
    PRINT 'Database LocationDB dropped successfully.';
END
GO
