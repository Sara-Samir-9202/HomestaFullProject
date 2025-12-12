using HomeFinish.Domain.Entities;
using HomeFinish.DataAccess;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category> , ICategoryRepository
    {
        public CategoryRepository(HomeFinishDbContext context) : base(context)
        {
        }
    }
}
