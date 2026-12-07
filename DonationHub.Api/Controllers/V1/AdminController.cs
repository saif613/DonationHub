using Asp.Versioning;
using DonationHub.Api.Extensions;
using DonationHub.Application.Common.Localization;
using DonationHub.Application.Features.Donations.Commands.MarkDonationSucceeded;
using DonationHub.Application.Features.Donations.Queries.GetAdminDonations;
using DonationHub.Application.Features.Users.Commands.CreateStaff;
using DonationHub.Application.Features.Users.DTOs;
using DonationHub.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : BaseApiController
    {
        private readonly IMediator _mediator;
        public AdminController(IMediator mediator, IErrorLocalizer errorLocalizer) : base(errorLocalizer)
        {
            _mediator = mediator;
        }
        [HttpPost("staff")]
        [ProducesResponseType(typeof(CreateStaffResponseDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<CreateStaffResponseDto>> CreateStaff([FromBody] CreateStaffCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return StatusCode(StatusCodes.Status201Created, result.Value);
        }

        [HttpGet("donations")]
        public async Task<ActionResult> GetDonations([FromQuery] GetAdminDonationsQuery query,  CancellationToken ct)
        {
            var result = await _mediator.Send(query, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return Ok(result.Value);
        }

        [HttpPost("donations/{id:guid}/mark-succeeded")]
        public async Task<ActionResult> MarkDonationSucceeded(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new MarkDonationSucceededCommand(id), ct);

            if (result.IsFailure)
                return ToProblem(result);

            return NoContent();
        }
    }
}
