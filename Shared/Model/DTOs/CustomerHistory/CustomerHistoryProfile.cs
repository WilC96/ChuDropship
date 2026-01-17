namespace Shared.Model.DTOs.CustomerHistory;

public record CustomerHistoryProfile
{
    public string? CustomerNameAndReference { get; set; }

    public string? Address { get; set; }

    public string? Tele { get; set; }

    public string? TotalSpend { get; set; }

    public string? Sales { get; set; }

    public string? Refunds { get; set; }

    public string? CustomerFor { get; set; }

    public string? FirstOrder { get; set; }

    public string? LastOrder { get; set; }
}
