using Microsoft.Extensions.Diagnostics.HealthChecks;
using ChuDropship.Client.Interlink;
using Shared.MailService;

namespace ChuDropship.Infra.Health;

public sealed class InterlinkHealthCheck : IHealthCheck
{
    private readonly IInterlinkClient _interlinkClient;

    private readonly IMailService _mailService;

    public InterlinkHealthCheck(
        IInterlinkClient interlinkClient,
        IMailService mailService)
    {
        _interlinkClient = interlinkClient;
        _mailService = mailService;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken ct = new())
    {
        try
        {
            if (await _interlinkClient.Ping(ct))
            {
                return HealthCheckResult.Healthy();
            }
            _mailService.HealthCheckFailureInterlink("HealthCheck - Interlink client unhealthy", "Response returned false");
            return HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            _mailService.HealthCheckFailureInterlink("HealthCheck - Interlink client unhealthy", "Exception hit on call");
            return HealthCheckResult.Unhealthy(exception: ex);
        }
    }
}
