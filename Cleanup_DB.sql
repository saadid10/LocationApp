USE master;
GO

-- 1. Try to attach the orphaned files with a temp name to register them
BEGIN TRY
    CREATE DATABASE LocationDB_Temp ON 
    (FILENAME = 'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\LocationDB.mdf'),
    (FILENAME = 'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\LocationDB_log.ldf')
    FOR ATTACH;
    PRINT 'Attached orphaned files as LocationDB_Temp.';
END TRY
BEGIN CATCH
    PRINT 'Could not attach files (might be in use or permissions issue). Error: ' + ERROR_MESSAGE();
END CATCH
GO

-- 2. Drop the temp database to remove the files
IF DB_ID('LocationDB_Temp') IS NOT NULL
BEGIN
    DROP DATABASE LocationDB_Temp;
    PRINT 'Dropped LocationDB_Temp and removed files.';
END
GO

-- 3. Also check if LocationDB itself is lingering
IF DB_ID('LocationDB') IS NOT NULL
BEGIN
    DROP DATABASE LocationDB;
    PRINT 'Dropped LocationDB.';
END
GO
