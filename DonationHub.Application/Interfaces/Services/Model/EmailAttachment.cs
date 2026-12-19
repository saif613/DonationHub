using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Services.Model
{
    public record EmailAttachment(string FileName, Stream Content, string ContentType);
}
