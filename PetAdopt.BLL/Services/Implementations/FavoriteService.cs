using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetAdopt.BLL.DTOs.Favorite;
using PetAdopt.BLL.Services.Interfaces;
using PetAdopt.DAL.Data;
using PetAdopt.DAL.Entities;
using PetAdopt.DAL.Repositories.Implementations;
using PetAdopt.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Services.Implementations
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public FavoriteService(IUnitOfWork uow, IMapper mapper, AppDbContext context)
        {
            _uow = uow;
            _mapper = mapper;
            _context = context;
        }

        public async Task<FavoriteResponseDto?> AddAsync(int userId, int petId)
        {
            var exists = await _context.Favorites
                .AnyAsync(f => f.UserId == userId && f.PetId == petId);

            if (exists) return null;

            var favorite = new Favorite { UserId = userId, PetId = petId };
            await _uow.Favorites.AddAsync(favorite);
            await _uow.SaveChangesAsync();

            var saved = await _context.Favorites
                .Include(f => f.Pet)
                .FirstOrDefaultAsync(f => f.UserId == userId && f.PetId == petId);

            return _mapper.Map<FavoriteResponseDto>(saved);
        }

        public async Task<bool> RemoveAsync(int userId, int petId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.PetId == petId);

            if (favorite == null) return false;

            _uow.Favorites.Delete(favorite);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<FavoriteResponseDto>> GetUserFavoritesAsync(int userId)
        {
            var favorites = await _context.Favorites
                .Include(f => f.Pet)
                .Where(f => f.UserId == userId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<FavoriteResponseDto>>(favorites);
        }
    }
}
