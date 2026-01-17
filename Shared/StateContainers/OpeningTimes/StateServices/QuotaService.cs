namespace Shared.StateContainers.OpeningTimes.StateServices;

public interface IQuotaService
{
    void UseQuota();
    int GetQuota();
}

public class QuotaService : IQuotaService
{
    private int QuotaLimit;

    public QuotaService()
    {
        QuotaLimit = 3;
    }

    public void UseQuota()
    {
        if (QuotaLimit > 0)
        {
            QuotaLimit--;
        }
    }

    public int GetQuota()
    {
        return QuotaLimit;
    }
}
