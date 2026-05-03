using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetAdopt.BLL.DTOs.Pet;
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
    public class PetService : IPetService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public PetService(IUnitOfWork uow, IMapper mapper, AppDbContext context)
        {
            _uow = uow;
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<PetResponseDto>> GetAllAvailableAsync()
        {
            var pets = await _context.Pets
                .Include(p => p.Owner)
                .Where(p => p.Status == "Available")
                .ToListAsync();

            return _mapper.Map<IEnumerable<PetResponseDto>>(pets);
        }

        public async Task<PetResponseDto?> GetByIdAsync(int id)
        {
            var pet = await _context.Pets
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == id);

            return pet == null ? null : _mapper.Map<PetResponseDto>(pet);
        }

        public async Task<PetResponseDto> CreateAsync(CreatePetDto dto, int ownerId)
        {
            var pet = _mapper.Map<Pet>(dto);
            pet.OwnerId = ownerId;
            await _uow.Pets.AddAsync(pet);
            await _uow.SaveChangesAsync();

            
            var saved = await _context.Pets
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == pet.Id);

            return _mapper.Map<PetResponseDto>(saved!);
        }

        public async Task<PetResponseDto?> UpdateAsync(int id, UpdatePetDto dto, int requestingUserId)
        {
            var pet = await _context.Pets
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pet == null) return null;
            if (pet.OwnerId != requestingUserId) return null; // ownership check

            _mapper.Map(dto, pet);
            _uow.Pets.Update(pet);
            await _uow.SaveChangesAsync();

            return _mapper.Map<PetResponseDto>(pet);
        }

        public async Task<bool> DeleteAsync(int id, int requestingUserId)
        {
            var pet = await _uow.Pets.GetByIdAsync(id);

            if (pet == null) return false;
            if (pet.OwnerId != requestingUserId) return false;

            _uow.Pets.Delete(pet);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}
