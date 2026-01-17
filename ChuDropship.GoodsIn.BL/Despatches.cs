using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using ChuDropship.GoodsIn.Entities.Deliveries;
using ChuDropship.SqlDataAccess.GoodsIn;
using Serilog;
using Shared.Model.SSMS;
using Shared.Model.SSMS.GoodsIn;
using System.Data;

namespace ChuDropship.GoodsIn.BL;

public interface IDespatches
{
    /// <summary>
    ///     Get despatch line data by Despatch Reference
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<List<DespatchLine>> GetDespatchLinesAsync(string despatchRef,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Get detailed despatch lines by Despatch Reference
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<List<DespatchLineDto>> GetDespatchLineDtosAsync(string despatchRef,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Get despatches by Branch Code
    /// </summary>
    /// <param name="branchCode"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<List<DespatchHeader>> GetDespatchesByBranchAsync(
        string branchCode,
        CancellationToken cancellationToken, 
        bool isBoundary = false,
        int getTopAmount = 10);

    /// <summary>
    ///     Get despatch header by Id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<DespatchHeader?> GetDespatchByIdAsync(int? id, CancellationToken cancellationToken);

    /// <summary>
    ///     Get despatch header by despatch reference
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<DespatchHeader?> GetDespatchByRefAsync(string despatchRef,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Get Admin delivery information
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<List<DeliveryDTO>> GetDeliveryDtoListAsync(CancellationToken cancellationToken);

    /// <summary>
    ///     Set Despatch Header as confirmed
    /// </summary>
    /// <param name="header"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateHeaderAsync(DespatchHeader header, CancellationToken cancellationToken, bool isMissing = false);

    /// <summary>
    ///     Bulk Updates delivery lines
    /// </summary>
    /// <param name="lines"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    //Task<IEnumerable<DespatchLineDto>> BulkUpdateDeliveryLines(IEnumerable<DespatchLineDto> lines,
    //    CancellationToken cancellationToken = new CancellationToken());

    /// <summary>
    ///     Update a singular delivery line
    /// </summary>
    /// <param name="line"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<DespatchLineDto?> UpdateDeliveryLine(DespatchLineDto? line,
        CancellationToken cancellationToken = new CancellationToken());

    // Stored Procedures
    Task<List<DespatchLineDto>> GetDespatchLineDtosFromSpAsync(string despatchRef,
        CancellationToken cancellationToken);
}

public class Despatches : IDespatches
{
    private readonly IGoodsInIntranetSql? _intranetSqlDataAccessClient;
    private readonly IGoodsInProduct? _product;
    private RetailBlConfiguration? _configuration { get; set; }
    private IEmailer? _emailer { get; set; }

    private readonly SemaphoreSlim Maximum50UpdatesToJobStatusAtOnce = new(100);


    public Despatches(IOptionsMonitor<RetailBlConfiguration>? configuration = null, IGoodsInIntranetSql? intranetSqlDataAccessClient = null, IGoodsInProduct? product = null, IEmailer? emailer = null)
    {
        _intranetSqlDataAccessClient = intranetSqlDataAccessClient;
        _product = product;
        _emailer = emailer;

        if (configuration != null)
        {
            configuration.OnChange(e => _configuration = e);

            _configuration = configuration.CurrentValue;
        }
    }

    /// <summary>
    ///     Get despatch line data by Despatch Reference
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<List<DespatchLine>> GetDespatchLinesAsync(string despatchRef, CancellationToken cancellationToken = new CancellationToken())
    {
        List<DespatchLine> result = new List<DespatchLine>();

        if (_configuration == null) return result;

        using (SqlConnection conn = new SqlConnection(_configuration.SwitchFromIntranetToAzure ? _configuration.AzureSqlConnectionString : _configuration.IntranetConnectionString))
        {
            await conn.OpenAsync(cancellationToken);

            SqlDataReader reader = DespatchLineQuery(conn, despatchRef);

            if (reader.HasRows)
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    DespatchLine line = ParseLine(reader);
                    result.Add(line);
                }
            }
        }

        return result;
    }

    /// <summary>
    ///     Get detailed despatch lines by Despatch Reference
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<List<DespatchLineDto>> GetDespatchLineDtosAsync(string despatchRef, CancellationToken cancellationToken = new CancellationToken())
    {
        List<DespatchLineDto> result = new List<DespatchLineDto>();

        if (cancellationToken.IsCancellationRequested || _configuration == null) return result;

        using (SqlConnection conn = new SqlConnection(_configuration.SwitchFromIntranetToAzure ? _configuration.AzureSqlConnectionString : _configuration.IntranetConnectionString))
        {
            await conn.OpenAsync(cancellationToken);

            SqlDataReader reader = DespatchLineQuery(conn, despatchRef);

            if (reader.HasRows)
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    DespatchLineDto line = await ParseDto(reader);
                    result.Add(line);
                }
            }
        }

        return result;
    }

    /// <summary>
    ///     Get despatches by Branch Code
    /// </summary>
    /// <param name="branchCode"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<List<DespatchHeader>> GetDespatchesByBranchAsync(
        string branchCode, 
        CancellationToken cancellationToken = new CancellationToken(), 
        bool isBoundary = false, 
        int getTopAmount = 10)
    {
        List<DespatchHeader> result = new List<DespatchHeader>();

        if (cancellationToken.IsCancellationRequested || _configuration == null) return result;

        using (SqlConnection conn = new SqlConnection(_configuration.SwitchFromIntranetToAzure ? _configuration.AzureSqlConnectionString : _configuration.IntranetConnectionString))
        {
            await conn.OpenAsync(cancellationToken);

            SqlDataReader reader = DespatchHeaderQuery(conn, branchCode: branchCode, isBoundary: isBoundary, getTopAmount: getTopAmount);

            if (reader.HasRows)
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    DespatchHeader header = ParseHeader(reader);

                    // set all to new to test again
                    //var isSuccessful = await _intranetSqlDataAccessClient.UpdateHeaderStatusAsync(cancellationToken, (int)header.Id!, (int)GoodsInStatus.New);

                    result.Add(header);
                }
            }
        }

        return result;
    }

    /// <summary>
    ///     Get despatch header by Id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<DespatchHeader?> GetDespatchByIdAsync(int? id,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || _configuration == null || id == null) return null;

        DespatchHeader? result = null;

        using (SqlConnection conn = new SqlConnection(_configuration.SwitchFromIntranetToAzure ? _configuration.AzureSqlConnectionString : _configuration.IntranetConnectionString))
        {
            await conn.OpenAsync(cancellationToken);

            SqlDataReader reader = DespatchHeaderQuery(conn, id: id);

            if (reader.HasRows)
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    result = ParseHeader(reader);
                }
            }
        }

        return result;
    }

    /// <summary>
    ///     Get despatch header by despatch reference
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<DespatchHeader?> GetDespatchByRefAsync(string despatchRef,
        CancellationToken cancellationToken)
    {
        DespatchHeader? result = null;

        if (cancellationToken.IsCancellationRequested || _configuration == null) return null;

        using (SqlConnection conn = new SqlConnection(_configuration.SwitchFromIntranetToAzure ? _configuration.AzureSqlConnectionString : _configuration.IntranetConnectionString))
        {
            await conn.OpenAsync(cancellationToken);

            SqlDataReader reader = DespatchHeaderQuery(conn, despatchRef: despatchRef);

            if (reader.HasRows)
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    result = ParseHeader(reader);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<List<DeliveryDTO>> GetDeliveryDtoListAsync(CancellationToken cancellationToken)
    {
        List<DeliveryDTO> result = new List<DeliveryDTO>();

        if (cancellationToken.IsCancellationRequested || _configuration == null) return result;

        using (SqlConnection conn = new SqlConnection(_configuration.IntranetConnectionString))
        {
            await conn.OpenAsync(cancellationToken);

            SqlDataReader reader = AdminDeliveryQuery(conn);

            if (reader.HasRows)
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    DeliveryDTO delivery = ParseDeliveryDto(reader);

                    result.Add(delivery);
                }
            }
        }

        return result;
    }

    /// <summary>
    ///     Set Despatch Header as confirmed
    /// </summary>
    /// <param name="header"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task UpdateHeaderAsync(DespatchHeader header,
        CancellationToken cancellationToken, bool isMissing = false)
    {
        if (cancellationToken.IsCancellationRequested || _configuration == null || _emailer == null) return;

        try
        {
            using (SqlConnection conn = new SqlConnection(_configuration.SwitchFromIntranetToAzure ? _configuration.AzureSqlConnectionString : _configuration.IntranetConnectionString))
            {
                await conn.OpenAsync(cancellationToken);

                //await ConfirmDespatchHeaderQueryAsync(conn, header, cancellationToken, isMissing);
                await ConfirmDespatchHeaderWithPendingQueryAsync(conn, header, cancellationToken, isMissing, GoodsInStatus.Pending);
            }
        }
        catch (Exception ex)
        {
            string errorMessage = $"Failed to update delivery header record: {header.DespatchRef} ({header.Id}). {ex.Message}";

            await _emailer.SendErrorAlert(errorMessage, cancellationToken);
        }
    }

    /// <summary>
    ///     Update multiple delivery lines without making multiple SQL connections
    /// </summary>
    /// <param name="lines"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    //public async Task<IEnumerable<DespatchLineDto>> BulkUpdateDeliveryLines(IEnumerable<DespatchLineDto> lines, CancellationToken cancellationToken = new CancellationToken())
    //{
    //    List<DespatchLineDto> result = new List<DespatchLineDto>();

    //    if (!lines.Any() || cancellationToken.IsCancellationRequested || _configuration == null || _emailer == null) return result;

    //    try
    //    {
    //        using (SqlConnection conn = new SqlConnection(_configuration.IntranetConnectionString))
    //        {
    //            await conn.OpenAsync(cancellationToken);

    //            foreach (var line in lines)
    //            {
    //                if (cancellationToken.IsCancellationRequested) break;

    //                DespatchLineDto? despatchLine = await UpdateDeliveryLine(line, cancellationToken);

    //                if (despatchLine != null)
    //                {
    //                    result.Add(despatchLine);
    //                }
    //                else
    //                {
    //                    throw new NullReferenceException("An error occured updating the delivery line");
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        string errorMessage = $"Failed to bulk update delivery lines for BranchHeaderId: {lines.FirstOrDefault()?.DespatchLine!.BranchGoodsInHeaderId}. \n{ex.Message}";

    //        await _emailer.SendErrorAlert(errorMessage, cancellationToken);
    //    }

    //    return result;
    //}

    /// <summary>
    ///     Update a singular delivery line
    /// </summary>
    /// <param name="line"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<DespatchLineDto?> UpdateDeliveryLine(DespatchLineDto? line, CancellationToken cancellationToken = new CancellationToken())
    {
        DespatchLineDto? result = null;

        if (line == null || cancellationToken.IsCancellationRequested || _configuration == null || _emailer == null) return result;

        await Maximum50UpdatesToJobStatusAtOnce.WaitAsync(cancellationToken);

        try
        {
            using (SqlConnection conn = new SqlConnection(_configuration.IntranetConnectionString))
            {
                await conn.OpenAsync(cancellationToken);

                // Handle the split lines
                if (line.DespatchLine?.SplitDespatchLines?.Any() ?? false)
                {
                    List<DespatchLine> existingValues = line.DespatchLine.SplitDespatchLines
                        .Select(dl => new DespatchLine
                        {
                            Id = dl.Id,
                            BranchGoodsInHeaderId = dl.BranchGoodsInHeaderId,
                            ProductId = dl.ProductId,
                            QtyDelivered = dl.QtyDelivered,
                            QtyConfirmed = dl.QtyConfirmed,
                            PickLineId = dl.PickLineId
                        })
                        .ToList();

                    if (line.DespatchLine.QtyConfirmed is null)
                    {
                        foreach (var previousLine in existingValues)
                        {
                            var correspondingLine = line.DespatchLine.SplitDespatchLines.FirstOrDefault(l => l.Id == previousLine.Id);
                            if (correspondingLine?.QtyConfirmed is not null)
                            {
                                correspondingLine.QtyConfirmed = null;
                                using SqlDataReader reader_ = await UpdateDespatchLineQuery(conn, new() { Product = line.Product, DespatchLine = correspondingLine });
                            }
                        }
                    }
                    else
                    {
                        List<DespatchLine> sortedLinesByPickIdAscending = line.DespatchLine.SplitDespatchLines
                        .OrderBy(l => l.PickLineId.HasValue ? l.PickLineId.Value : int.MaxValue)
                        .ToList();

                        List<DespatchLine> sortedLinesByLargestDelivery = line.DespatchLine.SplitDespatchLines
                            .OrderByDescending(l => l.QtyDelivered)
                            .ToList();

                        var qtyConfirmedToUpdate = (int)line.DespatchLine.QtyConfirmed!;

                        foreach (var splitLine in sortedLinesByLargestDelivery)
                        {
                            if (splitLine.QtyDelivered <= qtyConfirmedToUpdate)
                            {
                                qtyConfirmedToUpdate -= (int)splitLine.QtyDelivered;
                                splitLine.QtyConfirmed = splitLine.QtyDelivered;
                            }
                            else
                            {
                                if (splitLine.QtyConfirmed is not null)
                                {
                                    splitLine.QtyConfirmed = 0;
                                }
                            }
                        }

                        if (qtyConfirmedToUpdate > 0)
                        {
                            for (int i = 0; i < sortedLinesByPickIdAscending.Count; i++)
                            {
                                var splitLine = sortedLinesByPickIdAscending[i];

                                if (qtyConfirmedToUpdate < 1)
                                {
                                    break;
                                }

                                if (i == sortedLinesByPickIdAscending.Count - 1)
                                {
                                    splitLine.QtyConfirmed += qtyConfirmedToUpdate;
                                    break;
                                }

                                if (splitLine.QtyConfirmed == splitLine.QtyDelivered)
                                {
                                    continue;
                                }

                                int toAdd = Math.Min((int)splitLine.QtyDelivered!, qtyConfirmedToUpdate);
                                qtyConfirmedToUpdate -= toAdd;
                                splitLine.QtyConfirmed = toAdd;
                            }
                        }

                        foreach (var previousLine in existingValues)
                        {
                            var lineToUpdate = line.DespatchLine.SplitDespatchLines.FirstOrDefault(l => l.Id == previousLine.Id);

                            if (lineToUpdate?.QtyConfirmed != previousLine?.QtyConfirmed)
                            {
                                using SqlDataReader reader_ = await UpdateDespatchLineQuery(conn, new() { Product = line.Product, DespatchLine = lineToUpdate });
                            }
                        }
                    }

                    result = line;
                }
                else
                {
                    // Original - Before implementing split lines
                    using SqlDataReader reader = await UpdateDespatchLineQuery(conn, line);
                    if (reader.HasRows)
                    {
                        while (await reader.ReadAsync())
                        {
                            result = await ParseDto(reader);
                        }
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            string errorMessage = $"UpdateDeliveryLine Exception. Failed to update delivery line for BranchHeaderId (SqlException): {line.DespatchLine?.BranchGoodsInHeaderId}. \n{ex.Message}";

            await _emailer.SendErrorAlert(errorMessage, cancellationToken);

            Log.Error(errorMessage);

            result = null;
        }
        catch (InvalidOperationException ex)
        {
            string errorMessage = $"UpdateDeliveryLine Exception. Timeout error when updating delivery line for BranchHeaderId: {line.DespatchLine?.BranchGoodsInHeaderId}. \n{ex.Message}";

            Log.Error(errorMessage);

            result = null;
        }
        catch (Exception ex)
        {
            string errorMessage = $"UpdateDeliveryLine Exception. Unexpected failure to update delivery line for BranchHeaderId: {line.DespatchLine?.BranchGoodsInHeaderId}. \n{ex.Message}";

            Log.Error(errorMessage);

            result = null;
        }
        finally
        {
            Maximum50UpdatesToJobStatusAtOnce.Release();
        }

        return result;
    }

    public async Task<List<DespatchLineDto>> GetDespatchLineDtosFromSpAsync(string despatchRef, CancellationToken ct = new CancellationToken())
    {
        List<BranchGoodsInLineModel> spResult = new();
        List<DespatchLineDto> result = new();

        if (_intranetSqlDataAccessClient is not null)
        {
            spResult = await _intranetSqlDataAccessClient.GetDespatchLinesByRefAsync(despatchRef, ct);
        }

        if (spResult.Any())
        {
            foreach (var line in spResult)
            {
                var dto = await ParseDtoFromSpGetDespatchLinesByRef(line, ct);
                result.Add(dto);
            }

            return result;
        }
        else
        {
            return result;
        }
    }

    /// <summary>
    ///     Get despatch headers that match the criteria
    /// </summary>
    /// <param name="conn"></param>
    /// <param name="despatchRef"></param>
    /// <param name="branchCode"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private static SqlDataReader DespatchHeaderQuery(
        SqlConnection conn, 
        string? despatchRef = null, 
        string? branchCode = null, 
        int? id = null, 
        bool isBoundary = false, 
        int getTopAmount = 10)
    {
        if (despatchRef == null && branchCode == null && id == null)
        {
            throw new ArgumentException("You must provide despatch information!");
        }

        string whereClause = string.Empty;

        using SqlCommand cmd = conn.CreateCommand();

        SqlParameter? param = null;

        if (id != null)
        {
            whereClause = "H.[Id] = @id";

            SqlParameter paramId = new SqlParameter();
            paramId.ParameterName = "@id";
            paramId.Direction = ParameterDirection.Input;
            paramId.SqlDbType = SqlDbType.Int;
            paramId.Value = id;

            param = paramId;
        }

        if (!string.IsNullOrWhiteSpace(despatchRef))
        {
            whereClause = "H.[DespatchRef] = @despatchRef";

            SqlParameter paramDesRef = new SqlParameter();
            paramDesRef.ParameterName = "@despatchRef";
            paramDesRef.Direction = ParameterDirection.Input;
            paramDesRef.SqlDbType = SqlDbType.NVarChar;
            //paramDesRef.Size = 8;
            paramDesRef.Value = despatchRef;
            param = paramDesRef;
        }

        if (!string.IsNullOrWhiteSpace(branchCode))
        {
            whereClause = "H.[Site] = @site";

            SqlParameter paramBranchCode = new SqlParameter();
            paramBranchCode.ParameterName = "@site";
            paramBranchCode.Direction = ParameterDirection.Input;
            paramBranchCode.SqlDbType = SqlDbType.NVarChar;
            paramBranchCode.Size = isBoundary ? 8 : 3;
            paramBranchCode.Value = branchCode;

            param = paramBranchCode;
        }

        bool isAdminList = string.IsNullOrWhiteSpace(whereClause);

        if (isAdminList)
        {
            whereClause = "H.[ConfSite] IS NULL AND H.[TranDateTime] >= @startDate";

            // Get last 7 days worth of deliveries
            DateTime startDate = DateTime.Today.Date.AddDays(-7);
            //startDate = new(2023, 9, 23); // local testing

            SqlParameter paramStartDate = new SqlParameter();
            paramStartDate.ParameterName = "@startDate";
            paramStartDate.Direction = ParameterDirection.Input;
            paramStartDate.SqlDbType = SqlDbType.DateTime;
            paramStartDate.Value = startDate;
            param = paramStartDate;
        }

        string sql = $"SELECT {(isAdminList ? "" : $" TOP {getTopAmount}")} H.*, (SELECT TOP 1 B.[Name] FROM [Branch] B WHERE B.[Branch] = H.[Site]) as [Branch] FROM [BranchGoodsInHeader] H WHERE {whereClause} ORDER BY H.[TranDateTime] DESC";
        cmd.CommandText = sql;

        if (param != null)
        {
            cmd.Parameters.Add(param);
        }

        return cmd.ExecuteReader();
    }

    private static SqlDataReader AdminDeliveryQuery(SqlConnection conn)
    {
        using (SqlCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = "[spBranchGoodsIn_AdminSelectList]";
            cmd.CommandType = CommandType.StoredProcedure;

            return cmd.ExecuteReader();
        }
    }

    /// <summary>
    ///     Update the confirmation data on a despatch header entry
    /// </summary>
    /// <param name="conn"></param>
    /// <param name="header"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private static async Task ConfirmDespatchHeaderQueryAsync(SqlConnection conn, DespatchHeader header, CancellationToken cancellationToken, bool isMissing)
    {
        string sql = $"UPDATE [BranchGoodsInHeader] SET [ConfOperationType] = 5, [ConfSite] = @confSite, [ConfDateTime] = @confDateTime, [ConfWho] = @confWho, [ConfFileType] = 'G', [ConfTranRef] = '001', [IsMissing] = @isMissing WHERE [Id] = @id";

        using (SqlCommand cmd = conn.CreateCommand())
        {
            // @confSite
            SqlParameter paramBranchCode = new SqlParameter();
            paramBranchCode.ParameterName = "@confSite";
            paramBranchCode.Direction = ParameterDirection.Input;
            paramBranchCode.SqlDbType = SqlDbType.NVarChar;
            paramBranchCode.Size = 3;
            paramBranchCode.Value = header.ConfSite;

            // @confDateTime
            SqlParameter paramConfDate = new SqlParameter();
            paramConfDate.ParameterName = "@confDateTime";
            paramConfDate.Direction = ParameterDirection.Input;
            paramConfDate.SqlDbType = SqlDbType.DateTime;
            paramConfDate.Value = header.ConfDateTime;

            // @confWho
            SqlParameter paramConfWho = new SqlParameter();
            paramConfWho.ParameterName = "@confWho";
            paramConfWho.Direction = ParameterDirection.Input;
            paramConfWho.SqlDbType = SqlDbType.NVarChar;
            paramConfWho.Size = 30;
            paramConfWho.Value = header.ConfWho;

            // @id
            SqlParameter paramId = new SqlParameter();
            paramId.ParameterName = "@id";
            paramId.Direction = ParameterDirection.Input;
            paramId.SqlDbType = SqlDbType.Int;
            paramId.Value = header.Id;

            // @isMissing
            SqlParameter paramIsMissing = new SqlParameter();
            paramIsMissing.ParameterName = "@isMissing";
            paramIsMissing.Direction = ParameterDirection.Input;
            paramIsMissing.SqlDbType = SqlDbType.Bit;
            paramIsMissing.Value = isMissing;

            cmd.CommandText = sql;
            cmd.Parameters.Add(paramBranchCode);
            cmd.Parameters.Add(paramConfDate);
            cmd.Parameters.Add(paramConfWho);
            cmd.Parameters.Add(paramId);
            cmd.Parameters.Add(paramIsMissing);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task ConfirmDespatchHeaderWithPendingQueryAsync(SqlConnection conn, DespatchHeader header, CancellationToken cancellationToken, bool isMissing, GoodsInStatus statusId)
    {
        string sql = $"UPDATE [BranchGoodsInHeader] SET [ConfOperationType] = 5, [ConfSite] = @confSite, [ConfDateTime] = @confDateTime, [ConfWho] = @confWho, [ConfFileType] = 'G', [ConfTranRef] = '001', [IsMissing] = @isMissing, [StatusId] = @statusId WHERE [Id] = @id";

        using (SqlCommand cmd = conn.CreateCommand())
        {
            // @confSite
            SqlParameter paramBranchCode = new SqlParameter();
            paramBranchCode.ParameterName = "@confSite";
            paramBranchCode.Direction = ParameterDirection.Input;
            paramBranchCode.SqlDbType = SqlDbType.NVarChar;
            paramBranchCode.Size = 3;
            paramBranchCode.Value = header.ConfSite;

            // @confDateTime
            SqlParameter paramConfDate = new SqlParameter();
            paramConfDate.ParameterName = "@confDateTime";
            paramConfDate.Direction = ParameterDirection.Input;
            paramConfDate.SqlDbType = SqlDbType.DateTime;
            paramConfDate.Value = header.ConfDateTime;

            // @confWho
            SqlParameter paramConfWho = new SqlParameter();
            paramConfWho.ParameterName = "@confWho";
            paramConfWho.Direction = ParameterDirection.Input;
            paramConfWho.SqlDbType = SqlDbType.NVarChar;
            paramConfWho.Size = 30;
            paramConfWho.Value = header.ConfWho;

            // @id
            SqlParameter paramId = new SqlParameter();
            paramId.ParameterName = "@id";
            paramId.Direction = ParameterDirection.Input;
            paramId.SqlDbType = SqlDbType.Int;
            paramId.Value = header.Id;

            // @isMissing
            SqlParameter paramIsMissing = new SqlParameter();
            paramIsMissing.ParameterName = "@isMissing";
            paramIsMissing.Direction = ParameterDirection.Input;
            paramIsMissing.SqlDbType = SqlDbType.Bit;
            paramIsMissing.Value = isMissing;

            // @statusId
            SqlParameter paramStatusId = new SqlParameter();
            paramStatusId.ParameterName = "@statusId";
            paramStatusId.Direction = ParameterDirection.Input;
            paramStatusId.SqlDbType = SqlDbType.Int;
            paramStatusId.Value = (int)statusId;

            cmd.CommandText = sql;
            cmd.Parameters.Add(paramBranchCode);
            cmd.Parameters.Add(paramConfDate);
            cmd.Parameters.Add(paramConfWho);
            cmd.Parameters.Add(paramId);
            cmd.Parameters.Add(paramIsMissing);
            cmd.Parameters.Add(paramStatusId);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    /// <summary>
    ///     Get all despatch lines by despatch reference
    /// </summary>
    /// <param name="conn"></param>
    /// <param name="despatchRef"></param>
    /// <returns></returns>
    private static SqlDataReader DespatchLineQuery(SqlConnection conn, string despatchRef)
    {
        using (SqlCommand cmd = conn.CreateCommand())
        {
            SqlParameter paramDesRef = new SqlParameter();
            paramDesRef.Direction = ParameterDirection.Input;
            paramDesRef.SqlDbType = SqlDbType.NVarChar;
            paramDesRef.ParameterName = "@despatchRef";
            paramDesRef.Size = 8;
            paramDesRef.Value = despatchRef;

            cmd.CommandText = "SELECT L.* FROM [BranchGoodsInLine] L WHERE L.[BranchGoodsInHeaderId] = (SELECT TOP 1 H.[Id] from [BranchGoodsInHeader] H WHERE H.[DespatchRef] = @despatchRef)";
            cmd.Parameters.Add(paramDesRef);
            cmd.CommandTimeout = 5; //Assume the call has failed if not success within 6 secs

            return cmd.ExecuteReader();
        }
    }

    /// <summary>
    ///     Update the SQL data for a despatch line
    /// </summary>
    /// <param name="conn"></param>
    /// <param name="line"></param>
    /// <returns></returns>
    private static async Task<SqlDataReader> UpdateDespatchLineQuery(SqlConnection conn, DespatchLineDto line)
    {
        using (SqlCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = "[spBranchGoodsIn_UpdateLine]";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", line.DespatchLine!.Id);
            cmd.Parameters.AddWithValue("@productId", line.Product?.SKU ?? line.DespatchLine.ProductId);
            cmd.Parameters.AddWithValue("@branchGoodsInHeaderId", line.DespatchLine.BranchGoodsInHeaderId);
            cmd.Parameters.AddWithValue("@qtyDelivered", line.DespatchLine.QtyDelivered);
            //cmd.Parameters.AddWithValue("@qtyConfirmed", line.DespatchLine.QtyConfirmed ?? 0);

            // Check for null and assign DBNull.Value if null
            // we want to update with null to re-enable auto pop on page reload
            if (line.DespatchLine.QtyConfirmed == null)
            {
                cmd.Parameters.AddWithValue("@qtyConfirmed", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@qtyConfirmed", line.DespatchLine.QtyConfirmed);
            }

            return await cmd.ExecuteReaderAsync();
        }
    }

    /// <summary>
    ///     Parse the despatch header data to an object
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    private DespatchHeader ParseHeader(SqlDataReader reader)
    {
        DespatchHeader result = new DespatchHeader();

        try
        {
            int.TryParse(reader["Id"] + "", out int id);
            DateTime.TryParse(reader["TranDateTime"] + "", out DateTime tranDateTime);

            result.Id = id;
            result.TranDateTime = tranDateTime;
            result.DespatchRef = reader["DespatchRef"] + "";
            result.Site = reader["Site"] + "";
            result.Who = reader["Who"] + "";
            result.PickNumber = reader["PickNumber"] + "";
            result.Branch = reader["Branch"] + "";
            result.IsMissing = reader["IsMissing"] == DBNull.Value ? null : (bool)reader["IsMissing"];
            result.StatusId = reader["StatusId"] == DBNull.Value ? null : (int)reader["StatusId"];


            string confSite = reader["ConfSite"] + "";
            string confWho = reader["ConfWho"] + "";

            if (DateTime.TryParse(reader["ConfDateTime"] + "", out DateTime confDateTime))
            {
                result.ConfDateTime = confDateTime;
            }

            if (!string.IsNullOrWhiteSpace(confSite))
            {
                result.ConfSite = confSite;
            }

            if (!string.IsNullOrWhiteSpace(confWho))
            {
                result.ConfWho = confWho;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        return result;
    }

    /// <summary>
    ///     Parse the despatch header data to an object
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    private DeliveryDTO ParseDeliveryDto(SqlDataReader reader)
    {
        DeliveryDTO result = new DeliveryDTO();

        try
        {
            int.TryParse(reader["DespatchHeaderId"] + "", out int id);
            DateTime.TryParse(reader["TranDateTime"] + "", out DateTime tranDateTime);

            result.DespatchHeaderId = id;
            result.TranDateTime = tranDateTime;
            result.DespatchRef = reader["DespatchRef"] + "";
            result.Site = reader["Site"] + "";
            result.Who = reader["Who"] + "";
            result.PickNumber = reader["PickNumber"] + "";
            result.Branch = reader["Branch"] + "";

            string confSite = reader["ConfSite"] + "";
            string confWho = reader["ConfWho"] + "";

            if (DateTime.TryParse(reader["ConfDateTime"] + "", out DateTime confDateTime))
            {
                result.ConfDateTime = confDateTime;
            }

            if (!string.IsNullOrWhiteSpace(confSite))
            {
                result.ConfSite = confSite;
            }

            if (!string.IsNullOrWhiteSpace(confWho))
            {
                result.ConfWho = confWho;
            }

            string totalExpectedQtyStr = reader["TotalExpectedQty"] + "";
            string totalConfirmedQtyStr = reader["TotalConfirmedQty"] + "";
            string totalExpectedCostStr = reader["TotalExpectedCost"] + "";
            string totalConfirmedCostStr = reader["TotalConfirmedCost"] + "";

            if (int.TryParse(totalExpectedQtyStr, out int totalExpectedQty))
            {
                result.TotalExpectedQty = totalExpectedQty;
            }

            if (int.TryParse(totalConfirmedQtyStr, out int totalConfirmedQty))
            {
                result.TotalConfirmedQty = totalConfirmedQty;
            }

            if (decimal.TryParse(totalExpectedCostStr, out decimal totalExpectedCost))
            {
                result.TotalExpectedCost = totalExpectedCost;
            }

            if (decimal.TryParse(totalConfirmedCostStr, out decimal totalConfirmedCost))
            {
                result.TotalConfirmedCost = totalConfirmedCost;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        return result;
    }

    /// <summary>
    ///     Parse the despatch line data to an object
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    private DespatchLine ParseLine(SqlDataReader reader)
    {
        DespatchLine result = new DespatchLine();

        int.TryParse(reader["Id"] + "", out int id);
        int.TryParse(reader["BranchGoodsInHeaderId"] + "", out int headerId);
        int.TryParse(reader["QtyDelivered"] + "", out int delivered);
        int.TryParse(reader["PickLineId"] + "", out int pickLineId);

        result.Id = id;
        result.ProductId = reader["ProductId"] + "";
        result.BranchGoodsInHeaderId = headerId;
        result.QtyDelivered = delivered;
        result.PickLineId = pickLineId;

        if (int.TryParse(reader["QtyConfirmed"] + "", out int confirmed))
        {
            result.QtyConfirmed = confirmed;
        }

        return result;
    }

    /// <summary>
    ///     Parse the despatch line and get the product data related to the line
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    private async Task<DespatchLineDto> ParseDto(SqlDataReader reader)
    {
        DespatchLineDto result = new()
        {
            DespatchLine = ParseLine(reader)
        };

        if (_product != null)
        {
            result.Product = await _product.FindProductBySku(result.DespatchLine.ProductId!, new CancellationToken());
        }

        return result;
    }

    private async Task<DespatchLineDto> ParseDtoFromSpGetDespatchLinesByRef(BranchGoodsInLineModel despatchLine, CancellationToken ct)
    {
        DespatchLineDto result = new()
        {
            DespatchLine = MapSpModelToDto(despatchLine)
        };

        if (_product != null)
        {
            result.Product = await _product.FindProductBySku(result.DespatchLine.ProductId!, ct);
        }

        return result;
    }

    private static DespatchLine MapSpModelToDto(BranchGoodsInLineModel model)
    {
        return new()
        {
            Id = model.Id,
            BranchGoodsInHeaderId = model.BranchGoodsInHeaderId,
            ProductId = model.ProductId,
            QtyDelivered = model.QtyDelivered,
            QtyConfirmed = model.QtyConfirmed,
            PickLineId = model.PickLineId
        };
    }
}