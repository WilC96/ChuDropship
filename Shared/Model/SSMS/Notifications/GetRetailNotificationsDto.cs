namespace Shared.Model.SSMS.Notifications;

public record GetRetailNotificationsDto
{
    public string? Branch { get; set; }
    public string? Name { get; set; }
    public int? Qty { get; set; }
    public string? Notes { get; set; }
    public string? Url { get; set; }
    public string? Level { get; set; }
}
