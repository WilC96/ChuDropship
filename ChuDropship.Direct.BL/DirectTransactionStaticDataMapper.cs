using Shared.Model.DTOs.NewDirect;
using Shared.Model.Interlink.Direct;
using System.Globalization;

namespace ChuDropship.Direct.BL;

public static class DirectTransactionStaticDataMapper
{
    public static void MapEssentialCurrentTransactionInfo(
        DirectTransaction currentTransaction,
        DirectTransactionInfo currentTransactionInfo,
        string? branchCode)
    {
        currentTransactionInfo.TillReceiptNumber = currentTransaction.ReceiptNumber;
        currentTransactionInfo.DateAndTime = currentTransaction.SetDate;
        currentTransactionInfo.CustomerNumber = currentTransaction.Customer?.CustomerNumber;
        currentTransactionInfo.OrderProcessedBy1 = currentTransaction.AssistantNumber;
        currentTransactionInfo.OrderProcessedBy2 = branchCode ?? "Head Office";
    }

    public static void MapCurrentTransactionInfo(
        DirectTransaction currentTransaction,
        DirectTransactionInfo currentTransactionInfo,
        DirectDeliverToSelectedAddressDto directDeliverToSelectedAddress,
        DirectOrderedByDto directOrderedBy,
        string? branchCode
        )
    {
        currentTransactionInfo.TillReceiptNumber = currentTransaction.ReceiptNumber;
        currentTransactionInfo.DateAndTime = currentTransaction.SetDate;
        currentTransactionInfo.CustomerNumber = currentTransaction.Customer!.CustomerNumber;
        currentTransactionInfo.OrderProcessedBy1 = currentTransaction.AssistantNumber;
        currentTransactionInfo.OrderProcessedBy2 = branchCode ?? "Head Office";

        directDeliverToSelectedAddress.Title = currentTransaction.Customer.Title;
        directDeliverToSelectedAddress.Forename = currentTransaction.Customer.Forename;
        directDeliverToSelectedAddress.Surname = currentTransaction.Customer.Surname;
        directDeliverToSelectedAddress.Phone = currentTransaction.Customer.PhoneNumber;

        //directDeliverToSelectedAddress.Street = currentTransaction.Customer.Street;
        //directDeliverToSelectedAddress.AddressLine2 = currentTransaction.Customer.AddressLine2;
        //directDeliverToSelectedAddress.AddressLine3 = currentTransaction.Customer.AddressLine3;
        //directDeliverToSelectedAddress.Town = currentTransaction.Customer.Town;
        //directDeliverToSelectedAddress.County = currentTransaction.Customer.County;
        //directDeliverToSelectedAddress.Country = currentTransaction.Customer.Country;
        //directDeliverToSelectedAddress.PostCode = currentTransaction.Customer.PostCode;

        directOrderedBy.Title = currentTransaction.Customer.Title;
        directOrderedBy.Forename = currentTransaction.Customer.Forename;
        directOrderedBy.Surname = currentTransaction.Customer.Surname;
        directOrderedBy.Phone = currentTransaction.Customer.PhoneNumber;

        directOrderedBy.Street = currentTransaction.Customer.Street;
        directOrderedBy.AddressLine2 = currentTransaction.Customer.AddressLine2;
        directOrderedBy.AddressLine3 = currentTransaction.Customer.AddressLine3;
        directOrderedBy.Town = currentTransaction.Customer.Town;
        directOrderedBy.County = currentTransaction.Customer.County;
        directOrderedBy.Country = currentTransaction.Customer.Country;
        directOrderedBy.PostCode = currentTransaction.Customer.PostCode;
    }

    public static void ClearCurrentTransactionInfo(
        DirectTransactionInfo currentTransactionInfo,
        DirectDeliverToSelectedAddressDto directDeliverToSelectedAddress,
        DirectOrderedByDto directOrderedBy,
        bool clearInfo
        )
    {
        if (clearInfo)
        {
            currentTransactionInfo.DateAndTime = "";
            currentTransactionInfo.DirectNumber = "";
            currentTransactionInfo.CustomerNumber = "";
            currentTransactionInfo.OrderProcessedBy1 = "";
            currentTransactionInfo.OrderProcessedBy2 = "";
        }

        directDeliverToSelectedAddress.Title = "";
        directDeliverToSelectedAddress.Forename = "";
        directDeliverToSelectedAddress.Surname = "";
        directDeliverToSelectedAddress.Phone = "";
        directDeliverToSelectedAddress.Street = "";
        directDeliverToSelectedAddress.AddressLine2 = "";
        directDeliverToSelectedAddress.AddressLine3 = "";
        directDeliverToSelectedAddress.Town = "";
        directDeliverToSelectedAddress.County = "";
        directDeliverToSelectedAddress.Country = "";
        directDeliverToSelectedAddress.PostCode = "";

        directOrderedBy.Title = "";
        directOrderedBy.Forename = "";
        directOrderedBy.Surname = "";
        directOrderedBy.Phone = "";
        directOrderedBy.Street = "";
        directOrderedBy.AddressLine2 = "";
        directOrderedBy.AddressLine3 = "";
        directOrderedBy.Town = "";
        directOrderedBy.County = "";
        directOrderedBy.Country = "";
        directOrderedBy.PostCode = "";
    }

    public static void UpdateDirectDeliverToSelectedAddress(
        DirectDeliverToSelectedAddressDto directDeliverToSelectedAddress,
        DirectStoreAddressDto? directStoreAddress)
    {
        if (directStoreAddress is null)
        {
            directDeliverToSelectedAddress.Street = "";
            directDeliverToSelectedAddress.AddressLine2 = "";
            directDeliverToSelectedAddress.AddressLine3 = "";
            directDeliverToSelectedAddress.Town = "";
            directDeliverToSelectedAddress.County = "";
            directDeliverToSelectedAddress.Country = "";
            directDeliverToSelectedAddress.PostCode = "";
            directDeliverToSelectedAddress.Phone = "";
        }
        else
        {
            directDeliverToSelectedAddress.Street = directStoreAddress.Address.Address1;
            directDeliverToSelectedAddress.AddressLine2 = directStoreAddress.Address.Address2;
            directDeliverToSelectedAddress.AddressLine3 = "";
            directDeliverToSelectedAddress.Town = directStoreAddress.Address.City;
            directDeliverToSelectedAddress.County = directStoreAddress.Address.State;
            directDeliverToSelectedAddress.Country = directStoreAddress.Address.CountryCode;
            directDeliverToSelectedAddress.PostCode = directStoreAddress.Address.Zip;
            directDeliverToSelectedAddress.Phone = directStoreAddress.Address.Phone;
        }
    }

    public static DirectTransactionOrder BuildTransactionOrderForXmlSubmit(
        DirectTransaction currentTransaction,
        DirectOrderedByDto orderedBy,
        DirectDeliverToSelectedAddressDto deliverTo,
        List<DirectTransactionProduct> products,
        bool deliveryToBranch,
        string? branchCodeOfTransaction,
        string? branchCode = null,
        string? directNumber = null)
    {
        const string defaultValue = "";
        string addressBillToCountry = !string.IsNullOrEmpty(orderedBy.Country) ? (orderedBy.Country.Contains("GB", StringComparison.InvariantCultureIgnoreCase) ? "Great Britain" : orderedBy.Country) : defaultValue;
        string addressShipToCountry = !string.IsNullOrEmpty(deliverTo.Country) ? (deliverTo.Country.Contains("GB", StringComparison.InvariantCultureIgnoreCase) ? "Great Britain" : deliverTo.Country) : defaultValue;

        string title = orderedBy.Title ?? currentTransaction.Customer?.Title ?? defaultValue;
        if (!string.IsNullOrEmpty(title) && char.IsLower(title[0]))
        {
            title = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(title.ToLower());
        }

        List<DirectTransactionOrderLine> orderLines = new();

        foreach (var product in products)
        {
            DirectTransactionOrderLine orderLine = new()
            {
                VariantCode = product.Sku!,
                ProductCode = product.Sku![..5],
                Quantity = product.Qty ?? 1,
                LineValue = 0
            };
            orderLines.Add(orderLine);
        }

        DirectTransactionAddress addressBillTo = new()
        {
            Title = title,
            Firstname = orderedBy.Forename ?? currentTransaction.Customer!.Forename ?? defaultValue,
            Surname = orderedBy.Surname ?? currentTransaction.Customer!.Surname ?? defaultValue,
            Street = orderedBy.Street!,
            Address2 = orderedBy.AddressLine2 ?? defaultValue,
            Address3 = defaultValue,
            Town = orderedBy.Town ?? defaultValue,
            County = orderedBy.County ?? defaultValue,
            Postcode = orderedBy.PostCode!,
            Country = addressBillToCountry
        };

        DirectTransactionAddress addressShipTo = new()
        {
            Title = title,
            Firstname = deliverTo.Forename ?? currentTransaction.Customer!.Forename ?? defaultValue,
            Surname = deliverTo.Surname ?? currentTransaction.Customer!.Surname ?? defaultValue,
            Street = deliverTo.Street!,
            Address2 = deliverTo.AddressLine2 ?? defaultValue,
            Address3 = defaultValue,
            Town = deliverTo.Town ?? defaultValue,
            County = deliverTo.County ?? defaultValue,
            Postcode = deliverTo.PostCode!,
            Country = addressShipToCountry
        };

        DirectTransactionBillTo billTo = new()
        {
            Address = addressBillTo,
            EmailOptIn = currentTransaction.Customer!.AllowEmail ?? defaultValue,
            CatalogOptIn = currentTransaction.Customer!.AllowMail ?? defaultValue,
            Rent = currentTransaction.Customer!.Rent ?? defaultValue
        };

        DirectTransactionShipTo shipTo = new()
        {
            Address = addressShipTo
        };

        DirectTransactionOrderHeader orderHeader = new()
        {
            Entity = "Chu",
            OrderNumber = "F" + (!string.IsNullOrEmpty(directNumber) ? directNumber : ""),
            CustomerPO = "F" + (!string.IsNullOrEmpty(directNumber) ? directNumber : ""),
            MediaCode = "DIR" + (branchCodeOfTransaction ?? defaultValue),
            Update = "NO",
            OrderDate = DirectTransactionStaticHelper.FormatSetDateForXmlStringV2(currentTransaction.SetDate) ?? defaultValue,
            PaidFor = "YES",
            FutureReleasedate = defaultValue,
            ShipComplete = "NO",
            OrderTotal = "0",
            OptionsShopperID = currentTransaction.Customer.CustomerNumber ?? defaultValue,
            Currency = "GBP",
            OrderType = "Direct",
            ShippingMethod = deliveryToBranch ? "999" : "1001",
            SelectedNumber = currentTransaction.Customer.PhoneNumber ?? defaultValue,
            CCUser = branchCode ?? defaultValue,
            CallCentreUser = branchCode ?? defaultValue,
            ReceiptNumber = currentTransaction.ReceiptNumber!,
            TillNumber = currentTransaction.AssistantNumber ?? defaultValue,
            BillTo = billTo,
            CreditCard = defaultValue,
            FutureReleaseDate = DirectTransactionStaticHelper.FormatSetDateForXmlStringV2(currentTransaction.SetDate) ?? defaultValue,
            ShipTo = shipTo,
        };

        DirectTransactionOrder order = new()
        {
            OrderHeader = orderHeader,
            OrderLines = orderLines
        };

        return order;
    }

    public static DirectCustomerOrderDetailResponseToDisplay MapCustomerOrderDetailsToDisplay(DirectCustomerOrderDetailResponse response)
    {
        DirectCustomerOrderDetailResponseToDisplay result = new();
        List<DirectCustomerOrderLineToDisplay>? lines = new();

        result.DeliverTo = new()
        {
            Salutation = response.DeliveryAddress?.Salutation,
            Address1 = response.DeliveryAddress?.Address1,
            Address2 = response.DeliveryAddress?.Address2,
            Address3 = response.DeliveryAddress?.Address3,
            Town = response.DeliveryAddress?.Town,
            County = response.DeliveryAddress?.County,
            CountryCode = response.DeliveryAddress?.CountryCode,
            PostCode = response.DeliveryAddress?.Postcode,
            PhoneNo = response.DeliveryAddress?.PhoneNo,
        };

        var responseLines = response.Lines;
        var responseHeaderDespatchLines = response.DespatchHeader?.FirstOrDefault()?.DespatchLines; // quite often null

        int totalLinesCount = Math.Min(responseLines?.Count ?? 0, responseHeaderDespatchLines?.Count ?? 0);

        if (responseHeaderDespatchLines is not null && totalLinesCount > 0)
        {
            if (totalLinesCount > 0)
            {
                for (int i = 0; i < totalLinesCount; i++)
                {
                    var productCode = !string.IsNullOrEmpty(responseHeaderDespatchLines?[i].ProductCode) ? responseHeaderDespatchLines?[i].ProductCode : responseLines?[i].Product?.ProductCode;
                    var statusCode = !string.IsNullOrEmpty(responseHeaderDespatchLines?[i].StatusCode) ? responseHeaderDespatchLines?[i].StatusCode : responseLines?[i].Product?.StatusCode;

                    var line = new DirectCustomerOrderLineToDisplay()
                    {
                        Description = responseLines?[i].Product?.Description,
                        ProductCode = productCode,
                        DespatchRef = responseHeaderDespatchLines?[i].DespatchRef,
                        DespLine = responseHeaderDespatchLines?[i].DespLine,
                        StatusCode = statusCode,
                        QtyOrdered = responseHeaderDespatchLines?[i].QtyOrdered ?? responseLines?[i].QtyOrdered,
                        DateDespatched = responseHeaderDespatchLines?[i].DateDespatched
                    };

                    lines.Add(line);
                }
            }
        }
        else if (responseLines is not null && responseLines.Any())
        {
            foreach (var responseLine in responseLines)
            {
                var line = new DirectCustomerOrderLineToDisplay()
                {
                    Description = responseLine.Product?.Description,
                    ProductCode = responseLine.ProductCode,
                    DespatchRef = null,
                    DespLine = responseLine.LineNo,
                    StatusCode = responseLine.StatusCode,
                    QtyOrdered = responseLine.QtyOrdered,
                    DateDespatched = responseLine.DateDespatched
                };

                lines.Add(line);
            }
        }

        result.Lines = lines;

        result.CustomerNumber = response.CustNum;

        return result;
    }
}
