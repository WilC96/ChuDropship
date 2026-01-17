namespace Shared.Model.SSMS.ISM;

public enum IsmHeaderStatus
{
    New = 1,
    InProgress = 2,
    Pending = 3, // in queue
    Discrepancy = 4,
    Confirmed = 5,
    Cancelled = 6,
    Errored = 7
}
