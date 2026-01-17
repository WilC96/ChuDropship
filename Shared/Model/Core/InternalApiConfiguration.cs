using System.Security.Cryptography.X509Certificates;

namespace Shared.Model.Core;

public record InternalApiConfiguration
{
    public string? CygnusOpenApiBaseUri { get; set; }
    public string? BusinessCentralOpenApiBaseUri { get; set; }
    public string? InterlinkUrl { get; set; }
}