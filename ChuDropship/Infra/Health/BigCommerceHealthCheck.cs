using Microsoft.Extensions.Diagnostics.HealthChecks;
using ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;
using Shared.MailService;

namespace ChuDropship.Infra.Health;

public sealed class BigCommerceHealthCheck : IHealthCheck
{
    // using location requestor to check BC
    private readonly ILocationClient _locationClient;

    private readonly IMailService _mailService;

    public BigCommerceHealthCheck(
        ILocationClient locationClient,
        IMailService mailService)
    {
        _locationClient = locationClient;
        _mailService = mailService;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken ct = new())
    {
        try
        {
            var locations = await _locationClient.GetLocationsAsync(ct);

            if (locations is null || !locations.Any())
            {
                _mailService.HealthCheckFailureOpeningTimes("HealthCheck - BC client unhealthy", "Location client returning with null or empty list");
                return HealthCheckResult.Unhealthy();
            }
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            _mailService.HealthCheckFailureOpeningTimes("HealthCheck - BC client unhealthy", "Exception hit on call");
            return HealthCheckResult.Unhealthy(exception: ex);
        }
    }
}
