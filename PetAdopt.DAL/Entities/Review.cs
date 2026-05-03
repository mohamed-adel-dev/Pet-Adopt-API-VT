using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.DAL.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; }           // 1 to 5
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public int UserId { get; set; }
        public int PetId { get; set; }

        // Navigation Properties
        public User User { get; set; } = null!;
        public Pet Pet { get; set; } = null!;
    }
}
