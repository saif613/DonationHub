using DonationHub.Api.Extensions;
using DonationHub.Application.Common.Localization;
using DonationHub.Domain.Common.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DonationHub.Api.Controllers.V1
{
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        private readonly IErrorLocalizer _errorLocalizer;

        protected BaseApiController(IErrorLocalizer errorLocalizer)
        {
            _errorLocalizer = errorLocalizer;
        }

        protected ObjectResult ToProblem(Result result)
        {
            return result.ToProblem(HttpContext, _errorLocalizer);
        }
    }
}
