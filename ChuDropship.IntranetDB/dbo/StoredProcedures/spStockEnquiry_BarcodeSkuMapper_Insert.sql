CREATE PROCEDURE [dbo].[spStockEnquiry_BarcodeSkuMapper_Insert]
	@barcode varchar(20),
	@sku char(11)
AS
begin
	insert into dbo.[StockEnquiry_BarcodeSkuMapper] (barcode, sku)
	values (@barcode, @sku);
end
