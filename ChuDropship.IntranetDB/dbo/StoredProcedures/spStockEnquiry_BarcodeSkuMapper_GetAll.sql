CREATE PROCEDURE [dbo].[spStockEnquiry_BarcodeSkuMapper_GetAll]
AS
begin
	select Id, Barcode, Sku
	from dbo.[StockEnquiry_BarcodeSkuMapper]
end