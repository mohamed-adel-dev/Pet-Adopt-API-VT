using PetAdopt.BLL.DTOs.Review;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Services.Interfaces
{
    public interface IReviewService
    {
        Task<ReviewResponseDto?> CreateAsync(CreateReviewDto dto, int userId);
        Task<IEnumerable<ReviewResponseDto>> GetByPetAsync(int petId);
    }
}
