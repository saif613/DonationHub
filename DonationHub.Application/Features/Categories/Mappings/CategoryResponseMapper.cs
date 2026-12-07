using DonationHub.Application.Features.Categories.DTOs.Responses;
using DonationHub.Application.Features.Category.DTOs.Responses;
using System.Globalization;
using CategoryEntity = DonationHub.Domain.Entities.Category;
namespace DonationHub.Application.Features.Categories.Mappings;

public static class CategoryResponseMapper
{
    public static PublicCategoryResponseDto ToPublicResponse(CategoryEntity category)
    {
        var isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";

        return new PublicCategoryResponseDto(
            category.Id,
            isArabic ? category.NameAr : category.NameEn,
            isArabic ? category.DescriptionAr : category.DescriptionEn
        );
    }

    public static CategoryResponseDto ToAdminResponse(CategoryEntity category)
    {
        return new CategoryResponseDto(
            category.Id,
            category.NameAr,
            category.NameEn,
            category.DescriptionAr,
            category.DescriptionEn
        );
    }
}