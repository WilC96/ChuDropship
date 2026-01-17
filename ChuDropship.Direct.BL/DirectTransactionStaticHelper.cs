using Serilog;
using Shared.Model.BigCommerce.OpeningTimes;
using Shared.Model.DTOs.NewDirect;
using Shared.Model.Interlink.CustomerHistory;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace ChuDropship.Direct.BL;

public static class DirectTransactionStaticHelper
{
    private static readonly string UKPostcodePattern = @"^(?:(?:(?:[A-Z][A-HJ-Y]?\d[A-Z\d]?)|(?:[A-Z][A-HJ-Y]?\d[A-Z]\d{2}?)|(?:[A-Z][A-HJ-Y]?\d{2}[A-Z]\d{2}?)|(?:[GIR]?\d[A-Z]{2})) ?\d[A-Z]{2})?$";

    private static readonly HashSet<string> UkCounties = new()
    {
        "avon", "bedfordshire", "berkshire", "borders", "buckinghamshire",
        "cambridgeshire", "central", "cheshire", "cleveland", "clwyd",
        "cornwall", "county antrim", "county armagh", "county down", "county fermanagh",
        "county londonderry", "county tyrone", "cumbria", "derbyshire", "devon",
        "dorset", "dundee", "durham", "dyfed", "east sussex",
        "essex", "fife", "gloucestershire", "grampian", "greater london",
        "greater manchester", "gwent", "gwynedd", "hampshire", "hereford and worcester",
        "hertfordshire", "humberside", "isle of wight", "kent", "lanarkshire",
        "lancashire", "leicestershire", "lincolnshire", "lothian", "merseyside",
        "mid glamorgan", "norfolk", "north yorkshire", "northamptonshire", "northumberland",
        "nottinghamshire", "oxfordshire", "powys", "rutland", "shropshire",
        "somerset", "south glamorgan", "south yorkshire", "staffordshire", "strathclyde",
        "suffolk", "surrey", "tayside", "tyne and wear", "warwickshire",
        "west glamorgan", "west midlands", "west sussex", "west yorkshire", "wiltshire"
    };

    public static bool ShouldGetCustomerFromInterlink(DirectTransactionCustomer? customer)
    {
        if (customer is null)
        {
            return false;
        }

        int customerNumberCount = 0;

        foreach (var property in typeof(DirectTransactionCustomer).GetProperties())
        {
            if (property.Name == "CustomerNumber" && property.GetValue(customer) != null)
            {
                if (string.IsNullOrEmpty(customer?.CustomerNumber))
                {
                    return false;
                }

                customerNumberCount++;
            }
            else if (property.Name != "CustomerNumber" && property.GetValue(customer) != null)
            {
                return false;
            }
        }

        return customerNumberCount == 1;
    }

    public static DirectTransactionProduct ParseProductLine(string line)
    {
        DirectTransactionProduct product = new();

        var splitProductLines = line.Split(' ');

        string barcodePattern = @"^\d{13}$";
        bool barcodeAssigned = false;
        bool qtyAndPriceAssigned = false;

        foreach (var productLine in splitProductLines)
        {
            if (productLine.Length >= 12)
            {
                if (!barcodeAssigned)
                {
                    if (Regex.IsMatch(productLine, barcodePattern))
                    {
                        product.Barcode = productLine;
                        barcodeAssigned = true;
                    }
                }

                if (productLine[0] == 'N')
                {
                    product.Sku = productLine.Substring(1, 11).Trim();
                }
                else
                {
                    if (!qtyAndPriceAssigned)
                    {
                        string quantityStr = productLine[..4];
                        string priceStr = productLine[4..];

                        product.Qty = int.Parse(quantityStr);
                        product.Price = double.Parse(priceStr.Insert(priceStr.Length - 3, "."));
                        qtyAndPriceAssigned = true;
                    }                    
                }
            }
        }

        return product;
    }

    public static void ParseCustomerLine(string line, DirectTransactionCustomer customer)
    {
        string lineVal = line[..4].Trim();
        switch (lineVal)
        {
            case "LO01":
                customer.CustomerNumber = line[4..].Trim();
                break;
            case "LO05":
                customer.Title = line[4..].Trim().Replace(".", "");
                break;
            case "LO06":
                customer.Initials = line[4..].Trim();
                break;
            case "LO07":
                customer.Forename = line[4..].Trim();
                break;
            case "LO08":
                customer.Surname = line[4..].Trim();
                break;
            case "LO12":
                customer.Street = line[4..].Trim();
                break;
            case "LO13":
                customer.AddressLine2 = line[4..].Trim();
                break;
            case "LO14":
                customer.Town = line[4..].Trim();
                break;
            case "LO15":
                customer.County = line[4..].Trim();
                break;
            case "LO16":
                customer.Country = line.Substring(4).Trim();
                break;
            case "LO17":
                customer.PostCode = line[4..].Trim();
                break;
            case "LO18":
                customer.PhoneNumber = line.Substring(4).Trim();
                break;
            case "LO20":
                customer.Email = line[4..].Trim();
                break;
            case "LO21":
                customer.AllowMail = line[4..].Trim();
                break;
            case "LO22":
                customer.AllowEmail = line[4..].Trim();
                break;
            case "LO23":
                customer.Rent = line[4..].Trim();
                break;
        }
    }

    public static DirectTransactionCustomer? MapInterlinkResponseToCustomer(CustomerOrder customerOrder)
    {
        if (string.IsNullOrEmpty(customerOrder.OrderDate) || string.IsNullOrEmpty(customerOrder.Channel))
        {
            return null;
        }

        var customer = new DirectTransactionCustomer
        {
            CustomerNumber = null,
            Title = "",
            Initials = null,
            Forename = "",
            Surname = "",
            Street = "",
            AddressLine2 = "",
            AddressLine3 = "",
            Town = "",
            County = "",
            Country = "",
            PostCode = "",
            PhoneNumber = "",
            Email = "",
            AllowMail = "N",
            AllowEmail = "N",
            Rent = null
        };

        // 'mr john smith (123456)' OR 'john smith (123456)' will pass - checks for last 3 strings - title defaults to empty string if not matching orderDateMatch.Groups[1]
        var orderDateMatch = Regex.Match(customerOrder.OrderDate, @"(?i:(Mr|Miss|Mrs|Dr|Ms|Mr & Miss|Mr & Mrs|Dr & Mr|Dr & Mrs)\s+)?([A-Za-z]+)\s+([A-Za-z]+)\s+\((\d{2,10})\)", RegexOptions.IgnoreCase);

        if (orderDateMatch.Success)
        {
            string title = orderDateMatch.Groups[1].Success ? orderDateMatch.Groups[1].Value : "";
            customer.Title = title;
            customer.Forename = orderDateMatch.Groups[2].Value;
            customer.Surname = orderDateMatch.Groups[3].Value;
            customer.CustomerNumber = orderDateMatch.Groups[4].Value;
        }

        // Handle the Channel data for address and postcode
        var channelParts = customerOrder.Channel.Split(',');
        var addressCounter = 0;

        var foundPhoneNumberAndCountry = false;
        var foundCounty = false;

        foreach (var part in channelParts)
        {
            if (!foundPhoneNumberAndCountry)
            {
                var phoneNumber = GetPhoneNumber(part);
                var country = GetCountry(part);

                if (!string.IsNullOrEmpty(phoneNumber) && !string.IsNullOrEmpty(country))
                {
                    customer.PhoneNumber = phoneNumber;
                    customer.Country = country;
                    foundPhoneNumberAndCountry = true;
                    continue;
                }
            }

            if (!foundCounty)
            {
                var county = GetCounty(part);

                if (!string.IsNullOrEmpty(county))
                {
                    customer.County = county;
                    foundCounty = true;
                    continue;
                }
            }

            var trimmedPart = ShouldProcessString(part) ? RemoveNonAlphanumeric(part) : part.Trim();

            if (Regex.IsMatch(trimmedPart, @"\b[A-Z]{1,2}\d{1,2} ?\d[A-Z]{2}\b"))
            {
                customer.PostCode = Regex.Replace(trimmedPart, @"[^A-Z0-9]", "");
                continue;
            }

            if (string.IsNullOrWhiteSpace(trimmedPart))
            {
                continue;
            }

            switch (addressCounter)
            {
                case 0:
                    customer.Street = trimmedPart;
                    break;
                case 1:
                    customer.AddressLine2 = trimmedPart;
                    break;
                case 2:
                    HandleAddressOrTown(customer, trimmedPart);
                    break;
            }

            addressCounter++;
        }

        return customer;
    }

    public static DirectStoreAddressDto GetCustomerAddressToSelect(DirectTransaction currentDirectTransaction)
    {
        var address = new LocationAddress()
        {
            Address1 = currentDirectTransaction.Customer!.Street,
            Address2 = currentDirectTransaction.Customer.AddressLine2,
            City = currentDirectTransaction.Customer.Town,
            State = currentDirectTransaction.Customer.County,
            Zip = currentDirectTransaction.Customer.PostCode,
            CountryCode = currentDirectTransaction.Customer.Country,
            Phone = currentDirectTransaction.Customer.PhoneNumber
        };

        return new()
        {
            Label = "Customer Address",
            Address = address
        };
    }

    public static List<DirectStoreAddressDto> UpdateCustomerAddressToSelect(DirectStoreAddressDto? current, DirectTransaction currentDirectTransaction)
    {
        if (current is not null)
        {
            return new()
            {
                current,
                DirectTransactionStaticHelper.GetCustomerAddressToSelect(currentDirectTransaction)
            };
        }
        else
        {
            return new()
            {
                DirectTransactionStaticHelper.GetCustomerAddressToSelect(currentDirectTransaction)
            };
        }
    }

    public static Location GetHeadOfficeLocation()
    {
        return new()
        {
            Label = "Chu Warehouse",
            Code = "100",
            Address = new LocationAddress
            {
                Address1 = "Chu House, Brunleys",
                Address2 = "Kiln Farm",
                City = "Milton Keynes",
                State = "",
                Zip = "MK11 3HR",
                Email = "post123@bob.co.uk", //"post@ChuDropship.co.uk",
                Phone = "",
                GeoCoordinates = new GeoCoordinates
                {
                    Latitude = 52.044912,
                    Longitude = -0.824243
                },
                CountryCode = "GB"
            }
        };
    }

    public static string GenerateXmlString(DirectTransactionOrder order)
    { 
        var settings = new XmlWriterSettings
        {
            Indent = true,
            OmitXmlDeclaration = true
        };

        var ns = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });

        using var stream = new StringWriter();
        using var writer = XmlWriter.Create(stream, settings);

        var serializer = new XmlSerializer(typeof(DirectTransactionOrder));
        serializer.Serialize(writer, order, ns);
        var result = stream.ToString();

        return result;
    }

    public static string? GenerateProductSnapshotAsJsonString(List<DirectTransactionProduct>? products)
    {
        if (products is null)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Serialize(products);
        }
        catch (Exception ex)
        {
            Log.Error($"New Direct error. {nameof(GenerateProductSnapshotAsJsonString)} could not create json string: {ex}");
            return null;
        }
    }

    private static bool ShouldProcessString(string input)
    {
        return Regex.IsMatch(input, @"[^\w\s]");
    }

    private static string RemoveNonAlphanumeric(string input)
    {
        var firstNonAlphanumericMatch = Regex.Match(input, @"[^\w\s]");

        if (firstNonAlphanumericMatch.Success)
        {
            var index = firstNonAlphanumericMatch.Index;
            var cleanedString = input.Substring(0, index);

            cleanedString = cleanedString.Trim();

            return cleanedString;
        }

        return input.Trim();
    }

    private static string? GetPhoneNumber(string input)
    {
        if (input.Contains("<br />"))
        {
            return Regex.Match(input, @"\d+").Value;
        }
        else if (input.Contains("Tel"))
        {
            return Regex.Match(input, @"\d+").Value;
        }

        return null;
    }

    private static string? GetCountry(string input)
    {
        string[] parts = input.Split(new string[] { "<br />" }, StringSplitOptions.None);

        if (parts.Length >= 2)
        {
            string result = parts[0].Trim();
            return result;
        }

        return null;
    }

    private static string? GetCounty(string input)
    {
        string lowerInput = input.ToLower().Trim();

        if (UkCounties.Contains(lowerInput))
        {
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(lowerInput);
        }

        return null;
    }

    private static void HandleAddressOrTown(DirectTransactionCustomer customer, string input)
    {
        if (input.Length <= 14)
        {
            customer.Town = input;
        }
        else
        {
            customer.AddressLine3 = input;
        }
    }

    public static bool IsValidUKPostcode(string postcode)
    {
        if (string.IsNullOrEmpty(postcode))
        {
            return false;
        }

        return Regex.IsMatch(postcode.Trim(), UKPostcodePattern, RegexOptions.IgnoreCase);
    }

    public static string? FormatSetDateForXmlString(string? inputDate)
    {
        if (string.IsNullOrWhiteSpace(inputDate))
        {
            return null;
        }

        var dateFormats = new[] { "yyyy-MM-dd" };

        var regex = new Regex(@"\b\d{2}-\d{2}-\d{2}\b");

        MatchCollection matches = regex.Matches(inputDate);

        foreach (Match match in matches)
        {
            if (DateTime.TryParseExact(match.Value, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
            {
                return parsedDate.ToString("yyyy-MM-dd");
            }
        }

        return null;
    }

    public static string? FormatSetDateForXmlStringV2(string? inputDate)
    {
        if (string.IsNullOrWhiteSpace(inputDate))
        {
            return null;
        }

        var regex = new Regex(@"\b\d{2}-\d{2}-\d{2}\b");

        MatchCollection matches = regex.Matches(inputDate);

        foreach (Match match in matches.Cast<Match>())
        {
            string[] dateComponents = match.Value.Split('-');

            if (dateComponents.Length == 3 && int.TryParse(dateComponents[0], out int day) &&
                int.TryParse(dateComponents[1], out int month) && int.TryParse(dateComponents[2], out int year))
            {
                if (year < 100)
                {
                    year += 2000;
                }

                string formattedDate = $"{year:D4}-{month:D2}-{day:D2}";
                return formattedDate;
            }
        }

        return null;
    }
}
