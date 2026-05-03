using AutoMapper;
using PetAdopt.BLL.DTOs.User;
using PetAdopt.BLL.Services.Interfaces;
using PetAdopt.DAL.Entities;
using PetAdopt.DAL.Repositories.Implementations;
using PetAdopt.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public AuthService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<UserResponseDto?> RegisterAsync(RegisterDto dto)
        {
            // Check if email already exists
            var existing = await _uow.Users.FindAsync(u => u.Email == dto.Email);
            if (existing.Any()) return null;

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto?> LoginAsync(LoginDto dto)
        {
            var users = await _uow.Users.FindAsync(u => u.Email == dto.Email);
            var user = users.FirstOrDefault();

            if (user == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return null;

            return _mapper.Map<UserResponseDto>(user); 
        }
    }
}
