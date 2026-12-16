using System.ComponentModel.DataAnnotations;

namespace DonationHub.Api.Options
{
    public class HangfireDashboardOptions
    {
        public const string SectionName = "HangfireDashboard";

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
