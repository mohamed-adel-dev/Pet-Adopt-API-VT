using PetAdopt.DAL.Data;
using PetAdopt.DAL.Entities;
using PetAdopt.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.DAL.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        public IGenericRepository<User> Users { get; private set; }

        public IGenericRepository<Pet> Pets { get; private set; }

        public IGenericRepository<AdoptionRequest> AdoptionRequests { get; private set; }

        public IGenericRepository<Favorite> Favorites { get; private set; }

        public IGenericRepository<Review> Reviews { get; private set; }

        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Users = new GenericRepository<User>(context);
            Pets = new GenericRepository<Pet>(context);
            AdoptionRequests = new GenericRepository<AdoptionRequest>(context);
            Favorites = new GenericRepository<Favorite>(context);
            Reviews = new GenericRepository<Review>(context);
        }
        public void Dispose()
            => _context.Dispose();

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();

    }
}
