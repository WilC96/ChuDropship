using Shared.StateContainers.OpeningTimes.StateServices;

namespace Shared.StateContainers.Documentation;

public class DocumentationState
{
    private readonly IDocumentationService _documentationService;

    public event Action? OnDocumentationUrlChanged;

    public DocumentationState(IDocumentationService documentationService)
    {
        _documentationService = documentationService;
    }

    public void SetDocumentationUrlLandingPage()
    {
        _documentationService.SetDocumentationUrlLandingPage();
        OnDocumentationUrlChanged?.Invoke();
    }

    public void SetDocumentationUrlStockEnquiry()
    {
        _documentationService.SetDocumentationUrlStockEnquiry();
        OnDocumentationUrlChanged?.Invoke();
    }

    public void SetDocumentationUrlDeliveryChecker()
    {
        _documentationService.SetDocumentationUrlDeliveryChecker();
        OnDocumentationUrlChanged?.Invoke();
    }

    public void SetDocumentationUrlCustomerHistory()
    {
        _documentationService.SetDocumentationUrlCustomerHistory();
        OnDocumentationUrlChanged?.Invoke();
    }

    public void SetDocumentationUrlPlaceDirectOrders()
    {
        _documentationService.SetDocumentationUrlPlaceDirectOrders();
        OnDocumentationUrlChanged?.Invoke();
    }

    public void ClearDocumentationUrl()
    {
        _documentationService.ClearDocumentationUrl();
        OnDocumentationUrlChanged?.Invoke();
    }

    public string? GetDocumentationUrl()
    {
        return _documentationService.GetDocumentationUrl();
    }
}
