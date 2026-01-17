using System.Net.Mail;
using Microsoft.Extensions.Options;
using Serilog;

namespace ChuDropship.GoodsIn.BL;

public interface IEmailer
{
    Task SendEmail(string to, string subject, string body, bool isImportant, bool isError, CancellationToken cancellationToken);

    Task SendEmailDeliveryChecker(string to, string subject, string body, bool isImportant, bool isError, CancellationToken cancellationToken, List<string>? toCCAsList = null, List<string>? toBCCAsList = null);

    /// <summary>
    ///     A very single use alert end point
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task SendInterlinkAlert(string despatchRef, CancellationToken cancellationToken);

    Task SendErrorAlert(string message, CancellationToken cancellationToken);

    Task SendTestEmailDeliveryChecker(MailMessage email);
}

public class Emailer : IEmailer
{
    private SmtpClient _smtpClient;
    private EmailerConfig? _configuration;

    private static readonly string FromEmail = "intranet@ChuDropship.co.uk";

    public Emailer(IOptionsMonitor<EmailerConfig> configuration)
    {
        _smtpClient = new SmtpClient("chu-co-uk.mail.protection.outlook.com");

        if (configuration != null)
        {
            configuration.OnChange(e => _configuration = e);

            _configuration = configuration.CurrentValue;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task SendInterlinkAlert(string despatchRef, CancellationToken cancellationToken)
    {
        string message =
            $"<p>The store has just reported confirmation for {despatchRef} but I can't send the data to interlink.</p>";

        // DRY
        await SendEmail("systems@ChuDropship.co.uk", "BranchGoodsIn cannot reach Interlink", message, true, true, cancellationToken);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="message"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task SendErrorAlert(string message, CancellationToken cancellationToken)
    {
        // DRY
        await SendEmail("systems@ChuDropship.co.uk", "BranchGoodsIn Error!", $"<p>{message}</p>", true, true, cancellationToken);
    }

    public async Task SendEmail(string to, string subject, string body, bool isImportant = false, bool isError = false, CancellationToken cancellationToken = new CancellationToken())
    {
        if (cancellationToken.IsCancellationRequested) return;

        List<string> toList = _configuration?.EmailTo?.ToList() ?? new List<string>() { "wil.chu@ChuDropship.co.uk" };
        List<string> ccList = _configuration?.CC?.ToList() ?? new List<string>();

        MailMessage email = new(FromEmail, string.IsNullOrWhiteSpace(to) ? string.Join(",", toList) : to);

        // Is important and is not an error - get CC list
        if (ccList.Any() && isImportant && !isError)
        {
            email.CC.Add(string.Join(",", ccList));
        }

        email.Subject = subject;
        email.Body = body;

        email.Priority = isImportant ? MailPriority.High : MailPriority.Normal;
        email.IsBodyHtml = true;

        //await _smtpClient.SendMailAsync(email);
        await Task.Delay(1);
    }

    public async Task SendEmailDeliveryChecker(
        string to, 
        string subject, 
        string body, 
        bool isImportant = false, 
        bool isError = false, 
        CancellationToken cancellationToken = new CancellationToken(), 
        List<string>? toCCAsList = null, 
        List<string>? toBCCAsList = null)
    {
        if (cancellationToken.IsCancellationRequested) return;

        MailMessage email = new(FromEmail, to);

        if (toCCAsList is not null)
        {
            email.CC.Add(string.Join(",", toCCAsList));
        }

        if (toBCCAsList is not null)
        {
            email.Bcc.Add(string.Join(",", toBCCAsList));
        }

        email.Subject = subject;
        email.Body = body;

        email.Priority = isImportant ? MailPriority.High : MailPriority.Normal;
        email.IsBodyHtml = true;

        Log.Information($"Delivery Checker - Sending confirm email with subject: {subject}");
        await _smtpClient.SendMailAsync(email);
    }

    public async Task SendTestEmailDeliveryChecker(MailMessage email)
    {
        await _smtpClient.SendMailAsync(email);
    }
}
