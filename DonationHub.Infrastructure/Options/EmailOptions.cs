using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DonationHub.Infrastructure.Options
{
    public class EmailOptions
    {
        public const string SectionName = "EmailOptions";

        [Required]
        public string Host { get; init; } = string.Empty;

        [Range(1, 65535)]
        public int Port { get; init; } = 1025;

        [Required]
        [EmailAddress]
        public string SenderEmail { get; init; } = string.Empty;

        [Required]
        public string SenderName { get; init; } = string.Empty;

        public string? Username { get; init; }

        public string? Password { get; init; }
    }
}
