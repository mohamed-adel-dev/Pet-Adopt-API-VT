using PetAdopt.BLL.DTOs.Pet;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Services.Interfaces
{
    public interface IPetService
    {
        Task<IEnumerable<PetResponseDto>> GetAllAvailableAsync();
        Task<PetResponseDto?> GetByIdAsync(int id);
        Task<PetResponseDto> CreateAsync(CreatePetDto dto, int ownerId);
        Task<PetResponseDto?> UpdateAsync(int id, UpdatePetDto dto, int requestingUserId);
        Task<bool> DeleteAsync(int id, int requestingUserId);
    }
}
