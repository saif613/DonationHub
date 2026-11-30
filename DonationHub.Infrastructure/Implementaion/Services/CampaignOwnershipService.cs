using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Constants;
using DonationHub.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Implementaion.Services
{
    public class CampaignOwnershipService : ICampaignOwnershipService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICurrentUserService _currentUser;

        public CampaignOwnershipService(IHttpContextAccessor httpContextAccessor, ICurrentUserService currentUser)
        {
            _httpContextAccessor = httpContextAccessor;
            _currentUser = currentUser;
        }

        public bool CanManage(Campaign campaign)
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                return false;

            if (user.IsInRole(Roles.Admin))
                return true;

            return user.IsInRole(Roles.CampaignManager) && _currentUser.UserId == campaign.CreatedBy;
        }
    }
}
