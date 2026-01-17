namespace Shared.Model.SSMS.IntranetServerChuDropshipDb;

public record IntranetChuDropshipBranchDto
{
    public string? BranchId { get; set; }
    public string? Name { get; set; }
    public string? Area { get; set; }
    public string? Channel { get; set; }
    public string? Currency { get; set; }
    public string? Type { get; set; }
    public string? Postcode { get; set; }
    public bool? HasFootfallCounter { get; set; }
    public int? NumberOfTills { get; set; }
    public string? ExternalIP { get; set; }
    public bool? Active { get; set; }
    public bool? AllowDirectRequests { get; set; }
    public bool? AllowOverseasDirect { get; set; }
    public bool? AllowTimesheetEntry { get; set; }
    public string? ManagerPassword { get; set; }
    public string? Telephone { get; set; }
    public string? County { get; set; }
    public string? AddressLine1 { get; set; }
    public bool? Use365 { get; set; }
    public bool? UsePortal { get; set; }
    public bool? IsBC { get; set; }
    public DateTime? MigrationDate { get; set; }

    public bool IsBusinessCentral => IsBC == true || (MigrationDate.HasValue && MigrationDate.Value.Date <= DateTime.Today);
}
