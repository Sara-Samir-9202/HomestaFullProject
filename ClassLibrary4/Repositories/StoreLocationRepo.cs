using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Infrastructure.Repositories
{
    public class StoreLocationRepo:GenericRepository<StoreLocation>,IStoreLocationRepo
    {
        private readonly HomeFinishDbContext _context;

        public StoreLocationRepo(HomeFinishDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
