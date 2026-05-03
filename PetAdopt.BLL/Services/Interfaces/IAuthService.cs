using PetAdopt.BLL.DTOs.User;
using PetAdopt.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponseDto?> RegisterAsync(RegisterDto dto);
        Task<UserResponseDto?> LoginAsync(LoginDto dto); 
    }
}
