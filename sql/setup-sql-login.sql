-- Run in SSMS (connected with Windows Authentication) after enabling Mixed Mode.
USE [master];
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'agriconnect_app')
    CREATE LOGIN [agriconnect_app] WITH PASSWORD = 'Agri@Sql2026', CHECK_POLICY = OFF;

-- allows EF Core migrations to create each service database
ALTER SERVER ROLE [dbcreator] ADD MEMBER [agriconnect_app];
GO

-- existing databases created earlier with Windows Authentication
DECLARE @db sysname, @sql nvarchar(max);
DECLARE c CURSOR FOR SELECT name FROM sys.databases WHERE name LIKE 'AgriConnect[_]%';
OPEN c; FETCH NEXT FROM c INTO @db;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'USE ' + QUOTENAME(@db) + N';
        IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = ''agriconnect_app'')
            CREATE USER [agriconnect_app] FOR LOGIN [agriconnect_app];
        ALTER ROLE [db_owner] ADD MEMBER [agriconnect_app];';
    EXEC (@sql);
    FETCH NEXT FROM c INTO @db;
END
CLOSE c; DEALLOCATE c;
