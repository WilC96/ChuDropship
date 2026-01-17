using System.ComponentModel.DataAnnotations;

namespace Shared.Model.DTOs.OpeningTimes;

public record AddSpecialHoursDto
{
    [Required]
    public string Label { get; set; } = default!;

    public Guid Id { get; set; }

    public DateTime? Date { get; set; }

    public string OpeningHour = default!;
    public string OpeningMinute = default!;
    public string ClosingHour = default!;
    public string ClosingMinute = default!;

    public bool Closed;
}
