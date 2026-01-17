using System.Reflection.Metadata.Ecma335;

namespace ChuDropship.Extensions;

public static class RetryPolicyHelper
{
    public static async ValueTask<bool> IsSuccessfulRetryAsync(Func<ValueTask<bool>> action, CancellationToken ct, int maxAttempts = 3)
    {
        bool result = false;
        Random random = new();

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                result = await action();

                if (result)
                {
                    break;
                }
                else
                {
                    int delay = 1000 * attempt + random.Next(0, 500);
                    await Task.Delay(delay, ct);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Attempt {attempt + 1} failed: {ex.Message}");

                if (attempt == maxAttempts - 1)
                {
                    throw;
                }

                // Wait before retrying
                int delay = 1000 * attempt + random.Next(0, 500);
                await Task.Delay(delay, ct);
            }
        }

        return result;
    }

    public static async Task<List<T>> GetItemsWithRetryAsync<T>(
    Func<Task<List<T>>> action,
    CancellationToken ct,
    int maxAttempts = 3)
    {
        List<T> items = new();
        Random random = new();

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            ct.ThrowIfCancellationRequested();

            items = await action();
            if (items.Any())
            {
                break;
            }
            else
            {
                int delay = 1000 * attempt + random.Next(0, 500);
                await Task.Delay(delay, ct);
            }
        }

        return items;
    }
}
