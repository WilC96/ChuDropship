using Shared.Model.DTOs.NewDirect;

namespace ChuDropship.Direct.BL;

public static class DirectTransactionBuilderStaticHelper
{
    public static DirectTransaction MapToDirectTransaction(string input)
    {
        string[] words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        DirectTransaction transaction = new();

        string datePart = "";
        string timePart = "";

        foreach (string word in words)
        {
            if (IsReceiptNumber(word))
            {
                transaction.ReceiptNumber = word;
            }
            else if (IsAssistantNumber(word))
            {
                transaction.AssistantNumber = word;
            }

            if (word.Contains('-'))
            {
                datePart = word;
            }
            if (word.Contains(':'))
            {
                timePart = word;
            }
        }

        transaction.SetDate = datePart + " " + timePart;

        if (string.IsNullOrEmpty(transaction.ReceiptNumber))
        {
            if (input.Length >= 11)
            {
                transaction.ReceiptNumber = input.Substring(5, 6);
            }
        }

        if (string.IsNullOrEmpty(transaction.AssistantNumber))
        {
            if (input.Length >= 17)
            {
                transaction.AssistantNumber = input.Substring(12, 5);
            }
        }

        if (string.IsNullOrEmpty(transaction.SetDate))
        {
            if (input.Length >= 33)
            {
                string dateTimeString = input.Substring(19, 8).Trim() + " " + input.Substring(28, 5).Trim();

                transaction.SetDate = dateTimeString;
            }
        }

        return transaction;
    }

    public static DirectTransaction MapWithSubstring(string input)
    {
        DirectTransaction directTransaction = new();

        if (input.Length >= 11)
        {
            directTransaction.ReceiptNumber = input.Substring(5, 6);
        }

        if (input.Length >= 17)
        {
            directTransaction.AssistantNumber = input.Substring(12, 5);
        }

        if (input.Length >= 33)
        {
            string datePart = input.Substring(19, 8).Trim();
            string timePart = input.Substring(28, 5).Trim();
            string dateTimeString = datePart + " " + timePart;

            directTransaction.SetDate = dateTimeString;
        }

        return directTransaction;
    }

    private static bool IsReceiptNumber(string word)
    {
        return word.Length == 6;
    }

    private static bool IsAssistantNumber(string word)
    {
        return word.Length == 5 && word.All(char.IsDigit);
    }
}
