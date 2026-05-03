using PetAdopt.BLL.DTOs.AdoptionRequest;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Services.Interfaces
{
    public interface IAdoptionRequestService
    {
        Task<AdoptionRequestResponseDto?> CreateAsync(CreateAdoptionRequestDto dto, int adopterId);
        Task<IEnumerable<AdoptionRequestResponseDto>> GetByAdopterAsync(int adopterId);
        Task<IEnumerable<AdoptionRequestResponseDto>> GetByPetOwnerAsync(int ownerId);
        Task<bool> RespondAsync(int requestId, string status, int ownerId);
    }
}
