using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly HomeFinishDbContext _context;

        public AuthRepository(HomeFinishDbContext context) => _context = context;

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public Task<User?> GetByIdAsync(string id)
        {
            throw new NotImplementedException();
        }
    }
}
