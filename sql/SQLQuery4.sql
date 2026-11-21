USE [AgriConnect_AdminDB];
SELECT dp.name AS db_user, sp.name AS login_name, sp.is_disabled
FROM sys.database_principals dp
LEFT JOIN sys.server_principals sp ON dp.sid = sp.sid
WHERE dp.name = 'agriconnect';