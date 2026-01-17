using Microsoft.AspNetCore.Authorization;

namespace ChuDropship.Infra.Authentication;

public class IsMarketplaceExecUser : IAuthorizationRequirement
{
    public List<string> Requirements { get; set; }

    public IsMarketplaceExecUser()
    {
        Requirements = new List<string>()
        {
            "wil.chu",
            "bob"
        };
    }
}

public class IsMarketplaceExecUserHandler : AuthorizationHandler<IsMarketplaceExecUser>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, IsMarketplaceExecUser requirement)
    {
        string username = context.User.Identity?.Name?.Split('\\')[1] + "";

        if (!string.IsNullOrEmpty(username))
        {
            if (requirement.Requirements.Contains(username.ToLower()))
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }
}
