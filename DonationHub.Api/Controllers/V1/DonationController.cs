using DonationHub.Api.Extensions;
using DonationHub.Application.Common.Localization;
using DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns;
using DonationHub.Application.Features.Donations.Commands.CreateDonation;
using DonationHub.Application.Features.Donations.Queries.GetDonationById;
using DonationHub.Application.Features.Donations.Queries.GetDonationReceipt;
using DonationHub.Application.Features.Donations.Queries.GetMyDonations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DonationHub.Api.Controllers.V1
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DonationController : BaseApiController
    {
        private readonly IMediator _mediator;

        public DonationController(IMediator mediator, IErrorLocalizer errorLocalizer) : base(errorLocalizer)
        {
            _mediator = mediator;
        }

        [HttpPost("/api/v1/campaigns/{campaignId:guid}/donations")]
        [EnableRateLimiting("donations")]
        public async Task<ActionResult> CreateDonation([FromRoute] Guid campaignId, [FromBody] CreateDonationCommand command, CancellationToken ct)
        {
            var request = command with { CampaignId = campaignId };
            var result = await _mediator.Send(request, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return CreatedAtAction(nameof(GetDonationById), new { id = result.Value }, new {id = result.Value});
        }

        [HttpGet("/api/v1/donations/{id:guid}")]
        public async Task<ActionResult> GetDonationById([FromRoute] Guid id, CancellationToken ct)
        {
            var query = new GetDonationByIdQuery(id);

            var result = await _mediator.Send(query, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return Ok(result.Value);
        }

        [HttpGet("/api/v1/donations/mine")]
        public async Task<ActionResult> GetMyDonations([FromQuery] string? sortBy,
            [FromQuery] bool descending = true, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            var query = new GetMyDonationsQuery(sortBy, descending, pageNumber, pageSize);

            var result = await _mediator.Send(query, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return Ok(result.Value);
        }

        [HttpGet("/api/v1/donations/{id:guid}/receipt")]
        public async Task<ActionResult> DownloadReceipt([FromRoute] Guid id,  CancellationToken ct)
        {
            var query = new GetDonationReceiptQuery(id);

            var result = await _mediator.Send(query, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return File(result.Value, "application/pdf", $"Donation-Receipt-{id}.pdf");
        }
    }
}
