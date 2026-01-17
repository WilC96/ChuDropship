using System.Net.Mail;

namespace Shared.StateContainers.Documentation;

public interface IDocumentationService
{
    void SetDocumentationUrlLandingPage();

    void SetDocumentationUrlStockEnquiry();

    void SetDocumentationUrlDeliveryChecker();

    void SetDocumentationUrlCustomerHistory();

    void SetDocumentationUrlPlaceDirectOrders();

    void ClearDocumentationUrl();

    string? GetDocumentationUrl();
}

public class DocumentationService : IDocumentationService
{
    private string? DocumentationUrl;

    public void SetDocumentationUrlLandingPage()
    {
        DocumentationUrl = "";
    }

    public void SetDocumentationUrlStockEnquiry()
    {
        DocumentationUrl = "";
    }

    public void SetDocumentationUrlDeliveryChecker()
    {
        DocumentationUrl = "";
    }

    public void SetDocumentationUrlCustomerHistory()
    {
        DocumentationUrl = "";
    }

    public void SetDocumentationUrlPlaceDirectOrders()
    {
        DocumentationUrl = "";
    }

    public void ClearDocumentationUrl()
    {
        DocumentationUrl = string.Empty;
    }

    public string? GetDocumentationUrl()
    {
        return DocumentationUrl;
    }
}
