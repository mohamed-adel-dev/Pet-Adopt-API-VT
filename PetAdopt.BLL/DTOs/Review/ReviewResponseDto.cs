using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.DTOs.Review
{
    public class ReviewResponseDto
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string ReviewerName { get; set; } = string.Empty; // flattened
        public string PetName { get; set; } = string.Empty;      // flattened
    }
}
