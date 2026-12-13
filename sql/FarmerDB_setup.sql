/* =============================================================
   AgriConnect - Farmer Service database
   Database : AgriConnect_FarmerDB
   Tables   : Farmers, FarmerRequests, CropListings, Orders
   Matches  : FarmerService/Models + Shanthosh's original FarmerDB.sql
              (same columns, sizes and foreign keys)
   Safe to run more than once (creates only what is missing).
   Run in SSMS on .\SQLEXPRESS, press F5 (Execute).
   ============================================================= */

IF DB_ID(N'AgriConnect_FarmerDB') IS NULL
    CREATE DATABASE AgriConnect_FarmerDB;
GO

USE AgriConnect_FarmerDB;
GO

/* ---------- 1. Farmers ---------- */
IF OBJECT_ID(N'dbo.Farmers', N'U') IS NULL
CREATE TABLE dbo.Farmers
(
    FarmerId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Farmers PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(150) NOT NULL CONSTRAINT UQ_Farmers_Email UNIQUE,
    PhoneNumber   NVARCHAR(20)  NOT NULL,
    PasswordHash  NVARCHAR(255) NOT NULL,
    Address       NVARCHAR(250) NULL,
    CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_Farmers_CreatedAt DEFAULT SYSDATETIME()
);
GO

/* ---------- 2. FarmerRequests (supply requests) ---------- */
IF OBJECT_ID(N'dbo.FarmerRequests', N'U') IS NULL
CREATE TABLE dbo.FarmerRequests
(
    RequestId         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FarmerRequests PRIMARY KEY,
    FarmerId          INT           NOT NULL CONSTRAINT FK_FarmerRequests_Farmers REFERENCES dbo.Farmers(FarmerId),
    Quantity          INT           NOT NULL,
    Unit              NVARCHAR(50)  NOT NULL,
    ItemName          NVARCHAR(150) NOT NULL,
    DeliveryLocation  NVARCHAR(250) NOT NULL,
    PreferredDate     DATE          NOT NULL,
    Status            NVARCHAR(30)  NOT NULL CONSTRAINT DF_FarmerRequests_Status DEFAULT N'Pending',
    CreatedAt         DATETIME2     NOT NULL CONSTRAINT DF_FarmerRequests_CreatedAt DEFAULT SYSDATETIME()
);
GO

/* ---------- 3. CropListings ---------- */
IF OBJECT_ID(N'dbo.CropListings', N'U') IS NULL
CREATE TABLE dbo.CropListings
(
    CropListingId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CropListings PRIMARY KEY,
    FarmerId       INT            NOT NULL CONSTRAINT FK_CropListings_Farmers REFERENCES dbo.Farmers(FarmerId),
    CropName       NVARCHAR(150)  NOT NULL,
    Quantity       INT            NOT NULL,
    Unit           NVARCHAR(50)   NOT NULL,
    Location       NVARCHAR(250)  NOT NULL,
    PricePerUnit   DECIMAL(10,2)  NOT NULL,
    Description    NVARCHAR(500)  NULL,
    ListedDate     DATETIME2      NOT NULL CONSTRAINT DF_CropListings_ListedDate DEFAULT SYSDATETIME()
);
GO

/* ---------- 4. Orders ---------- */
IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
CREATE TABLE dbo.Orders
(
    OrderId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    FarmerId         INT            NOT NULL,
    RequestId        INT            NOT NULL CONSTRAINT FK_Orders_FarmerRequests REFERENCES dbo.FarmerRequests(RequestId),
    OrderDate        DATETIME2      NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT SYSDATETIME(),
    TotalAmount      DECIMAL(10,2)  NOT NULL,
    OrderStatus      NVARCHAR(30)   NOT NULL CONSTRAINT DF_Orders_OrderStatus DEFAULT N'Pending',
    DeliveryAddress  NVARCHAR(250)  NOT NULL
);
GO

/* ---------- 5. Indexes for "my requests / my crops / my orders" ---------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_FarmerRequests_FarmerId')
    CREATE INDEX IX_FarmerRequests_FarmerId ON dbo.FarmerRequests(FarmerId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CropListings_FarmerId')
    CREATE INDEX IX_CropListings_FarmerId ON dbo.CropListings(FarmerId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Orders_FarmerId')
    CREATE INDEX IX_Orders_FarmerId ON dbo.Orders(FarmerId);
GO

/* ---------- 6. Copy farmer accounts from the Admin service ----------
   Users log in through the Admin service, so the session's userId is
   the Admin Users.Id. The Farmer service checks that this id exists in
   Farmers before saving a request or crop ("Farmer not found").
   This copies every Farmer user with the SAME id. Run this part again
   after registering new farmers.                                      */
IF DB_ID(N'AgriConnect_AdminDB') IS NOT NULL
BEGIN
    SET IDENTITY_INSERT dbo.Farmers ON;

    INSERT INTO dbo.Farmers (FarmerId, FullName, Email, PhoneNumber, PasswordHash, Address, CreatedAt)
    SELECT u.Id, u.Name, u.Email, N'', N'', NULL, u.CreatedAt
    FROM AgriConnect_AdminDB.dbo.Users AS u
    WHERE LOWER(u.Role) = N'farmer'
      AND NOT EXISTS (SELECT 1 FROM dbo.Farmers f WHERE f.FarmerId = u.Id OR f.Email = u.Email);

    SET IDENTITY_INSERT dbo.Farmers OFF;
END
GO

/* ---------- 7. Check ---------- */
SELECT 'Farmers' AS TableName, COUNT(*) AS [Rows] FROM dbo.Farmers
UNION ALL SELECT 'FarmerRequests', COUNT(*) FROM dbo.FarmerRequests
UNION ALL SELECT 'CropListings',   COUNT(*) FROM dbo.CropListings
UNION ALL SELECT 'Orders',         COUNT(*) FROM dbo.Orders;
GO
