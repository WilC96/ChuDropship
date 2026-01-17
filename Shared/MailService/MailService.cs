using Microsoft.Extensions.Logging;
using System.Net.Mail;
using System.Xml.Serialization;

namespace Shared.MailService;

public interface IMailService
{
    void SendEmailOnOpeningHoursUpdate(
        string openingHoursMessageSubject,
        string openingHoursUpdatedMessage);

    void SendEmailOnLocalStorageFetchFailure(
        string deliveryCheckerErrorMessageSubject,
        string deliveryCheckerErrorMessage);

    void HealthCheckFailureOpeningTimes(
        string healthCheckFailureMessageSubject,
        string healthCheckFailureMessage);

    void HealthCheckFailureInterlink(
        string healthCheckFailureMessageSubject,
        string healthCheckFailureMessage);
}

public class MailService : IMailService
{
    private readonly ILogger<MailService> _logger;

    public MailService(ILogger<MailService> logger)
    {
        this._logger = logger;
    }

    public void SendEmailOnOpeningHoursUpdate(
        string openingHoursMessageSubject,
        string openingHoursUpdatedMessage)
    {
        using var mail = new MailMessage("Chu-OpeningHours@ChuDropship.co.uk", "webdev@ChuDropship.co.uk");

        mail.To.Add("Jane.Coulthard@ChuDropship.co.uk");
        mail.To.Add("wil.chu@ChuDropship.co.uk");

        mail.Subject = openingHoursMessageSubject;
        mail.Body = openingHoursUpdatedMessage;

        //using var client = new SmtpClient("smtp1.vsl-net.com", 25); old email
        using var client = new SmtpClient("chu-co-uk.mail.protection.outlook.com", 25);

        client.DeliveryMethod = SmtpDeliveryMethod.Network;
        client.UseDefaultCredentials = false;

        //TrySendEmail(client, mail);
    }

    public void SendEmailOnLocalStorageFetchFailure(
        string deliveryCheckerErrorMessageSubject,
        string deliveryCheckerErrorMessage)
    {
        using var mail = new MailMessage("Chu-GoodsIn@ChuDropship.co.uk", "webdev@ChuDropship.co.uk");

        //mail.To.Add("craig.avison-maher@ChuDropship.co.uk"); craig to uncomment
        mail.To.Add("wil.chu@ChuDropship.co.uk");

        mail.Subject = deliveryCheckerErrorMessageSubject;
        mail.Body = deliveryCheckerErrorMessage;

        using var client = new SmtpClient("chu-co-uk.mail.protection.outlook.com", 25);

        client.DeliveryMethod = SmtpDeliveryMethod.Network;
        client.UseDefaultCredentials = false;

        //TrySendEmail(client, mail);
    }

    public void HealthCheckFailureOpeningTimes(
        string healthCheckFailureMessageSubject,
        string healthCheckFailureMessage)
    {
        using var mail = new MailMessage("Chu-OpeningHours@ChuDropship.co.uk", "webdev@ChuDropship.co.uk");

        mail.To.Add("wil.chu@ChuDropship.co.uk");

        mail.Subject = healthCheckFailureMessageSubject;
        mail.Body = healthCheckFailureMessage;

        using var client = new SmtpClient("chu-co-uk.mail.protection.outlook.com", 25);

        client.DeliveryMethod = SmtpDeliveryMethod.Network;
        client.UseDefaultCredentials = false;

        //TrySendEmail(client, mail);
    }

    public void HealthCheckFailureInterlink(
        string healthCheckFailureMessageSubject,
        string healthCheckFailureMessage)
    {
        using var mail = new MailMessage("Chu-Interlink@ChuDropship.co.uk", "webdev@ChuDropship.co.uk");

        mail.To.Add("wil.chu@ChuDropship.co.uk");

        mail.Subject = healthCheckFailureMessageSubject;
        mail.Body = healthCheckFailureMessage;

        using var client = new SmtpClient("chu-co-uk.mail.protection.outlook.com", 25);

        client.DeliveryMethod = SmtpDeliveryMethod.Network;
        client.UseDefaultCredentials = false;

        //TrySendEmail(client, mail);
    }

    private void TrySendEmail(SmtpClient client, MailMessage mail)
    {
        try
        {
            client.Send(mail);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to send notification email: {ex}");
        }
    }
}
