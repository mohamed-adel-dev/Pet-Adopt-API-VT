using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetAdopt.BLL.DTOs.Review;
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
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public ReviewService(IUnitOfWork uow, IMapper mapper, AppDbContext context)
        {
            _uow = uow;
            _mapper = mapper;
            _context = context;
        }

        public async Task<ReviewResponseDto?> CreateAsync(CreateReviewDto dto, int userId)
        {
            var already = await _context.Reviews
                .AnyAsync(r => r.UserId == userId && r.PetId == dto.PetId);

            if (already) return null;

            var review = _mapper.Map<Review>(dto);
            review.UserId = userId;

            await _uow.Reviews.AddAsync(review);
            await _uow.SaveChangesAsync();

            var saved = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Pet)
                .FirstOrDefaultAsync(r => r.Id == review.Id);

            return _mapper.Map<ReviewResponseDto>(saved);
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetByPetAsync(int petId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Pet)
                .Where(r => r.PetId == petId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
        }
    }
}
