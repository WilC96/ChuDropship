namespace Shared.StateContainers.GoodsIn;

public class GoodsInSnackbarInvoke
{
    public event Action<string, string>? InvokeSnackbar;

    public void ShowSnackbar(string message, string severity)
    {
        InvokeSnackbar?.Invoke(message, severity);
    }
}