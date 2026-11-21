USE [AgriConnect_AdminDB];
DROP USER IF EXISTS [agriconnect];
CREATE USER [agriconnect] FOR LOGIN [agriconnect];
ALTER ROLE [db_owner] ADD MEMBER [agriconnect];
GO
USE [AgriConnect_OfficerDB];
DROP USER IF EXISTS [agriconnect];
CREATE USER [agriconnect] FOR LOGIN [agriconnect];
ALTER ROLE [db_owner] ADD MEMBER [agriconnect];
GO