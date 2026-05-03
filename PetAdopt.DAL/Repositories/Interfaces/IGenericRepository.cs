using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace PetAdopt.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);      
        void Update(T entity);
        void Delete(T entity);
    }
}
