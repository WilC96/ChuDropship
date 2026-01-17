using Shared.Model.DTOs.CustomerHistory;
using Shared.Model.Interlink.CustomerHistory;
using System.Text.RegularExpressions;

namespace ChuDropship.CustomerHistory.BL;

public interface ICustomerDetailsService
{
    CustomerHistoryProfile? MapCustomerDetailsFromInterlinkToDto(CustomerOrder customerProfile);
}

public class CustomerDetailsService : ICustomerDetailsService
{
    public CustomerHistoryProfile? MapCustomerDetailsFromInterlinkToDto(CustomerOrder customerProfileFromInterlink)
    {
        var result = new CustomerHistoryProfile();

        if (!string.IsNullOrEmpty(customerProfileFromInterlink.Channel))
        {
            HandleAddressAndTele(customerProfileFromInterlink.Channel, result);
        }

        if (!string.IsNullOrEmpty(customerProfileFromInterlink.SkuDesc))
        {
            HandleTotalSpendAndCustomerFor(customerProfileFromInterlink.SkuDesc, result);
        }

        result.CustomerNameAndReference = customerProfileFromInterlink.OrderDate;
        result.Sales = customerProfileFromInterlink.TransRef;
        result.Refunds = customerProfileFromInterlink.Sku;
        result.FirstOrder = customerProfileFromInterlink.Qty;
        result.LastOrder = customerProfileFromInterlink.LineValue;

        return result;
    }

    private static void HandleAddressAndTele(string channel, CustomerHistoryProfile result)
    {
        string[] parts = channel.Split("<br />");

        if (parts.Length >= 2)
        {
            result.Address = parts[0].Trim();
            result.Tele = parts[1].Replace("Tel: ", "").Trim();
        }
        else
        {
            string pattern = @"(.*?)(?:<br\s*/?>|(?=Tel:\s*([+0-9]+)))";
            Match match = Regex.Match(channel, pattern);

            if (match.Success)
            {
                result.Address = match.Groups[1].Value.Trim();
                result.Tele = match.Groups[2].Value.Trim();
            }
            else if (parts.Length == 1)
            {
                if (parts[0].StartsWith("Tel: "))
                {
                    result.Address = "N/A";
                    result.Tele = parts[0].Replace("Tel: ", "").Trim();
                }
                else
                {
                    result.Address = parts[0].Trim();
                    result.Tele = "N/A";
                }
            }
            else
            {
                result.Address = "N/A";
                result.Tele = "N/A";
            }
        }
    }

    private static void HandleTotalSpendAndCustomerFor(string skuDesc, CustomerHistoryProfile result)
    {
        string[] parts = skuDesc.Split('|');

        if (parts.Length >= 2)
        {
            result.TotalSpend = parts[0].Trim().Replace(" ", string.Empty);
            result.CustomerFor = parts[1].Trim();
        }
    }
}
