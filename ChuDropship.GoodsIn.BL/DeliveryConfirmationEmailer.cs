using System.Text;
using Microsoft.Extensions.Options;
using ChuDropship.GoodsIn.Entities.Deliveries;
using ChuDropship.GoodsIn.Entities;
using Shared.Model.SSMS;
using Serilog;
using System.Net.Mail;

namespace ChuDropship.GoodsIn.BL;

public interface IDeliveryConfirmationEmailer
{
    Task SendAsync(int? id, ConfirmationSummaryDTO? confirmationSummary, CancellationToken cancellationToken, bool isThirdParty = false);
    
    Task<bool> ReportMissingDelivery(int despatchId, CancellationToken cancellationToken);
}

public class DeliveryConfirmationEmailer : IDeliveryConfirmationEmailer
{
    private readonly IEmailer _emailer;
    private readonly IDespatches _despatches;
    private readonly IBranches _branches;
    private DeliveryCheckerConfig? _configuration;

    private static string[] _tableColumnTitles = new string[4]
        { "Stock Code", "Description", "Qty Expected", "Qty Confirmed" };

    public DeliveryConfirmationEmailer(IOptionsMonitor<DeliveryCheckerConfig> configuration, IEmailer emailer,
        IDespatches despatches, IBranches branches)
    {
        _emailer = emailer;
        _despatches = despatches;
        _branches = branches;

        if (configuration != null)
        {
            configuration.OnChange(e => _configuration = e);

            _configuration = configuration.CurrentValue;
        }
    }

    public async Task SendAsync(
        int? id = null, 
        ConfirmationSummaryDTO? confirmationSummary = null,
        CancellationToken cancellationToken = new CancellationToken(), 
        bool isThirdParty = false)
    {
        if (cancellationToken.IsCancellationRequested) return;

        if (id == null && confirmationSummary == null)
        {
            throw new ArgumentException("Provide either a despatch id or despatch header to send an email");
        }
        else if (id != null && confirmationSummary == null)
        {
            DespatchHeader? headerData = await _despatches.GetDespatchByIdAsync(id, cancellationToken);

            if (headerData == null) return; // Just give up at this point.. should log

            // Gets data out of the database... this may or MAY NOT contain QtyConfirmed information.
            List<DespatchLineDto> lineData =
                await _despatches.GetDespatchLineDtosAsync(headerData.DespatchRef!, cancellationToken);

            confirmationSummary = new ConfirmationSummaryDTO(headerData, lineData);
        }

        if (confirmationSummary?.Header == null || confirmationSummary?.Lines == null ||
            cancellationToken.IsCancellationRequested) return;

        // Begin constructing email - Get all data fresh. Use working logic to build around what wasn't working
        // Refactoring due to Sherbourne email not flagging as discrepancy: Delivery 144 DS246858 confirmed (15/12/2023)
        // Properties in ConfirmationSummaryDTO not matching with the correct data coming from IEnumerable<DespatchLineDto>? Lines
        List<DespatchLineDto> missingItemsList = confirmationSummary.Lines!
            .Where(p => (p.DespatchLine!.QtyConfirmed ?? 0) == 0 && p.DespatchLine!.QtyDelivered > 0)
            .OrderBy(p => p.Product!.SKU).ToList();

        List<DespatchLineDto> differentItemsList = confirmationSummary.Lines!.Where(p =>
            (p.DespatchLine!.QtyConfirmed ?? 0) > 0 &&
            (p.DespatchLine.QtyConfirmed ?? 0) != p.DespatchLine.QtyDelivered).OrderBy(p => p.Product!.SKU).ToList();

        List<DespatchLineDto> expectedItemsList = confirmationSummary.Lines!
            .Where(p => (p.DespatchLine!.QtyConfirmed ?? 0) == p.DespatchLine.QtyDelivered).OrderBy(p => p.Product!.SKU)
            .ToList();


        int totalMissingExpected = missingItemsList.Sum(p => p.DespatchLine!.QtyDelivered ?? 0);
        int totalMissingReceived = missingItemsList.Sum(p => p.DespatchLine!.QtyConfirmed ?? 0);

        int totalDifferentExpected = differentItemsList.Sum(p => p.DespatchLine!.QtyDelivered ?? 0);
        int totalDifferentReceived = differentItemsList.Sum(p => p.DespatchLine!.QtyConfirmed ?? 0);

        int totalExpectedExpected = expectedItemsList.Sum(p => p.DespatchLine!.QtyDelivered ?? 0);
        int totalExpectedReceived = expectedItemsList.Sum(p => p.DespatchLine!.QtyConfirmed ?? 0);

        var hasDiscrepancy = missingItemsList.Any() || differentItemsList.Any();

        // construct item totals
        int totalExpected = totalMissingExpected + totalDifferentExpected + totalExpectedExpected;
        int totalConfirmed = totalMissingReceived + totalDifferentReceived + totalExpectedReceived;

        // construct cost totals
        decimal totalExpectedValue = 0;
        decimal totalConfirmedValue = 0;

        List<double> expectedCalcItems = confirmationSummary.Lines!.Select(d =>
        {
            if (double.TryParse(d.Product!.Price!.Value * d.DespatchLine!.QtyDelivered!.Value + "", out double res))
            {
                return res;
            }

            return 0;
        }).ToList();

        if (decimal.TryParse(expectedCalcItems.Sum(d => d) + "", out decimal expectedValue))
        {
            totalExpectedValue = expectedValue;
        }

        List<double> confirmedCalcItems = confirmationSummary.Lines!
            .Select(d => d.Product!.Price * d.DespatchLine!.QtyConfirmed ?? 0).ToList();

        if (decimal.TryParse(confirmedCalcItems.Sum(d => d) + "", out decimal confirmedValue))
        {
            totalConfirmedValue = confirmedValue;
        }

        // build email new
        string body = await BuildEmailBodyNew(
            confirmationSummary,
            missingItemsList,
            differentItemsList,
            expectedItemsList,
            totalExpected,
            totalConfirmed,
            totalExpectedValue,
            totalConfirmedValue,
            cancellationToken);


        //*** END OF REFACTOR - Comment out if experiencing issues and comment in the old way below ***

        // build email old
        //string body2 = await BuildEmailBody(confirmationSummary, cancellationToken);

        //test emailer
        //MailMessage email = new("intranet@ChuDropship.co.uk", "wil.chu@ChuDropship.co.uk");
        //email.Subject = "testing DC conf mail before";
        //email.Body = body;
        //email.IsBodyHtml = true;
        //await _emailer.SendTestEmailDeliveryChecker(email);

        if (cancellationToken.IsCancellationRequested) return;

        string subject =
            $"Delivery {confirmationSummary.Header.Site} {confirmationSummary.Header.DespatchRef} confirmed";

        List<string>? ccToEmailAsList = null;
        List<string> bccToEmailAsList = new();

        if (hasDiscrepancy)
        {
            subject += " (DISCREPANCY)";

            ccToEmailAsList = _configuration?.CC?.ToList() ?? new List<string>()
                { "chloe.lyman@ChuDropship.co.uk", "deborah.parish@ChuDropship.co.uk", "simon.hayden@ChuDropship.co.uk" };
        }

        bccToEmailAsList.Add("support@ChuDropship.co.uk");

        string toBranch = $"Epos{confirmationSummary.Header.Site}@ChuDropship.co.uk";

        List<string> toList = _configuration?.EmailTo?.ToList() ?? new List<string>()
            { "wil.chu@ChuDropship.co.uk" };

        if (!isThirdParty)
        {
            toList.Add(toBranch);
        }

        var to = string.Join(",", toList);

        // Finally, Send the email
        await _emailer.SendEmailDeliveryChecker(
            to, subject, body, hasDiscrepancy, false, cancellationToken, ccToEmailAsList, bccToEmailAsList);
    }

    public async Task<bool> ReportMissingDelivery(int despatchId, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested) return false;

        DespatchHeader? headerData = await _despatches.GetDespatchByIdAsync(despatchId, cancellationToken);

        if (headerData == null) return false;

        string subject =
            $"Missing delivery {headerData.Site} {headerData.DespatchRef}";
        
        string toBranch = $"Epos{headerData.Site}@ChuDropship.co.uk";

        List<string> toList = _configuration?.EmailTo?.ToList() ?? new List<string>()
            { "wil.chu@ChuDropship.co.uk" };

        toList.Add(toBranch);

        var to = string.Join(",", toList);

        var ccToEmailAsList = _configuration?.CC?.ToList() ?? new List<string>()
                { "chloe.lyman@ChuDropship.co.uk", "deborah.parish@ChuDropship.co.uk", "simon.hayden@ChuDropship.co.uk" };

        string body = $"{headerData.Site} have reported delivery with reference '{headerData.DespatchRef}' as missing.";

        // if setting to as null will force the method to get the to list from config
        await _emailer.SendEmailDeliveryChecker(to, subject, body, true, false, cancellationToken,
            ccToEmailAsList);

        return true;
    }

    /// <summary>
    ///     Build the email body
    /// </summary>
    /// <param name="confirmationSummary"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private async Task<string> BuildEmailBody(ConfirmationSummaryDTO confirmationSummary, CancellationToken cancellationToken)
    {
        Branch? branch = await _branches.GetBranchByCodeAsync(confirmationSummary.Header!.Site!, cancellationToken);

        StringBuilder result = new();
        result.Append("<body>");

        result.Append(GetEmailHeader(confirmationSummary.Header, branch, cancellationToken));
        result.Append("<br />");

        result.Append(BuildSummaryTable(confirmationSummary.Data));
        result.Append("<br />");

        result.Append("<table cellpadding='5' cellspacing='0' style='border-style:none;'>");

        // Missing items
        //   Ordered by Stock Code order as requested by Debbie 28/11/2022 16:19 via email to Craig
        List<DespatchLineDto> missingItems = confirmationSummary.Lines!.Where(p => (p.DespatchLine!.QtyConfirmed ?? 0) == 0 && p.DespatchLine!.QtyDelivered > 0).OrderBy(p => p.Product!.SKU).ToList();
        result.Append(GetTable("NOT RECEIVED", DespatchTableType.Missing, missingItems, cancellationToken));

        // Differences
        //   Ordered by Stock Code order as requested by Debbie 28/11/2022 16:19 via email to Craig
        List<DespatchLineDto> differentItems = confirmationSummary.Lines!.Where(p =>
            (p.DespatchLine!.QtyConfirmed ?? 0) > 0 &&
            (p.DespatchLine.QtyConfirmed ?? 0) != p.DespatchLine.QtyDelivered).OrderBy(p => p.Product!.SKU).ToList();
        result.Append(GetTable("RECEIVED DIFFERENT", DespatchTableType.Different, differentItems, cancellationToken));

        // As expected
        //   Ordered by Stock Code order as requested by Debbie 28/11/2022 16:19 via email to Craig
        List<DespatchLineDto> expectedItems = confirmationSummary.Lines!
            .Where(p => (p.DespatchLine!.QtyConfirmed ?? 0) == p.DespatchLine.QtyDelivered).OrderBy(p => p.Product!.SKU).ToList();
        result.Append(GetTable("RECEIVED EXPECTED", DespatchTableType.Expected, expectedItems, cancellationToken));

        result.Append("</table></body>");
        return result.ToString();
    }

    private async Task<string> BuildEmailBodyNew(
        ConfirmationSummaryDTO confirmationSummary,
        List<DespatchLineDto> missingItems,
        List<DespatchLineDto> differentItems,
        List<DespatchLineDto> expectedItems,
        int totalExpectedQty,
        int totalConfirmedQty,
        decimal totalExpectedCost,
        decimal totalConfirmedCost,
        CancellationToken cancellationToken)
    {
        Branch? branch = await _branches.GetBranchByCodeAsync(confirmationSummary.Header!.Site!, cancellationToken);

        StringBuilder result = new();
        result.Append("<body>");

        result.Append(GetEmailHeader(confirmationSummary.Header, branch, cancellationToken));
        result.Append("<br />");

        result.Append(BuildSummaryTableNew(confirmationSummary.Data, totalExpectedQty, totalConfirmedQty, totalExpectedCost, totalConfirmedCost));
        result.Append("<br />");

        result.Append("<table cellpadding='5' cellspacing='0' style='border-style:none;'>");

        // Missing items
        //   Ordered by Stock Code order as requested by Debbie 28/11/2022 16:19 via email to Craig
        //List<DespatchLineDto> missingItems = confirmationSummary.Lines!.Where(p => (p.DespatchLine!.QtyConfirmed ?? 0) == 0 && p.DespatchLine!.QtyDelivered > 0).OrderBy(p => p.Product!.SKU).ToList();
        result.Append(GetTable("NOT RECEIVED", DespatchTableType.Missing, missingItems, cancellationToken));

        // Differences
        //   Ordered by Stock Code order as requested by Debbie 28/11/2022 16:19 via email to Craig
        //List<DespatchLineDto> differentItems = confirmationSummary.Lines!.Where(p =>
        //    (p.DespatchLine!.QtyConfirmed ?? 0) > 0 &&
        //    (p.DespatchLine.QtyConfirmed ?? 0) != p.DespatchLine.QtyDelivered).OrderBy(p => p.Product!.SKU).ToList();
        result.Append(GetTable("RECEIVED DIFFERENT", DespatchTableType.Different, differentItems, cancellationToken));

        // As expected
        //   Ordered by Stock Code order as requested by Debbie 28/11/2022 16:19 via email to Craig
        //List<DespatchLineDto> expectedItems = confirmationSummary.Lines!
        //    .Where(p => (p.DespatchLine!.QtyConfirmed ?? 0) == p.DespatchLine.QtyDelivered).OrderBy(p => p.Product!.SKU).ToList();
        result.Append(GetTable("RECEIVED EXPECTED", DespatchTableType.Expected, expectedItems, cancellationToken));

        result.Append("</table></body>");
        return result.ToString();
    }

    private static string BuildSummaryTable(ConfirmationSummary summary)
    {
        StringBuilder result = new();

        // Open table
        result.Append("<table cellpadding='5' cellspacing='0' style='border-collapse: collapse;color:black;Font-family: Arial, sans-serif;font-size:8px;'>");

        // Titles
        result.Append("<tr style='background-color:LightGrey;'>");
        result.Append("<th>&nbsp;</th><th>Expected</th><th>Confirmed</th>");
        result.Append("</tr>");

        // Item row
        result.Append("<tr><th style='background-color:LightGrey;'>Items</th><td style='text-align:center;'>");
        result.Append(summary.TotalExpectedQty);
        result.Append("</td><td style='text-align:center;'>");
        result.Append(summary.TotalConfirmedQty);
        result.Append("</td></tr>");

        // Cost row
        result.Append("<tr><th style='background-color:LightGrey;'>Value</th><td style='text-align:center;'>");
        result.Append(summary.TotalExpectedCost?.ToString("C"));
        result.Append("</td><td style='text-align:center;'>");
        result.Append(summary.TotalConfirmedCost?.ToString("C"));
        result.Append("</td></tr>");

        // Close table
        result.Append("</table>");

        return result.ToString();
    }

    private static string BuildSummaryTableNew(
        ConfirmationSummary summary,
        int totalExpectedQty,
        int totalConfirmedQty,
        decimal totalExpectedCost,
        decimal totalConfirmedCost)
    {
        StringBuilder result = new();

        // Open table
        result.Append("<table cellpadding='5' cellspacing='0' style='border-collapse: collapse;color:black;Font-family: Arial, sans-serif;font-size:8px;'>");

        // Titles
        result.Append("<tr style='background-color:LightGrey;'>");
        result.Append("<th>&nbsp;</th><th>Expected</th><th>Confirmed</th>");
        result.Append("</tr>");

        // Item row
        result.Append("<tr><th style='background-color:LightGrey;'>Items</th><td style='text-align:center;'>");
        result.Append(totalExpectedQty);
        result.Append("</td><td style='text-align:center;'>");
        result.Append(totalConfirmedQty);
        result.Append("</td></tr>");

        // Cost row
        result.Append("<tr><th style='background-color:LightGrey;'>Value</th><td style='text-align:center;'>");
        result.Append(totalExpectedCost.ToString("C"));
        result.Append("</td><td style='text-align:center;'>");
        result.Append(totalConfirmedCost.ToString("C"));
        result.Append("</td></tr>");

        // Close table
        result.Append("</table>");

        try
        {
            string logInfo = $"Delivery Checker Confirmation Summary - TotalExpectedQty: new({totalExpectedQty}) old({summary.TotalExpectedQty}), TotalConfirmedQty: new({totalConfirmedQty}) old({summary.TotalConfirmedQty}), TotalExpectedCost: new({totalExpectedCost:C}) old({summary.TotalExpectedCost:C}), TotalConfirmedCost: new({totalConfirmedCost:C}) old({summary.TotalConfirmedCost:C})";

            Log.Information(logInfo);
        }
        catch (Exception)
        {
            // dont care
        }

        return result.ToString();
    }

    /// <summary>
    ///     The email body header element
    /// </summary>
    /// <param name="headerDetail"></param>
    /// <param name="branch"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private static string GetEmailHeader(DespatchHeader headerDetail, Branch? branch, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested) return string.Empty;

        StringBuilder result = new();

        result.Append("<table cellpadding='5' cellspacing='0'>");
        result.Append("<tr style='Font-family:Arial,sans-serif;font-size:8px;'><td align='left'>");
        result.Append("<b>Branch:</b>&nbsp;");
        result.Append(branch?.Name);
        result.Append("&nbsp;-&nbsp;");
        result.Append(branch?.BranchCode ?? headerDetail.Site);
        result.Append("&nbsp;&nbsp;<b>Date Confirmed:</b>&nbsp;");
        result.Append(headerDetail.ConfDateTime?.ToShortDateString());
        result.Append("&nbsp;&nbsp;<b>Assistant:&nbsp;</b>");
        result.Append(headerDetail.ConfWho);
        result.Append("</td></tr></table>");

        return result.ToString();
    }

    /// <summary>
    ///     Build a table of data for delivery information
    /// </summary>
    /// <param name="title"></param>
    /// <param name="productLines"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private string GetTable(string title, DespatchTableType tableType, List<DespatchLineDto> productLines, CancellationToken cancellationToken)
    {
        if (!productLines.Any() || cancellationToken.IsCancellationRequested) return string.Empty;

        int totalExpected = productLines.Sum(p => p.DespatchLine!.QtyDelivered ?? 0);
        int totalReceived = productLines.Sum(p => p.DespatchLine!.QtyConfirmed ?? 0);

        StringBuilder result = new();

        // Main title
        result.Append("<tr style='background-color:");

        switch (tableType)
        {
            case DespatchTableType.Missing:
                result.Append("red;color:white;");
                break;
            case DespatchTableType.Different:
                result.Append("orange;color:white;");
                break;
            case DespatchTableType.Expected:
            default:
                result.Append("green;color:white;");
                break;
        }

        result.Append("Font-family:Arial,sans-serif;font-size:8px;'>");
        result.Append("<td align='left'>&nbsp;</td><td align='left'>");
        result.Append(title);
        result.Append("</td><td align='center'>&nbsp;</td><td align='center'>&nbsp;</td></tr>");

        // Sub titles
        result.Append(
            "<tr style='background-color:LightGrey;color:black;Font-family: Arial, sans-serif;font-size:8px;'>");

        foreach (string colTitle in _tableColumnTitles)
        {
            result.Append("<td align='left'><b>");
            result.Append(colTitle);
            result.Append("</b></td>");
        }

        result.Append("</tr>");

        // Table body
        foreach (DespatchLineDto line in productLines.ToList())
        {
            if (cancellationToken.IsCancellationRequested) break;

            result.Append(GetProductTableRow(line));
        }

        // Footer
        result.Append("<tr style='Font-family: Arial, sans-serif;font-size:8px;'>");
        result.Append("<td colspan='2' align='right'><b>");
        result.Append(title);
        result.Append(" TOTAL</b></td><td align='center'>");
        result.Append(totalExpected);
        result.Append("</td><td align='center'>");
        result.Append(totalReceived);
        result.Append("</td></tr>");

        // Blank rows to make space
        result.Append("<tr><td colspan='4'><p>&nbsp;</p></td></tr>");
        return result.ToString();
    }

    /// <summary>
    ///     Get single product line
    /// </summary>
    /// <param name="line"></param>
    /// <returns></returns>
    private string GetProductTableRow(DespatchLineDto line)
    {
        StringBuilder result = new();

        result.Append("<tr style='Font-family: Arial, sans-serif;font-size:8px;'><td align='left'>");
        result.Append(line.Product!.SKU);
        result.Append("</td><td align='left'>");
        result.Append(line.Product.ProductName);
        result.Append("</td><td align='center'>");
        result.Append(line.DespatchLine!.QtyDelivered);
        result.Append("</td><td align='center'>");
        result.Append(line.DespatchLine.QtyConfirmed);
        result.Append("</td></tr>");

        return result.ToString();
    }
}
