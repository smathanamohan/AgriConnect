/* =============================================================
   AgriConnect - remove old test verifications from the Officer DB
   Why: the Supplier database was recreated, so its quotation ids
        start from 1 again. The Officer DB still holds old test
        records with the same ids, which blocks new quotations.
   What: deletes Officer verifications that do NOT match a real
         quotation in the Supplier DB (same id, request and price).
   Works with either Supplier DB name:
         AgriConnectSupplierDB or AgriConnect_SupplierDB.
   After running: Supplier -> Quotations -> press "Resend".
   ============================================================= */

USE AgriConnect_OfficerDB;
GO

DECLARE @supplierDb sysname =
    CASE
        WHEN OBJECT_ID(N'AgriConnectSupplierDB.dbo.Quotations') IS NOT NULL THEN N'AgriConnectSupplierDB'
        WHEN OBJECT_ID(N'AgriConnect_SupplierDB.dbo.Quotations') IS NOT NULL THEN N'AgriConnect_SupplierDB'
    END;

IF @supplierDb IS NULL
BEGIN
    PRINT 'No Supplier database with a Quotations table was found. Start SupplierService once (F5), then run this again.';
    RETURN;
END

PRINT 'Using Supplier database: ' + @supplierDb;

DECLARE @match nvarchar(max) = N'
    NOT EXISTS (
        SELECT 1 FROM ' + QUOTENAME(@supplierDb) + N'.dbo.Quotations AS q
        WHERE q.QuotationId = v.QuotationId
          AND q.RequestId   = v.RequestId
          AND q.Price       = v.TotalPrice)';

-- 1. Preview what will be removed
EXEC (N'SELECT v.Id, v.QuotationId, v.RequestId, v.ItemName, v.TotalPrice, v.Status, v.CreatedAt
        FROM dbo.Verifications AS v WHERE' + @match);

-- 2. Remove them
EXEC (N'DELETE v FROM dbo.Verifications AS v WHERE' + @match);

SELECT COUNT(*) AS VerificationsLeft FROM dbo.Verifications;
GO
