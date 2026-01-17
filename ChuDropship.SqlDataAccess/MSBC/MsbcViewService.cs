using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Serilog;
using Shared.Model.SSMS;
using Shared.Model.SSMS.MSBC;
using System.Data;
using System.Data.SqlClient;

namespace ChuDropship.SqlDataAccess.MSBC;

public interface IMsbcViewService
{
    ValueTask<List<MsbcCoreLocationDto>?> GetMsbcCoreLocationsAsync(
        CancellationToken ct);

    ValueTask<List<MsbcItemLedgerEntriesDto>?> GetMsbcItemLedgerEntriesBySkuAsync(
        List<string> skus,
        CancellationToken ct);

    ValueTask<List<MsbcItemBarcodesDto>?> GetMsbcItemBarcodesBySkusAsync(
        List<string> skus,
        CancellationToken ct);

    ValueTask<List<MsbcItemBarcodesDto>?> GetMsbcItemBarcodesByBarcodesAsync(
        List<string> barcodes,
        CancellationToken ct);
}

public sealed class MsbcViewService : IMsbcViewService
{
    private readonly IGenericSqlQueryClient _queryClient;
    private volatile RetailBlConfiguration? _config;

    public MsbcViewService(
        IGenericSqlQueryClient queryClient,
        IOptionsMonitor<RetailBlConfiguration> config)
    {
        _queryClient = queryClient;

        if (config != null)
        {
            _config = config.CurrentValue;
            config.OnChange(newConfig =>
            {
                if (newConfig != null)
                {
                    Interlocked.Exchange(ref _config, newConfig);
                }
            });
        }
    }

    public async ValueTask<List<MsbcCoreLocationDto>?> GetMsbcCoreLocationsAsync(
        CancellationToken ct)
    {
        List<MsbcCoreLocationDto>? result = null;

        try
        {
            string? connectionString = _config?.ChuDropshipMSbcSqlConnectionString;
            string query = GetCoreLocationQuery();

            var response = await _queryClient.GetListAsync<MsbcCoreLocationDto>(connectionString, query, ReadMsbcCoreLocation, ct);

            if (response?.Any() ?? false)
            {
                result = response;
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(GetMsbcCoreLocationsAsync)} Errored. {ex.Message}");
        }

        return result;
    }

    public async ValueTask<List<MsbcItemLedgerEntriesDto>?> GetMsbcItemLedgerEntriesBySkuAsync(
        List<string> skus,
        CancellationToken ct)
    {
        List<MsbcItemLedgerEntriesDto>? result = null;

        try
        {
            string? connectionString = _config?.ChuDropshipMSbcSqlConnectionString;

            string query = GetItemLedgerEntriesQuery(skus);

            var response = await _queryClient.GetListAsync<MsbcItemLedgerEntriesDto>(connectionString, query, ReadMsbcItemItemLedgerEntries, ct);

            if (response?.Any() ?? false)
            {
                result = response;
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(GetMsbcItemLedgerEntriesBySkuAsync)} Errored. {ex.Message}");
        }

        return result;
    }

    public async ValueTask<List<MsbcItemBarcodesDto>?> GetMsbcItemBarcodesBySkusAsync(
        List<string> skus,
        CancellationToken ct) => await GetMsbcItemBarcodesAsync(skus, true, ct);

    public async ValueTask<List<MsbcItemBarcodesDto>?> GetMsbcItemBarcodesByBarcodesAsync(
        List<string> barcodes,
        CancellationToken ct) => await GetMsbcItemBarcodesAsync(barcodes, false, ct);

    private async ValueTask<List<MsbcItemBarcodesDto>?> GetMsbcItemBarcodesAsync(
        List<string> values,
        bool isSku,
        CancellationToken ct)
    {
        List<MsbcItemBarcodesDto>? result = null;

        try
        {
            string? connectionString = _config?.ChuDropshipMSbcSqlConnectionString;

            string query = GetItemBarcodesQuery(values, isSku);

            var response = await _queryClient.GetListAsync<MsbcItemBarcodesDto>(connectionString, query, ReadMsbcItemBarcodes, ct);

            if (response?.Any() ?? false)
            {
                result = response;
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(GetMsbcItemBarcodesBySkusAsync)} Errored. {ex.Message}");
        }

        return result;
    }

    private MsbcCoreLocationDto ReadMsbcCoreLocation(SqlDataReader reader)
    {
        return new()
        {
            Code = reader.GetString(reader.GetOrdinal("Code")),
            Name = reader.GetNullableString("Name"),
            Address = reader.GetNullableString("Address"),
            Address2 = reader.GetNullableString("Address 2"),
            City = reader.GetNullableString("City"),
            County = reader.GetNullableString("County"),
            PostCode = reader.GetNullableString("Post Code"),
            CountryCode = reader.GetNullableString("CountryCode"),
            PhoneNo = reader.GetNullableString("PhoneNo"),
            Contact = reader.GetNullableString("Contact"),
            Email = reader.GetNullableString("E-Mail")
        };
    }

    private MsbcItemBarcodesDto ReadMsbcItemBarcodes(SqlDataReader reader)
    {
        bool? isStockedItem = reader.GetNullableInt("StockedItem") == 1;

        decimal? currentPriceResponse = reader.GetNullableDecimal("CurrentPrice");
        decimal? currentPrice = currentPriceResponse.HasValue ? Math.Round(currentPriceResponse.Value, 2, MidpointRounding.AwayFromZero) : null;

        return new(
            reader.GetNullableString("ItemNo"),
            reader.GetNullableString("VariantNo"),
            reader.GetNullableString("SKU"),
            reader.GetNullableString("Barcode"),
            reader.GetNullableString("Description"),
            isStockedItem,
            currentPrice);
    }

    private MsbcItemLedgerEntriesDto ReadMsbcItemItemLedgerEntries(SqlDataReader reader) => new(
            reader.GetNullableString("ItemNo"),
            reader.GetNullableString("VariantNo"),
            reader.GetInt32(reader.GetOrdinal("Rank")));

    public string GetCoreLocationQuery()
    {
        string query = $@"SELECT * FROM [core].[Location]";

        return query;
    }

    public string GetItemBarcodesQuery(List<string> values, bool isSku)
    {
        // Escape each SKU for SQL safety (assuming they are user inputs)
        var safeValues = values.Select(SqlEscape).ToList();

        string valuesList = string.Join(", ", safeValues.Select(s => $"'{s}'"));
        string column = isSku ? "SKU" : "Barcode";

        string query = $@"SELECT * FROM [item].[Barcodes] 
                       WHERE [{column}] IN ({valuesList})";

        return query;
    }

    // Helper method to escape SQL injection. Or use parameterized queries
    private string SqlEscape(string untrustedInput)
    {
        return untrustedInput.Replace("'", "''");
    }

    private string GetItemLedgerEntriesQuery(List<string> values)
    {
        List<(string ItemNo, string VariantCode)> skuParts = values
            .Where(sku => sku.Length == 11)
            .Select(sku => (ItemNo: sku.Substring(0, 5), VariantCode: sku.Substring(5, 6)))
            .ToList();

        string itemNoList = string.Join(", ", skuParts.Select(p => $"'{p.ItemNo}'"));
        string variantCodeList = string.Join(", ", skuParts.Select(p => $"'{p.VariantCode}'"));

        return $@"SELECT * FROM [stock].[ItemLedgerEntries]
              WHERE [Item Code] IN ({itemNoList}) 
              AND [Variant Code] IN ({variantCodeList})";
    }
}
