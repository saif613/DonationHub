using DonationHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Services
{
    public interface ICampaignOwnershipService
    {
        bool CanManage(Campaign campaign); 
    }
}
