USE master;
GO

-- Tuer toutes les connexions existantes
DECLARE @kill varchar(8000) = '';  
SELECT @kill = @kill + 'kill ' + CONVERT(varchar(5), session_id) + ';'  
FROM sys.dm_exec_sessions
WHERE database_id  = db_id('LocationDB')

EXEC(@kill); 
GO

-- Forcer le passage hors ligne pour libérer les fichiers
ALTER DATABASE LocationDB SET OFFLINE WITH ROLLBACK IMMEDIATE;
GO

-- Supprimer la base
DROP DATABASE LocationDB;
GO
