using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.DTOs.AdoptionRequest
{
    public class AdoptionRequestResponseDto
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
        public string AdopterName { get; set; } = string.Empty; // flattened
        public string PetName { get; set; } = string.Empty;     // flattened
    }
}
