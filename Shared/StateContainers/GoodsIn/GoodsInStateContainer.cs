using Blazored.LocalStorage;

namespace Shared.StateContainers.GoodsIn;

public class StateContainer
{
    private readonly ILocalStorageService _localStorageService;
    public List<string> RecentDeliveries { get; set; } = new List<string>();
    public const string RecentDeliveryKey = "BGI_RecentDeliveries";

    public event Action? OnRecentUpdate;

    public StateContainer(ILocalStorageService localStorageService)
    {
        _localStorageService = localStorageService;
    }

    /// <summary>
    ///     Load list of recently viewed deliveries
    /// </summary>
    /// <returns></returns>
    public async Task FirstLoad(CancellationToken cancellationToken)
    {
        await PreCheck(cancellationToken, true);
    }

    /// <summary>
    ///     Add delivery reference to recently viewed
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task OnDeliveryView(string despatchRef, CancellationToken cancellationToken)
    {
        await PreCheck(cancellationToken);

        // Avoid duplicate entries
        if (RecentDeliveries.Contains(despatchRef))
        {
            int index = RecentDeliveries.FindIndex(r => string.Equals(despatchRef, r));

            RecentDeliveries.RemoveAt(index);
        }

        // Add the recent delivery to the top of the list
        RecentDeliveries.Insert(0, despatchRef);

        // Maximum list of 5
        if (RecentDeliveries.Count > 5)
        {
            RecentDeliveries.RemoveAt(5);
        }

        // Save to local storage
        await _localStorageService.SetItemAsync(RecentDeliveryKey, RecentDeliveries, cancellationToken);

        // Fire an event
        OnRecentUpdate?.Invoke();
    }

    /// <summary>
    ///     Make sure we have the latest list available for our check
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <param name="includeRefresh"></param>
    /// <returns></returns>
    public async Task PreCheck(CancellationToken cancellationToken, bool includeRefresh = false)
    {
        if (!RecentDeliveries.Any() && await _localStorageService.ContainKeyAsync(RecentDeliveryKey, cancellationToken))
        {
            List<string> result = await _localStorageService.GetItemAsync<List<string>>(RecentDeliveryKey, cancellationToken);

            if (result.Any())
            {
                RecentDeliveries.AddRange(result);

                if (includeRefresh)
                {
                    OnRecentUpdate?.Invoke();
                }
            }
        }
    }
}
