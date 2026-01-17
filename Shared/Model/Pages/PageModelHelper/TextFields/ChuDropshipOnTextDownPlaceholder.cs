namespace Shared.Model.Pages.PageModelHelper.TextFields;

public record ChuDropshipOnTextDownPlaceholder
{
    public string? PlaceHolder { get; set; }
    public string? HelperText { get; set; }
    public string? Label { get; set; }

    public ChuDropshipOnTextDownPlaceholder(
        string placeHolder,
        string helperText,
        string label)
    {
        PlaceHolder = placeHolder;
        HelperText = helperText;
        Label = label;
    }
}