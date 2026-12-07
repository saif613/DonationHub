using DonationHub.Application.Constants.Caching;
using DonationHub.Application.Features.Categories.DTOs.Responses;
using DonationHub.Application.Features.Categories.Mappings;
using DonationHub.Application.Features.Category.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services.Caching;
using DonationHub.Application.Options;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace DonationHub.Application.Features.Categories.Queries.GetAllCategories
{
    public sealed class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, Result<IReadOnlyList<PublicCategoryResponseDto>>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICacheService _cacheService;
        private readonly CacheOptions _cacheOptions;

        public GetAllCategoriesHandler(ICategoryRepository categoryRepository, ICacheService cacheService, IOptions<CacheOptions> cacheOptions)
        {
            _categoryRepository = categoryRepository;
            _cacheService = cacheService;
            _cacheOptions = cacheOptions.Value;
        }

        public async Task<Result<IReadOnlyList<PublicCategoryResponseDto>>> Handle(GetAllCategoriesQuery request, CancellationToken ct = default)
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var cacheKey = CacheKeys.Categories(language);

            var cachedCategories = await _cacheService.GetAsync<IReadOnlyList<PublicCategoryResponseDto>>(cacheKey, ct);

            if (cachedCategories is not null)
                return Result.Success(cachedCategories);

            var categories = await _categoryRepository.GetAllAsync(ct);

            var response = categories
                .Select(CategoryResponseMapper.ToPublicResponse)
                .ToList();

            await _cacheService.SetAsync<IReadOnlyList<PublicCategoryResponseDto>>(cacheKey, response, absoluteExpiration: TimeSpan.FromMinutes(_cacheOptions.CategoriesExpirationMinutes), cacheGroup: CacheGroups.Categories, ct: ct);

            return Result.Success<IReadOnlyList<PublicCategoryResponseDto>>(response);
        }
    }
}
