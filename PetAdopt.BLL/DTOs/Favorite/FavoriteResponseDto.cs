using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.DTOs.Favorite
{
    public class FavoriteResponseDto
    {
        public int Id { get; set; }
        public DateTime SavedAt { get; set; }
        public int PetId { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string? PetImageUrl { get; set; }
        public string PetStatus { get; set; } = string.Empty;
    }
}
