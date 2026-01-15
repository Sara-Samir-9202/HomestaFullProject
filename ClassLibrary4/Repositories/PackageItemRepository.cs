using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Entities;
using HomeFinish.DataAccess;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Infrastructure.Repositories
{
    public class PackageItemRepository : IPackageItemRepository
    {
        private readonly HomeFinishDbContext _context;

        public PackageItemRepository(HomeFinishDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PackageItem>> GetAllAsync(int packageId)
        {
            return await _context.PackageItems
                .Where(pi => pi.PackageId == packageId)
                .ToListAsync();
        }

        public async Task<PackageItem> GetByIdAsync(int id)
        {
            return await _context.PackageItems.FindAsync(id);
        }

        public async Task AddAsync(PackageItem item)
        {
            await _context.PackageItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PackageItem item)
        {
            _context.PackageItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.PackageItems.FindAsync(id);
            if (item != null)
            {
                _context.PackageItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }

}
