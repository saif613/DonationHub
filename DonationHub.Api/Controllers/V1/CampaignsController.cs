using Asp.Versioning;
using DonationHub.Application.Common.Localization;
using DonationHub.Application.Features.Campaigns.Commands.CampaignCancelled;
using DonationHub.Application.Features.Campaigns.Commands.CreateCampaign;
using DonationHub.Application.Features.Campaigns.Commands.DeleteCampaign;
using DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign;
using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.Campaigns.Queries.GetAllCampaign;
using DonationHub.Application.Features.Campaigns.Queries.GetAllCampaignSuccessStories;
using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns;
using DonationHub.Application.Features.Campaigns.Response.DTOs;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Domain.Constants;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace DonationHub.Api.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class CampaignsController : BaseApiController
    {
        private readonly IMediator _mediator;

        public CampaignsController(IMediator mediator, IErrorLocalizer errorLocalizer) : base(errorLocalizer)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = Roles.Admin + "," + Roles.CampaignManager)]
        [HttpPost]
        [ProducesResponseType(typeof(CampaignResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CampaignResponseDto>> Create(CreateCampaignCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }

        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(CampaignDetailsResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CampaignDetailsResponseDto>> GetById(Guid id, CancellationToken ct)
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            var result = await _mediator.Send(new GetCampaignByIdQuery(id, language), ct);

            if (result.IsFailure)
                return ToProblem(result);

            return Ok(result.Value);
        }

        [Authorize(Roles = Roles.Admin + "," + Roles.CampaignManager)]
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(UpdateResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<UpdateResponseDto>> Update([FromRoute] Guid id, [FromBody] UpdateCampaignCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command with { Id = id }, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return Ok(result.Value);
        }

        [Authorize(Roles = Roles.Admin + "," + Roles.CampaignManager)]
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new DeleteCampaignCommand(id), ct);

            if (result.IsFailure)
                return ToProblem(result);

            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<CampaignListItemResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<CampaignListItemResponseDto>>> GetAll([FromQuery] string? search,
            [FromQuery] Guid? categoryId,
            [FromQuery] CampaignStatus? status,
            [FromQuery] string? sortBy,
            [FromQuery] bool descending = true,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            var query = new GetAllCampaignsQuery(
                language,
                search,
                categoryId,
                status,
                sortBy,
                descending,
                pageNumber,
                pageSize);

            var result = await _mediator.Send(query, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return Ok(result.Value);
        }

        [AllowAnonymous]
        [HttpGet("success-stories")]
        [ProducesResponseType(typeof(PagedResponse<CampaignListItemResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<CampaignListItemResponseDto>>> GetAllSuccessStories(
            [FromQuery] string? sortBy,
            [FromQuery] bool descending = true,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            var query = new GetAllCampaignSuccessStoriesQuery(language, sortBy, descending, pageNumber, pageSize);

            var result = await _mediator.Send(query, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return Ok(result.Value);
        }

        [Authorize(Roles = Roles.Admin + "," + Roles.CampaignManager)]
        [HttpPatch("{id:guid}/cancel")]
        public async Task<ActionResult> Cancel(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new CampaignCancelledCommand(id), ct);

            if (result.IsFailure)
                return ToProblem(result);

            return NoContent();
        }

        [Authorize(Roles = Roles.Admin + "," + Roles.CampaignManager)]
        [HttpGet("mine")]
        public async Task<ActionResult> GetMyCampaigns([FromQuery] string? sortBy, 
            [FromQuery] bool descending = true, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            var query = new GetMyCampaignsQuery(sortBy, descending, pageNumber, pageSize);

            var result = await _mediator.Send(query, ct);

            if (result.IsFailure)
                return ToProblem(result);

            return Ok(result.Value);
        }
    }
}
