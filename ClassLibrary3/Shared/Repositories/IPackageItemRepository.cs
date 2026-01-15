using HomeFinish.Domain.Entities;


namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IPackageItemRepository
    {
        Task<IEnumerable<PackageItem>> GetAllAsync(int packageId);
        Task<PackageItem> GetByIdAsync(int id);
        Task AddAsync(PackageItem item);
        Task UpdateAsync(PackageItem item);
        Task DeleteAsync(int id);
    }
    
}
