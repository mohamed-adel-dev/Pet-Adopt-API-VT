using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.DAL.Entities
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;  // Dog, Cat, etc.
        public string Breed { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;   // Male, Female
        public string Size { get; set; } = string.Empty;     // Small, Medium, Large
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Status { get; set; } = "Available";    // Available, Pending, Adopted
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public int OwnerId { get; set; }

        // Navigation Properties
        public User Owner { get; set; } = null!;
        public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
