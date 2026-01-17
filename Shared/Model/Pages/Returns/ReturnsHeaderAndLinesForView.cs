using System;
using System.Collections.Generic;
namespace Shared.Model.Pages.Returns;

public record ReturnsHeaderAndLinesForView
{
    // Header and line ids
    public int? HeaderId { get; set; }
    public int? LineId { get; set; }

    // Header fields
    public DateTime? PostingDate { get; set; }
    public string? Description { get; set; }
    public string? Reference { get; set; }
    public int? StatusId { get; set; }
    public bool? IsTest { get; set; }

    // Header Custom

    public int? TotalLines { get; set; }
    public int? TotalUnits { get; set; }

    // Line fields

    public string? Sku { get; set; }
    public int? Qty { get; set; }
    public string? LocationCode { get; set; }
    public string? BinCode { get; set; }
    public string? LineNote { get; set; }

    // General

    public DateTime Created { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? Updated { get; set; }
    public string? UpdatedBy { get; set; }

    // for customisation in the UI
    public string? ProductDescription { get; set; }
}
