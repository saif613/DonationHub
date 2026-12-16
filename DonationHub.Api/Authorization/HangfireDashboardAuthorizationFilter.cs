using DonationHub.Api.Options;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace DonationHub.Api.Authorization
{
    public class HangfireDashboardAuthorizationFilter(IOptions<HangfireDashboardOptions> options) : IDashboardAuthorizationFilter
    {
        private readonly HangfireDashboardOptions _options = options.Value;
        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            var authHeader = httpContext.Request.Headers.Authorization.ToString();

            if (!authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                return Challenge(httpContext);
            try
            {
                var encodedCredentials = authHeader["Basic ".Length..].Trim();

                var credentials = Encoding.UTF8.GetString(
                    Convert.FromBase64String(encodedCredentials));

                var separatorIndex = credentials.IndexOf(':');

                if (separatorIndex < 0)
                    return Challenge(httpContext);

                var username = credentials[..separatorIndex];
                var password = credentials[(separatorIndex + 1)..];

                var usernameValid = CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(username),
                    Encoding.UTF8.GetBytes(_options.Username));

                var passwordValid = CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(password),
                    Encoding.UTF8.GetBytes(_options.Password));

                if (usernameValid && passwordValid)
                    return true;
            }
            catch (FormatException)
            {
                // Invalid Base64 credentials.
            }

            return Challenge(httpContext);

        }

        private static bool Challenge(HttpContext httpContext)
        {
            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            httpContext.Response.Headers.WWWAuthenticate ="Basic realm=\"Hangfire Dashboard\"";

            return false;
        }
    }
}
