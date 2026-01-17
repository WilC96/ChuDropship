namespace Shared.StateContainers.GoodsIn;

public class RetailDeliveryLoginState
{
    public event Action? OnRetailDeliveryLogin;

    public string RetailDeliveryLoginName { get; set; } = string.Empty;
    public string BranchCodeOrNotBranch { get; set; } = "Not logged in or no branch code";

    public void SetUserName(string name)
    {
        RetailDeliveryLoginName = $"Logged in as {name}";
        BranchCodeOrNotBranch = GetBranchCode(name);

        OnRetailDeliveryLogin?.Invoke();
    }

    private static string GetBranchCode(string loginName)
    {
        var branchCodeIfBranch = string.Concat(loginName.Where(char.IsDigit));

        return branchCodeIfBranch.Length > 0 ? branchCodeIfBranch : "Not at branch";
    }
}
