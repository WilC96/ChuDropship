namespace Shared.Model.DTOs.NewDirect;

public record DirectDeliverToSelectedAddressDto
{
    public string? Title { get; set; }
    public string? Forename { get; set; }
    public string? Surname { get; set; }

    public string? Street { get; set; }
    public string? AddressLine2 { get; set; }
    public string? AddressLine3 { get; set; }

    public string? Town { get; set; }
    public string? County { get; set; }
    public string? Country { get; set; }

    public string? PostCode { get; set; }
    public string? Phone { get; set; }
}
