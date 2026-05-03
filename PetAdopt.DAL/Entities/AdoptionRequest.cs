using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.DAL.Entities
{
    public class AdoptionRequest
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";  // Pending, Approved, Rejected
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }

        // Foreign Keys
        public int AdopterId { get; set; }
        public int PetId { get; set; }

        // Navigation Properties
        public User Adopter { get; set; } = null!;
        public Pet Pet { get; set; } = null!;
    }
}
