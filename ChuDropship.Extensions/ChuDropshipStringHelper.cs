namespace ChuDropship.Extensions;

public static class ChuDropshipStringHelper
{
    public static string? TruncateString(string? input, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(input) || input.Length <= maxLength)
        {
            return input;
        }

        int lastSpaceIndex = input.LastIndexOf(' ', maxLength);
        return lastSpaceIndex > 0 ? input[..lastSpaceIndex] + "..." : input[..maxLength] + "...";
    }

    public static string? TruncateStringInclCutWords(string? input, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(input) || input.Length <= maxLength)
        {
            return input;
        }

        return input[..maxLength] + "...";
    }
}
