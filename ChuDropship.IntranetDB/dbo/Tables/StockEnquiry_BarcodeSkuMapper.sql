CREATE TABLE [dbo].[StockEnquiry_BarcodeSkuMapper]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Sku] CHAR(11) NOT NULL,
    [Barcode] VARCHAR(20) NOT NULL,
)
