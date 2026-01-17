using Shared.StateContainers.OpeningTimes.StateServices;

namespace Shared.StateContainers.OpeningTimes;

public record QuotaState
{
    private readonly IQuotaService _quotaService;

    public event Action? OnQuotaLimitChanged;

    public QuotaState(IQuotaService quotaService)
    {
        _quotaService = quotaService;
    }

    public void UseQuota()
    {
        _quotaService.UseQuota();
        OnQuotaLimitChanged?.Invoke();
    }

    public int GetQuota()
    {
        return _quotaService.GetQuota();
    }
}