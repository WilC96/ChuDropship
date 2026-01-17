using Blazored.LocalStorage;
using ChuDropship.GoodsIn.Entities.Deliveries;
using Serilog;
using Shared.MailService;

namespace ChuDropship.GoodsIn.BL;

public interface IDeliveryService
{
    // GET
    Task<List<DespatchLineDto>?> GetDelivery(string despatchRef, CancellationToken cancellationToken);

    // SET
    Task SetDelivery(string despatchRef, List<DespatchLineDto> lines, CancellationToken cancellationToken);

    // DELETE
    Task DeleteDelivery(string despatchRef, CancellationToken cancellationToken);
}

public sealed class DeliveryService : IDeliveryService
{
    private readonly IMailService _mailService;
    private readonly ILocalStorageService _localStorage;
    private const string RecentDeliveryKey = "BGI_RecentDeliveryConfirmation";

    public DeliveryService(
        ILocalStorageService localStorage,
        IMailService mailService)
    {
        this._localStorage = localStorage;
        this._mailService = mailService;
    }

    public async Task<List<DespatchLineDto>?> GetDelivery(string despatchRef, CancellationToken cancellationToken)
    {
        List<DespatchLineDto> result = new();

        int maxRetriesKey = 2;
        int maxRetriesGetItem = 4;
        int retryCount = 0;

        try
        {
            bool containsKey = await _localStorage.ContainKeyAsync($"{RecentDeliveryKey}_{despatchRef}", cancellationToken);

            while (!containsKey && retryCount <= maxRetriesKey)
            {
                containsKey = await _localStorage.ContainKeyAsync($"{RecentDeliveryKey}_{despatchRef}", cancellationToken);
                await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken);
                retryCount++;
            }
            if (!containsKey)
            {
                return null;
            }

            result = await _localStorage.GetItemAsync<List<DespatchLineDto>>($"{RecentDeliveryKey}_{despatchRef}", cancellationToken);
            retryCount = 0;

            while (!result.Any() && retryCount <= maxRetriesGetItem)
            {
                result = await _localStorage.GetItemAsync<List<DespatchLineDto>>($"{RecentDeliveryKey}_{despatchRef}", cancellationToken);
                await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken);
                retryCount++;
            }
        }
        catch (Exception ex)
        {
            Log.Fatal("Did not retreive from local storage: " + ex);
            throw;
        }


        if (!result.Any())
        {
            _mailService.SendEmailOnLocalStorageFetchFailure(
                    "GetItemAsync failed in DeliveryService.cs",
                    $"Failed to get data from local storage. Retries: {retryCount}");

            return null;
        }

        return result;
    }

    /// <summary>
    ///     Save delivery lines to local storage
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="lines"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task SetDelivery(string despatchRef, List<DespatchLineDto> lines, CancellationToken cancellationToken)
    {
        await _localStorage.SetItemAsync($"{RecentDeliveryKey}_{despatchRef}", lines, cancellationToken);
    }

    /// <summary>
    ///     Remove delivery times from local storage
    /// </summary>
    /// <param name="despatchRef"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task DeleteDelivery(string despatchRef, CancellationToken cancellationToken)
    {
        var checkExistance =
            await _localStorage.ContainKeyAsync($"{RecentDeliveryKey}_{despatchRef}", cancellationToken);
        if (checkExistance)
        {
            await _localStorage.RemoveItemAsync($"{RecentDeliveryKey}_{despatchRef}", cancellationToken);
        }
    }
}
