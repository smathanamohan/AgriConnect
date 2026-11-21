SELECT SERVERPROPERTY('IsIntegratedSecurityOnly') AS WindowsOnly,
       (SELECT COUNT(*) FROM sys.server_principals WHERE name = 'agriconnect') AS LoginExists;
