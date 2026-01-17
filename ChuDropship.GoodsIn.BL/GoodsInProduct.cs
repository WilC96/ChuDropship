using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Shared.Model.SSMS;

namespace ChuDropship.GoodsIn.BL;

public interface IGoodsInProduct
{
    Task<Entities.Product?> FindProductByBarcode(string barcode, CancellationToken cancellationToken);

    Task<Entities.Product?> FindProductBySku(string sku, CancellationToken cancellationToken);
}

public class GoodsInProduct : IGoodsInProduct
{
    private RetailBlConfiguration? _configuration { get; set; }
    private readonly IEmailer _emailer;

    public GoodsInProduct(IOptionsMonitor<RetailBlConfiguration> configuration, IEmailer emailer)
    {
        _emailer = emailer;

        if (configuration != null)
        {
            configuration.OnChange(e => _configuration = e);

            _configuration = configuration.CurrentValue;
        }
    }

    public async Task<Entities.Product?> FindProductByBarcode(string barcode, CancellationToken cancellationToken = new CancellationToken())
    {
        Entities.Product? product = null;

        if (string.IsNullOrWhiteSpace(barcode) || cancellationToken.IsCancellationRequested) return product;

        try
        {
            using (SqlConnection conn = new SqlConnection(_configuration.IntranetConnectionString))
            {
                await conn.OpenAsync(cancellationToken);

                SqlDataReader reader = ProductQueryByBarcode(conn, barcode);

                if (reader.HasRows)
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        product = ParseProduct(reader);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            string errorMessage = $"Failed to get product with barcode {barcode} from the DB. \n{ex.Message}";
            await _emailer.SendErrorAlert(errorMessage, cancellationToken);
            throw;
        }

        return product;
    }

    public async Task<Entities.Product?> FindProductBySku(string sku, CancellationToken cancellationToken = new CancellationToken())
    {
        Entities.Product? product = null;

        if (string.IsNullOrWhiteSpace(sku) || cancellationToken.IsCancellationRequested) return product;

        try
        {
            using (SqlConnection conn = new SqlConnection(_configuration.IntranetConnectionString))
            {
                await conn.OpenAsync(cancellationToken);

                SqlDataReader reader = ProductQueryBySku(conn, sku.Trim());

                if (reader.HasRows)
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        product = ParseProduct(reader);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            string errorMessage = $"Failed to get product with SKU {sku} from the DB. \n{ex.Message}";
            await _emailer.SendErrorAlert(errorMessage, cancellationToken);
            throw;
        }

        return product;
    }

    private SqlDataReader ProductQueryByBarcode(SqlConnection conn, string barcode)
    {
        using (SqlCommand cmd = conn.CreateCommand())
        {
            SqlParameter paramBarcode = new SqlParameter();
            paramBarcode.SqlDbType = SqlDbType.NVarChar;
            paramBarcode.Direction = ParameterDirection.Input;
            paramBarcode.ParameterName = @"@Barcode";
            paramBarcode.Size = 13;
            paramBarcode.Value = barcode;

            cmd.CommandText = "SELECT TOP 1 * FROM [Product] WHERE [Barcode] = @Barcode";
            cmd.Parameters.Add(paramBarcode);

            return cmd.ExecuteReader();
        }
    }

    private SqlDataReader ProductQueryBySku(SqlConnection conn, string sku)
    {
        using (SqlCommand cmd = conn.CreateCommand())
        {
            SqlParameter paramBarcode = new SqlParameter();
            paramBarcode.SqlDbType = SqlDbType.NVarChar;
            paramBarcode.Direction = ParameterDirection.Input;
            paramBarcode.ParameterName = @"@sku";
            paramBarcode.Size = 11;
            paramBarcode.Value = sku;

            cmd.CommandText = "SELECT TOP 1 * FROM [Product] WHERE [SKU] = @sku ORDER BY [SKU_ID] DESC";
            cmd.Parameters.Add(paramBarcode);

            return cmd.ExecuteReader();
        }
    }

    private static Entities.Product ParseProduct(SqlDataReader reader)
    {
        double.TryParse(reader["Price"] + "", out double price);
        double.TryParse(reader["Cost"] + "", out double cost);

        return new Entities.Product()
        {
            Barcode = reader["Barcode"] + "",
            SKU_ID = reader["SKU_ID"] + "",
            SKU = reader["SKU"] + "",
            StyleCode = reader["StyleCode"] + "",
            ColourCode = reader["ColourCode"] + "",
            SizeCode = reader["SizeCode"] + "",
            StyleText = reader["StyleText"] + "",
            ColourText = reader["ColourText"] + "",
            SizeText = reader["SizeText"] + "",
            Type = reader["Type"] + "",
            Gender = reader["Gender"] + "",
            Season = reader["Season"] + "",
            Price = price,
            Cost = cost
        };
    }
}
