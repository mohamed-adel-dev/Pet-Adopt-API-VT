using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.DAL.Entities
{
    public class Favorite
    {
        public int Id { get; set; }
        public DateTime SavedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public int UserId { get; set; }
        public int PetId { get; set; }

        // Navigation Properties
        public User User { get; set; } = null!;
        public Pet Pet { get; set; } = null!;
    }
}
