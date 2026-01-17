using Shared.Model.DTOs.NewDirect;

namespace Shared.Model.DTOs.ISM;

public record IsmDeliveryAddressesParameter
{
    public List<DirectStoreAddressDto> AllDeliveryAddresses { get; set; } = default!;

    public string? DeliverFromCodeSaved { get; set; }

    public string? DeliverToCodeSaved { get; set; }
}
