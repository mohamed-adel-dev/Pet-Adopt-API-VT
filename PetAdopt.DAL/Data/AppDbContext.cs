using Microsoft.EntityFrameworkCore;
using PetAdopt.DAL.Entities;

namespace PetAdopt.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<AdoptionRequest> AdoptionRequests { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // User → Pets (one-to-many)
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Owner)
                .WithMany(u => u.Pets)
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            // User → AdoptionRequests (one-to-many)
            modelBuilder.Entity<AdoptionRequest>()
                .HasOne(a => a.Adopter)
                .WithMany(u => u.AdoptionRequests)
                .HasForeignKey(a => a.AdopterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Pet → AdoptionRequests (one-to-many)
            modelBuilder.Entity<AdoptionRequest>()
                .HasOne(a => a.Pet)
                .WithMany(p => p.AdoptionRequests)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Favorite → User
            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Favorite → Pet
            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Pet)
                .WithMany(p => p.Favorites)
                .HasForeignKey(f => f.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Favorite — unique constraint
            modelBuilder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.PetId })
                .IsUnique();

            // Review → User
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction); 

            // Review → Pet
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Pet)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Review — unique constraint
            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.UserId, r.PetId })
                .IsUnique();

        }
    }
}
