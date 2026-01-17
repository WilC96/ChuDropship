using System;
using System.Collections.Generic;
using System.Linq;

namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class ConfirmationResult
{
    public bool IsSuccessful
    {
        get => !ErrorMessages?.Any() ?? true;
    }

    private List<string>? ErrorMessages { get; set; }

    public void AddErrorMessage(string message)
    {
        ErrorMessages ??= new List<string>();

        ErrorMessages.Add(message);
    }

    public string GetErrorMessage()
    {
        if (!IsSuccessful)
        {
            return string.Join(". ", ErrorMessages ?? new List<string>());
        }

        return string.Empty;
    }
}