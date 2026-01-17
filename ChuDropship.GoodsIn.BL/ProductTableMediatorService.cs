namespace ChuDropship.GoodsIn.BL;

public sealed class ProductTableMediatorService
{
    public event Action? StopUpdatesRequested;
    public event Action<string>? RunScanProduct;

    public void RaiseStopUpdatesRequested()
    {
        StopUpdatesRequested?.Invoke();
    }

    public void RaiseRunScanProduct(string scannerInput)
    {
        RunScanProduct?.Invoke(scannerInput);
    }
}
