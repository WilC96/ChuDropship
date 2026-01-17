using Microsoft.JSInterop;

namespace Shared.StateContainers.OpeningTimes.StateServices;

public interface IBrowserService
{
    ValueTask<BrowserDimension> GetDimensions();
}

public class BrowserService : IBrowserService
{
    private readonly IJSRuntime _js;

    public BrowserService(IJSRuntime js)
    {
        _js = js;
    }

    public async ValueTask<BrowserDimension> GetDimensions()
    {
        return await _js.InvokeAsync<BrowserDimension>("getDimensions");
    }
}

public class BrowserDimension
{
    public int Width { get; set; }
    public int Height { get; set; }
}
