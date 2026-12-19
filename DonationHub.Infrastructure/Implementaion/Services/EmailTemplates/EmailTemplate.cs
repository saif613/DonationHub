using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Implementaion.Services.EmailTemplates
{
    public record EmailTemplate(string Subject, string HtmlBody);
}
