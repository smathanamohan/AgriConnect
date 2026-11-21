USE [master];
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'agriconnect')
    CREATE LOGIN [agriconnect] WITH PASSWORD = 'icbt', CHECK_POLICY = OFF;
ELSE
    ALTER LOGIN [agriconnect] WITH PASSWORD = 'icbt', CHECK_POLICY = OFF;
ALTER LOGIN [agriconnect] ENABLE;
ALTER SERVER ROLE [dbcreator] ADD MEMBER [agriconnect];
GO

DECLARE @db sysname, @sql nvarchar(max);
DECLARE c CURSOR FOR SELECT name FROM sys.databases WHERE name LIKE 'AgriConnect[_]%';
OPEN c; FETCH NEXT FROM c INTO @db;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'USE ' + QUOTENAME(@db) + N';
        IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = ''agriconnect'')
            CREATE USER [agriconnect] FOR LOGIN [agriconnect];
        ALTER ROLE [db_owner] ADD MEMBER [agriconnect];';
    EXEC (@sql);
    FETCH NEXT FROM c INTO @db;
END
CLOSE c; DEALLOCATE c;