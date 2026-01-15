using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;



namespace HomeFinish.Infrastructure.Repositories
{
    public class PackageRepository: IPackageRepository
    {
        private readonly HomeFinishDbContext _context;

        public PackageRepository(HomeFinishDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Package>> GetAllAsync()
        {
            return await _context.Packages.ToListAsync();
        }

        public async Task<Package> GetByIdAsync(int id)
        {
            return await _context.Packages.Include(p=>p.Items).ThenInclude(I=>I.Product).FirstOrDefaultAsync(p=>p.PackageId==id);
        }

        public async Task<Package> AddAsync(Package package)
        {
            _context.Packages.Add(package);
            await _context.SaveChangesAsync();
            return package;
        }

        public async Task UpdateAsync(Package package)
        {
            _context.Packages.Update(package);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var package = await _context.Packages.FindAsync(id);
            if (package != null)
            {
                _context.Packages.Remove(package);
                await _context.SaveChangesAsync();
            }
        }

    

}
}
