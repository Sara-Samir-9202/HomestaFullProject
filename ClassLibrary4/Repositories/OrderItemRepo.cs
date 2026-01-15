using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using System;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Infrastructure.Repositories
{
    public class OrderItemRepo : GenericRepository<OrderItem>, IOrderItemRepo
    {
        private readonly HomeFinishDbContext _context;
        public OrderItemRepo(HomeFinishDbContext context) : base(context)
        {
            _context = context;
        }
    }
        
}
