using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.DTOs.Responses
{
    public record PublicCategoryResponseDto(
     Guid Id,
     string Name,
     string? Description);
}