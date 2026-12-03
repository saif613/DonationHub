using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.DTOs.Responses
{
    public record PagedResponse<T>(

        List<T> items,
        int page,
        int pageSize,
        int totalCount
        )
    {
        public int TotalPages => (int)Math.Ceiling(totalCount / (double)pageSize);
    }    
    
}
