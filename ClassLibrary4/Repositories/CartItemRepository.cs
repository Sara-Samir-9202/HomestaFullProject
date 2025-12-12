using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Entities;
using HomeFinish.DataAccess;


namespace HomeFinish.Infrastructure.Repositories
{
    public class CartItemRepository : GenericRepository<CartItem>, ICartItemRepository
    {
        public CartItemRepository(HomeFinishDbContext context) : base(context) { }
    }

}
