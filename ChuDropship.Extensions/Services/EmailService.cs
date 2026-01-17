using Serilog;
using System.Net.Mail;
using System.Reflection.Metadata.Ecma335;

namespace ChuDropship.Extensions.Services;

public interface IEmailService
{
    public Task SendEmailIsmSubmittedAsync(
        int? headerId,
        string? siteFrom,
        string? siteFromLabel,
        string? siteTo,
        string? siteToLabel,
        int? totalUnits,
        decimal? totalValue,
        string? createdBy,
        string? description,
        CancellationToken ct);
}

public sealed class EmailService : IEmailService
{
    private SmtpClient _smtpClient;

    private static readonly string FromEmail = "intranet@ChuDropship.co.uk";

    public EmailService()
    {
        _smtpClient = new SmtpClient("chu-co-uk.mail.protection.outlook.com");
    }

    public async Task SendEmailIsmSubmittedAsync(
        int? headerId,
        string? siteFrom,
        string? siteFromLabel,
        string? siteTo,
        string? siteToLabel,
        int? totalUnits,
        decimal? totalValue,
        string? createdBy,
        string? description,
        CancellationToken ct)
    {
        try
        {
            //List<string> toList = new() { "wil.chu@ChuDropship.co.uk" };
            //string toBranch = $"Epos{createdBy?.Trim()}@ChuDropship.co.uk";
            List<string> toList = new() { "will123@outlook.com" };
            string toBranch = $"Epos123{createdBy?.Trim()}@bob.co.uk";

            toList.Add(toBranch);

            if (createdBy?.Contains("KILNFARM", StringComparison.InvariantCultureIgnoreCase) ?? false)
            {
                //toList = ["webdev@ChuDropship.co.uk"];
                toList = ["bob@bob.co.uk"];
            }

            // test
            //toList = new() { "wil.chu@ChuDropship.co.uk" };

            var ismName = $"ISM{headerId?.ToString().PadLeft(7, '0')}";

            MailMessage email = new(FromEmail, string.Join(",", toList))
            {
                Subject = $"{ismName} Submitted. From {siteFromLabel} to {siteToLabel}. {DateTime.Now}",
                Body = $@"
                Your ISM has been submitted at {DateTime.Now}.

                Summary:
                - Branch Code: {createdBy}
                - ISM: {ismName}
                - Total Units: {totalUnits}
                - Total Value: {totalValue}
                - Submission Time: {DateTime.Now}
                - Description: {description}

                To view the summary, please follow this link:
                http://intranet.ChuDropship.local/RetailPortal/ISM/Home?id={headerId}
                "
            };

            //await _smtpClient.SendMailAsync(email, ct);
            await Task.Delay(1);
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(SendEmailIsmSubmittedAsync)} Errored: {ex.Message}");
        }
    }
}
