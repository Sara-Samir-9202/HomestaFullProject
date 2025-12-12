using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly HomeFinishDbContext _context;
        protected readonly DbSet<T> _dbSet;
        public GenericRepository(HomeFinishDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public void Delete(T entity)
        {
           
              _dbSet.Remove(entity);
           
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }


    }
}
