/*

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace fyp.Services
{
    public class EmailConfirmedRequirement : IAuthorizationRequirement
    {
        public class EmailConfirmedHandler : AuthorizationHandler<EmailConfirmedRequirement>
        {
            private readonly UserManager<IdentityUser> _userManager;

            public EmailConfirmedHandler(UserManager<IdentityUser> userManager)
            {
                _userManager = userManager;
            }

            protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, EmailConfirmedRequirement requirement)
            {
                var user = await _userManager.GetUserAsync(context.User);
                if (user != null && await _userManager.IsEmailConfirmedAsync(user))
                {
                    context.Succeed(requirement);
                }
            }
        }
    }
}
*/