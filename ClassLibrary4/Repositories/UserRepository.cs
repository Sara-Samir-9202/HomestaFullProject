using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;
using System;


namespace HomeFinish.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly HomeFinishDbContext _context;

        public UserRepository(HomeFinishDbContext context)
        {
            _context = context;
        }

        public async Task<User> AddAsync(User user)
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return user;
            }

        public async Task<bool> DeleteAsync(string id)
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null) return false;
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return true;
            }

        public async Task<List<User>> GetAllAsync() => await _context.Users.ToListAsync();

       public async Task<User?> GetByIdAsync(string id) => await _context.Users.FindAsync(id);

       public async Task<User> UpdateAsync(User user)
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return user;
            }
        }
    }
    
