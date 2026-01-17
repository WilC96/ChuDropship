using Microsoft.AspNetCore.Components;

namespace ChuDropship.GoodsIn.UX.Components;

public class BaseCompClass : ComponentBase, IDisposable
{
    public readonly CancellationTokenSource _cts = new();

    private bool isDisposed = false;

    public void Dispose()
    {
        if (!isDisposed)
        {
            _cts.Cancel();
            _cts.Dispose();
            GC.SuppressFinalize(this);

            isDisposed = true;
        }
    }
}
