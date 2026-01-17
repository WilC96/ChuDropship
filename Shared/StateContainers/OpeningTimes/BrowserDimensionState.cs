using Shared.StateContainers.OpeningTimes.StateServices;

namespace Shared.StateContainers.OpeningTimes;

public record BrowserDimensionState
{
    private readonly IBrowserService _browserService;

    public BrowserDimension? BrowserDimension { get; set; }

    public event Action? OnBrowserDimensionChange;

    public BrowserDimensionState(IBrowserService browserService)
    {
        _browserService = browserService;
    }

    public async ValueTask SetBrowserDimensions()
    {
        BrowserDimension = await _browserService.GetDimensions();
        OnBrowserDimensionChange?.Invoke();
    }
}
