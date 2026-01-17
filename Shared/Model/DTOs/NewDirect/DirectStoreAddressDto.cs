using Shared.Model.BigCommerce.OpeningTimes;

namespace Shared.Model.DTOs.NewDirect;

public record DirectStoreAddressDto
{
    public string? Label { get; set; }

    public string? Code { get; set; }

    public bool IsBusinessCentral { get; set; }

    public LocationAddress Address { get; set; } = default!;
}
