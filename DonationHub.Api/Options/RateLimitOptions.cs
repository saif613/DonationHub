namespace DonationHub.Api.Options
{
    public class RateLimitOptions
    {
        public const string SectionName = "RateLimitOptions";

        public int GlobalPermitLimit { get; set; } = 100;
        public int AuthPermitLimit { get; set; } = 10;
        public int DonationsPermitLimit { get; set; } = 20;

        public int WindowMinutes { get; set; } = 1;
    }
}
