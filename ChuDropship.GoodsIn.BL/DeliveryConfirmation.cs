using Microsoft.Extensions.Options;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;
using ChuDropship.GoodsIn.Entities.Deliveries;
using ChuDropship.GoodsIn.Entities;
using ChuDropship.GoodsIn.Entities.Interlink;
using Shared.Model.SSMS;
using ChuDropship.Client.Interlink;
using Serilog;

namespace ChuDropship.GoodsIn.BL;

public interface IDeliveryConfirmation
{
    Task<ConfirmationResult> ConfirmDeliveryAsync(ConfirmationSummaryDTO confirmationSummary, CancellationToken cancellationToken);

    /// <summary>
    ///     Get persisted details about the confirmation, as  product prices in intranet table can change
    /// </summary>
    /// <param name="branchGoodsInHeaderId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    //Task<ConfirmationSummary?> GetSummary(int? branchGoodsInHeaderId, CancellationToken cancellationToken);

    Task<ConfirmationResult> ReportDeliveryMissing(int? branchGoodsInHeaderId, ConfirmationSummaryDTO confirmationSummary, CancellationToken cancellationToken);

    /// <summary>
    ///     Only for Admin area to call
    /// </summary>
    /// <param name="confirmationSummary"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    //Task<bool> SubmitToInterlink(ConfirmationSummaryDTO confirmationSummary, CancellationToken cancellationToken);
}

public class DeliveryConfirmation : IDeliveryConfirmation
{
    private readonly IInterlinkClient? _interlinkClient;
    private IEmailer? _emailer { get; set; }
    private IDespatches? _despatches { get; set; }
    private readonly IDeliveryConfirmationEmailer _deliveryConfirmationEmailer;
    private RetailBlConfiguration _configuration;

    public DeliveryConfirmation(
        IDeliveryConfirmationEmailer deliveryConfirmationEmailer,
        IOptionsMonitor<RetailBlConfiguration> configuration,
        IInterlinkClient? interlinkClient,
        IEmailer? emailer = null,
        IDespatches? despatches = null)
    {
        _deliveryConfirmationEmailer = deliveryConfirmationEmailer;
        _interlinkClient = interlinkClient;
        _emailer = emailer;
        _despatches = despatches;

        if (configuration != null)
        {
            configuration.OnChange(e => _configuration = e);

            _configuration = configuration.CurrentValue;
        }
    }

    public async Task<ConfirmationResult> ConfirmDeliveryAsync(ConfirmationSummaryDTO confirmationSummary, CancellationToken cancellationToken)
    {
        ConfirmationResult result = new();

        if (_despatches == null) result.AddErrorMessage("Despatch service is null.");
        if (_deliveryConfirmationEmailer == null) result.AddErrorMessage("Confirmation emailer service is null.");
        if (!confirmationSummary.Lines?.Any() ?? true) result.AddErrorMessage("No lines requested to update");

        // Exit if there are errors at this point
        if (!result.IsSuccessful)
        {
            return result;
        }

        try
        {
            // Update the header row
            await _despatches?.UpdateHeaderAsync(confirmationSummary.Header!, cancellationToken)!;

            // Update the despatch lines in bulk - not used
            //await _despatches?.BulkUpdateDeliveryLines(confirmationSummary.Lines!, cancellationToken)!; // commented out - currently cancelling token to tell list items to update

            // Persist the confirmation summary values, as the intranet product table price changes regularly
            //await SetConfirmationSummary(confirmationSummary.Data, cancellationToken);

            // remove lines with expected and confirmed 0
            if (confirmationSummary.Lines is not null)
            {
                confirmationSummary.Lines = GetCleanedConfirmationLines(confirmationSummary.Lines);
            }

            // refresh the data
            //confirmationSummary.Run();

            await TrySendEmailConfirmation(confirmationSummary, cancellationToken,
                confirmationSummary?.Header?.Site?.Contains("boundary", StringComparison.InvariantCultureIgnoreCase) ?? false);

            //if (!_configuration.TestMode)
            //{
            //    bool interlinkCallSuccessful = false;

            //    interlinkCallSuccessful = await SubmitToInterlink(confirmationSummary, cancellationToken); // cmt out when testing

            //    Log.Information($"Delivery Checker - Call to interlink is successful: {interlinkCallSuccessful}");
            //}
        }
        catch (Exception ex)
        {
            StringBuilder complexErrorMessage = new StringBuilder();
            complexErrorMessage.AppendLine(ex.Message);
            complexErrorMessage.AppendLine("</p><p><br/><br/>");
            complexErrorMessage.AppendLine("Is confirmationSummary null: ");
            complexErrorMessage.AppendLine(confirmationSummary == null ? "yes" : "no");
            complexErrorMessage.AppendLine("<br/>");

            complexErrorMessage.AppendLine("Is confirmationSummary Header null: ");
            complexErrorMessage.AppendLine(confirmationSummary!.Header == null ? "yes" : "no");
            complexErrorMessage.AppendLine("<br/>");

            complexErrorMessage.AppendLine("Is confirmationSummary Lines null: ");
            complexErrorMessage.AppendLine(confirmationSummary.Lines == null ? "yes" : "no");
            complexErrorMessage.AppendLine("<br/>");

            complexErrorMessage.AppendLine("<br/><br/></p><p>");
            complexErrorMessage.AppendLine(ex.InnerException?.Message);
            complexErrorMessage.AppendLine("</p><p>");
            complexErrorMessage.AppendLine(ex.StackTrace);

            await _emailer!.SendErrorAlert(complexErrorMessage.ToString(), cancellationToken);
            result.AddErrorMessage(ex.Message);

            throw;
        }

        return result;
    }

    public async Task<ConfirmationResult> ReportDeliveryMissing(int? branchGoodsInHeaderId, ConfirmationSummaryDTO confirmationSummary, CancellationToken cancellationToken)
    {
        ConfirmationResult result = new();

        if (_despatches == null) result.AddErrorMessage("Despatch service is null.");
        if (_deliveryConfirmationEmailer == null) result.AddErrorMessage("Confirmation emailer service is null.");
        if (cancellationToken.IsCancellationRequested || branchGoodsInHeaderId.HasValue == false) result.AddErrorMessage("Action to report missing delivery cancelled.");

        if (result.IsSuccessful)
        {
            try
            {
                if (_deliveryConfirmationEmailer != null && branchGoodsInHeaderId.HasValue)
                {
                    await _deliveryConfirmationEmailer.ReportMissingDelivery(branchGoodsInHeaderId.Value, cancellationToken); // cmt out when testing
                }

                // Update the header row
                await _despatches?.UpdateHeaderAsync(confirmationSummary.Header!, cancellationToken, true)!;

                // Persist the confirmation summary values, as the intranet product table price changes regularly
                //await SetConfirmationSummary(confirmationSummary.Data, cancellationToken);

                await Task.Delay(1900); // why? I forgot... But there was a reason
            }
            catch (Exception ex)
            {
                Log.Error($"{nameof(ReportDeliveryMissing)} has failed: {ex}");
                result.AddErrorMessage($"{nameof(ReportDeliveryMissing)} has failed: {ex}");
            }
        }

        return result;
    }

    private async Task<bool> CheckInterlinkServiceAvailability(CancellationToken cancellationToken)
    {
        try
        {
            return await _interlinkClient!.Ping(cancellationToken);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"{nameof(CheckInterlinkServiceAvailability)} failed to ping interlink");
            return false;
        }
    }

    private async Task SendInterlinkAlert(ConfirmationSummaryDTO confirmationSummary, CancellationToken cancellationToken)
    {
        try
        {
            await _emailer!.SendInterlinkAlert(confirmationSummary.Header!.DespatchRef!, cancellationToken);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"{nameof(SendInterlinkAlert)} failed to send alert");
        }
    }

    private async Task TrySendEmailConfirmation(ConfirmationSummaryDTO confirmationSummary, CancellationToken cancellationToken, bool isThirdParty = false)
    {
        try
        {
            await _deliveryConfirmationEmailer!.SendAsync(null, confirmationSummary, cancellationToken, isThirdParty);
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(TrySendEmailConfirmation)} failed to send email confirmation: {ex}");
        }
    }

    private async Task SetQuery(SqlConnection conn, ConfirmationSummary confirmation)
    {
        using (SqlCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = "[spBranchGoodsIn_InsertConfirmationSummary]";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@branchGoodsInHeaderId", confirmation.BranchGoodsInHeaderId);
            cmd.Parameters.AddWithValue("@totalExpectedQty", confirmation.TotalExpectedQty);
            cmd.Parameters.AddWithValue("@totalConfirmedQty", confirmation.TotalConfirmedQty);
            cmd.Parameters.AddWithValue("@totalExpectedCost", confirmation.TotalExpectedCost);
            cmd.Parameters.AddWithValue("@totalConfirmedCost", confirmation.TotalConfirmedCost);

            await cmd.ExecuteNonQueryAsync();
        }
    }

    private SqlDataReader SelectQuery(SqlConnection conn, int branchGoodsInHeaderId)
    {
        string sql = "[spBranchGoodsIn_SelectSummary]";

        using (SqlCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter branchParam = new SqlParameter();
            branchParam.ParameterName = "@branchGoodsInHeaderId";
            branchParam.Direction = ParameterDirection.Input;
            branchParam.DbType = DbType.Int32;
            branchParam.Value = branchGoodsInHeaderId;

            cmd.Parameters.Add(branchParam);

            return cmd.ExecuteReader();
        }
    }

    private ConfirmationSummary Parse(SqlDataReader reader)
    {
        ConfirmationSummary result = new ConfirmationSummary();

        if (int.TryParse(reader["Id"] + "", out int id))
        {
            result.Id = id;
        }

        if (int.TryParse(reader["BranchGoodsInHeaderId"] + "", out int branchGoodsInHeaderId))
        {
            result.BranchGoodsInHeaderId = branchGoodsInHeaderId;
        }

        if (int.TryParse(reader["TotalExpectedQty"] + "", out int totalExpectedQty))
        {
            result.TotalExpectedQty = totalExpectedQty;
        }

        if (int.TryParse(reader["TotalConfirmedQty"] + "", out int totalConfirmedQty))
        {
            result.TotalConfirmedQty = totalConfirmedQty;
        }

        if (decimal.TryParse(reader["TotalExpectedCost"] + "", out decimal totalExpectedCost))
        {
            result.TotalExpectedCost = totalExpectedCost;
        }

        if (decimal.TryParse(reader["TotalConfirmedCost"] + "", out decimal totalConfirmedCost))
        {
            result.TotalConfirmedCost = totalConfirmedCost;
        }

        return result;
    }

    private static List<DespatchLineDto> GetCleanedConfirmationLines(IEnumerable<DespatchLineDto> lines)
    {
        List<DespatchLineDto> result = new();

        foreach (DespatchLineDto line in lines.Where(l => l.DespatchLine is not null))
        {
            line.DespatchLine!.QtyConfirmed ??= 0;
            line.DespatchLine!.QtyDelivered ??= 0;

            if (line.DespatchLine.QtyDelivered != 0 || line.DespatchLine.QtyConfirmed != 0)
            {
                result.Add(line);
            }
        }

        return result;
    }
}
