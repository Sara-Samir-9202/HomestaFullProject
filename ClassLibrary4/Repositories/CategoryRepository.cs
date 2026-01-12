using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        protected readonly HomeFinishDbContext _context;
        protected readonly DbSet<Category> _dbSet;

        public CategoryRepository(HomeFinishDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Category>();
        }

    
        public async Task<List<Category>> SearchAsync(string keyword)
        {
            return await _context.Categories
                .Where(c => !c.IsDeleted && c.Name.Contains(keyword))
                .ToListAsync();
        }

        public async Task<Category> GetCategoryBySubCategoryIdAsync(int subCategoryId)
        {
            return await _context.Categories
                .Include(c => c.SubCategories)
                .Where(c => !c.IsDeleted && c.SubCategories.Any(sc => sc.SubCategoryId == subCategoryId && !sc.IsDeleted))
                .FirstOrDefaultAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Where(c => c.CategoryId == id && !c.IsDeleted)
                .Include(c => c.SubCategories.Where(sc => !sc.IsDeleted))
                .FirstOrDefaultAsync();
        }


        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories
                .Where(c => !c.IsDeleted)
                .Include(c => c.SubCategories.Where(sc => !sc.IsDeleted))
                .ToListAsync();
        }


        public async Task AddAsync(Category entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(Category entity)
        {
            _dbSet.Update(entity);
        }


        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null || category.IsDeleted)
                return;

            category.IsDeleted = true;
            category.DeletedAt = DateTime.UtcNow;

            foreach (var sub in category.SubCategories)
            {
                if (!sub.IsDeleted)
                {
                    sub.IsDeleted = true;
                    sub.DeletedAt = DateTime.UtcNow;
                }
            }

            _dbSet.Update(category);
        }


        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Delete(Category entity)
        {
            if (entity.IsDeleted)
                return;

            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;

            if (entity.SubCategories != null)
            {
                foreach (var sub in entity.SubCategories)
                {
                    if (!sub.IsDeleted)
                    {
                        sub.IsDeleted = true;
                        sub.DeletedAt = DateTime.UtcNow;
                    }
                }
            }

            _dbSet.Update(entity);
        }

    }
}



