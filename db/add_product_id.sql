USE [BikeShop];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'dbo.Products', N'ProductId') IS NULL
BEGIN
    ALTER TABLE dbo.Products ADD ProductId int NULL;
    EXEC(N';WITH Numbered AS (
        SELECT ProductId, ROW_NUMBER() OVER (ORDER BY Article) AS NewId
        FROM dbo.Products WITH (TABLOCKX)
    )
    UPDATE Numbered SET ProductId = NewId;');
    EXEC(N'ALTER TABLE dbo.Products ALTER COLUMN ProductId int NOT NULL;');
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Products') AND name = N'UX_Products_ProductId')
    EXEC(N'CREATE UNIQUE INDEX UX_Products_ProductId ON dbo.Products(ProductId);');
COMMIT TRANSACTION;
GO
