namespace DonationHub.Api.Options
{
    public sealed class CorsOptions
    {
        public const string SectionName = "Cors";
        public const string PolicyName = "FrontendPolicy";

        public string[] AllowedOrigins { get; set; } = [];
        public string[] AllowedMethods { get; set; } = [];
        public string[] AllowedHeaders { get; set; } = [];
    }
}
