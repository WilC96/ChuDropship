using Shared.Model.StoreCodes;
using System;

namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class DespatchHeader
{
    public int? Id { get; set; }
    public string? DespatchRef { get; set; }
    public string? Site { get; set; }
    public string? Branch { get; set; }
    public DateTime? TranDateTime { get; set; }
    public string? Who { get; set; }
    public string? PickNumber { get; set; }

    public string? ConfSite { get; set; }
    public DateTime? ConfDateTime { get; set; }
    public string? ConfWho { get; set; }

    //New prop to check if delivery is marked missing
    public bool? IsMissing { get; set; }

    //Status for interlink
    public int? StatusId { get; set; }

    public string? GetStoreNameFromPickNumberOrDefault()
    {
        string? branchName = null;
        if (!string.IsNullOrEmpty(PickNumber))
        {
            bool isNumeric = int.TryParse(PickNumber.Trim(), out _);

            if (isNumeric)
            {
                branchName = StoreIpHelper.BranchNameFromCode(PickNumber);
            }
        }

        return !string.IsNullOrEmpty(branchName) ? branchName : PickNumber;
    }
}

public enum GoodsInStatus
{
    New = 1,
    InProgress = 2,
    Pending = 3,
    Discrepancy = 4,
    Confirmed = 5,
    Cancelled = 6,
    Errored = 7
}