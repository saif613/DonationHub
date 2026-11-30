using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Constants;
using DonationHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace DonationHub.Api.Authorization
{
    public sealed class CampaignOwnershipHandler : AuthorizationHandler<CampaignOwnershipRequirement, Campaign>
    {
        private readonly ICurrentUserService _currentUser;

        public CampaignOwnershipHandler(ICurrentUserService currentUser)
        {
            _currentUser = currentUser;
        }
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, CampaignOwnershipRequirement requirement, Campaign resource)
        {
            if (context.User.IsInRole(Roles.Admin))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            if (context.User.IsInRole(Roles.CampaignManager) &&
            _currentUser.UserId == resource.CreatedBy)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
