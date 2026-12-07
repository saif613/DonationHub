using DonationHub.Application.Features.Categories.DTOs.Responses;
using DonationHub.Application.Features.Categories.Mappings;
using DonationHub.Application.Features.Category.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.Queries.GetCategoryById
{
    public sealed class GetCategoryByIdHandler: IRequestHandler<GetCategoryByIdQuery, Result<PublicCategoryResponseDto>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryByIdHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<PublicCategoryResponseDto>> Handle(GetCategoryByIdQuery request, CancellationToken ct = default)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, ct);

            if (category is null)
                return Errors.Category.NotFound;

            var response = CategoryResponseMapper.ToPublicResponse(category);

            return Result.Success(response);
        }
    }
}
