using Microsoft.AspNetCore.Authorization;

namespace ChuDropship.Infra.Authentication;

public class IsSystemsUser : IAuthorizationRequirement
{
    public List<string> Requirements { get; set; }

    public IsSystemsUser()
    {
        Requirements = new List<string>()
        {
            "wil.chu",
            "bob"
        };
    }
}

public class IsSystemsUserHandler : AuthorizationHandler<IsSystemsUser>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, IsSystemsUser requirement)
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
