using DonationHub.Application.Features.Category.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.Services.Caching;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Domain.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, Result<CategoryResponseDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly TimeProvider _timeProvider;
        private readonly ICacheInvalidationService _cacheInvalidationService;

        public UpdateCategoryHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, ICurrentUserService currentUser, TimeProvider timeProvider, ICacheInvalidationService cacheInvalidationService)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _timeProvider = timeProvider;
            _cacheInvalidationService = cacheInvalidationService;
        }
        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<Result<CategoryResponseDto>> Handle(UpdateCategoryCommand request, CancellationToken ct = default)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, ct);

            if (category is null)
                return Errors.Category.NotFound;
                
            var nameAr = request.NameAr.Trim();
            var nameEn = request.NameEn.Trim();

            if (await _categoryRepository.ExistsByNameArAsync(nameAr, request.Id, ct))            
                return Errors.Category.ArNameAlreadyExists;            

            if (await _categoryRepository.ExistsByNameEnAsync(nameEn, request.Id, ct))
                return Errors.Category.EnNameAlreadyExists;           

            category.Update(nameAr, nameEn, request.DescriptionAr!, request.DescriptionEn!, GetUtcNow(), _currentUser.UserId);

            await _unitOfWork.SaveChangesAsync(ct);

            await _cacheInvalidationService.InvalidateCategoriesAsync(ct);
            await _cacheInvalidationService.InvalidateCampaignListsAsync(ct);

            var response = new CategoryResponseDto(category.Id, category.NameAr, category.NameEn, category.DescriptionAr, category.DescriptionEn);

            return Result.Success(response);
        }
    }

}
