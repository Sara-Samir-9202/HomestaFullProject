using HomeFinish.Domain.Entities;
using System.Linq.Expressions;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IProductImageRepository : IGenericRepository<ProductImage>
    {
        Task<List<ProductImage>> GetAllImageAsync(Expression<Func<ProductImage, bool>> predicate);
    }
}
