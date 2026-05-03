using PetAdopt.DAL.Data;
using PetAdopt.DAL.Entities;
using PetAdopt.DAL.Repositories.Implementations;

namespace PetAdopt.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<User> Users { get; }
        IGenericRepository<Pet> Pets { get; }
        IGenericRepository<AdoptionRequest> AdoptionRequests { get; }
        IGenericRepository<Favorite> Favorites { get; }
        IGenericRepository<Review> Reviews { get; }

        Task<int> SaveChangesAsync();
    }
}
