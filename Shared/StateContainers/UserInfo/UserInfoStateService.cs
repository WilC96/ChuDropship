using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;
using Serilog;
using Shared.Model.StoreCodes;
using System.Security.Claims;

namespace Shared.StateContainers.UserInfo;

public sealed class UserInfoStateService
{
    private readonly AuthenticationStateProvider _authProvider;

    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly object _lock = new();

    public string? UserInfo { get; private set; }
    public string? UserIp { get; private set; }
    public string? BranchCode { get; private set; }
    public string? BranchName { get; private set; }
    public string? UserName { get; private set; }
    public bool IsBranch { get; private set; }
    public bool IsUsingBusinessCentral { get; set; } = false;

    public UserInfoStateService(
        AuthenticationStateProvider authProvider,
        IHttpContextAccessor httpContextAccessor)
    {
        _authProvider = authProvider;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task SetUserInfo(string calledFrom)
    {
        var authState = await _authProvider.GetAuthenticationStateAsync();

        lock (_lock)
        {
            // Get ip
            UserIp = _httpContextAccessor.HttpContext!.Connection.RemoteIpAddress!.ToString();

            if (!string.IsNullOrEmpty(UserIp) && UserIp.Equals("::1"))
            {
                UserIp = UserIp + " - " + _httpContextAccessor.HttpContext!.User!.Identity!.Name;
            }

            // Get user info
            ClaimsPrincipal user = authState.User;

            var userInfo = user?.Identity?.Name!.ToLowerInvariant() ?? string.Empty;
            UserInfo = userInfo;
            //Log.Information($"Setting user info using: {userInfo} from {calledFrom}");

            if (userInfo.Contains("epos") || userInfo.Contains("branch"))
            {
                BranchCode = userInfo[^3..];
                BranchName = StoreIpHelper.LabelFromIp(BranchCode, true);
                IsBranch = true;
            }
            else
            {
                UserName = userInfo.Split('\\')[1] + "";
                IsBranch = false;
            }

            // test
            //BranchCode = "133";
            //BranchName = "Cowbridge";
            //IsBranch = true;
        }
    }
}
