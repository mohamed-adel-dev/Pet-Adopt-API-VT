using PetAdopt.BLL.DTOs.Favorite;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<FavoriteResponseDto?> AddAsync(int userId, int petId);
        Task<bool> RemoveAsync(int userId, int petId);
        Task<IEnumerable<FavoriteResponseDto>> GetUserFavoritesAsync(int userId);
    }
}
