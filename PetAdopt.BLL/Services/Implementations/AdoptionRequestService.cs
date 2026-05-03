using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetAdopt.BLL.DTOs.AdoptionRequest;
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
    public class AdoptionRequestService : IAdoptionRequestService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        private readonly INotificationService _notificationService;

        public AdoptionRequestService(IUnitOfWork uow, IMapper mapper, AppDbContext context, INotificationService notificationService   )
        {
            _uow = uow;
            _mapper = mapper;
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<AdoptionRequestResponseDto?> CreateAsync(CreateAdoptionRequestDto dto, int adopterId)
        {
            var pet = await _context.Pets
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == dto.PetId);

            if (pet == null || pet.Status != "Available") return null;

            var adopter = await _uow.Users.GetByIdAsync(adopterId);

            var request = _mapper.Map<AdoptionRequest>(dto);
            request.AdopterId = adopterId;

            await _uow.AdoptionRequests.AddAsync(request);
            await _uow.SaveChangesAsync();

            await _notificationService.SendNewRequestAsync(
                pet.OwnerId,
                adopter?.FullName ?? "Someone",
                pet.Name);

            return await GetResponseDtoAsync(request.Id);
        }

        public async Task<IEnumerable<AdoptionRequestResponseDto>> GetByAdopterAsync(int adopterId)
        {
            var requests = await _context.AdoptionRequests
                .Include(r => r.Adopter)
                .Include(r => r.Pet)
                .Where(r => r.AdopterId == adopterId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AdoptionRequestResponseDto>>(requests);
        }

        public async Task<IEnumerable<AdoptionRequestResponseDto>> GetByPetOwnerAsync(int ownerId)
        {
            var requests = await _context.AdoptionRequests
                .Include(r => r.Adopter)
                .Include(r => r.Pet)
                .Where(r => r.Pet.OwnerId == ownerId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AdoptionRequestResponseDto>>(requests);
        }

        public async Task<bool> RespondAsync(int requestId, string status, int ownerId)
        {
            var request = await _context.AdoptionRequests
                .Include(r => r.Pet)
                .Include(r => r.Adopter)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null) return false;
            if (request.Pet.OwnerId != ownerId) return false;

            request.Status = status;
            request.RespondedAt = DateTime.UtcNow;

            if (status == "Approved")
                request.Pet.Status = "Adopted";

            await _uow.SaveChangesAsync();

            // 🔔 إشعار للـ Adopter
            await _notificationService.SendAdoptionStatusAsync(
                request.AdopterId,
                request.Pet.Name,
                status);

            return true;
        }

        private async Task<AdoptionRequestResponseDto?> GetResponseDtoAsync(int id)
        {
            var request = await _context.AdoptionRequests
                .Include(r => r.Adopter)
                .Include(r => r.Pet)
                .FirstOrDefaultAsync(r => r.Id == id);

            return request == null ? null : _mapper.Map<AdoptionRequestResponseDto>(request);
        }
    }
}
