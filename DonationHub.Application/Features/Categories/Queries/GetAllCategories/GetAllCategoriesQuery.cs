using DonationHub.Application.Features.Categories.DTOs.Responses;
using DonationHub.Application.Features.Category.DTOs.Responses;
using DonationHub.Domain.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.Queries.GetAllCategories
{
    public record GetAllCategoriesQuery() : IRequest<Result<IReadOnlyList<PublicCategoryResponseDto>>>;
    
}
