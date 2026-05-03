using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.DTOs.User
{
    public class RegisterDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Adopter"; // Adopter or Owner
        public string? PhoneNumber { get; set; }
    }
}
