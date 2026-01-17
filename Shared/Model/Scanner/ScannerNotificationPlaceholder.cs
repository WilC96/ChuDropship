namespace Shared.Model.Scanner;

public record ScannerNotificationPlaceholder
{
    public string OnInputBlurMessage { get; set; }
    public string OnInputBlurPaceholder { get; set; }

    public string OnInputFocusMessage { get; set; }
    public string OnInputFocusPaceholder { get; set; }

    public string? LastScannedBarcodeResult { get; set; }

    public bool ExcapeStandardScanLogic { get; set; }

    public ScannerNotificationPlaceholder(
        string onInputBlurMessage,
        string onInputBlurPaceholder,
        string onInputFocusMessage,
        string onInputFocusPaceholder,
        string? lastScannedBarcodeResult,
        bool excapeStandardScanLogic = false)
    {
        OnInputBlurMessage = onInputBlurMessage;
        OnInputBlurPaceholder = onInputBlurPaceholder;
        OnInputFocusMessage = onInputFocusMessage;
        OnInputFocusPaceholder = onInputFocusPaceholder;
        LastScannedBarcodeResult = lastScannedBarcodeResult;

        ExcapeStandardScanLogic = excapeStandardScanLogic;
    }
}
