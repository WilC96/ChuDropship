CREATE PROCEDURE [dbo].[spStockEnquiry_BarcodeSkuMapper_Get]
	@Id int
AS
begin
	select Id, Barcode, Sku
	from dbo.[StockEnquiry_BarcodeSkuMapper]
	where Id = @Id;
end
