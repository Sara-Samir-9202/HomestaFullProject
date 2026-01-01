using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Infrastructure.Repositories
{
    public class ResetPasswordCodeRepository : IResetPasswordCodeRepository
    {
        private readonly HomeFinishDbContext _context;
        public ResetPasswordCodeRepository(HomeFinishDbContext context)
        {
                _context = context;
        }
        public async Task AddAsync(ResetPasswordCode resetPasswordCode)
        {
             _context.ResetPasswordCodes.Add(resetPasswordCode);
             await _context.SaveChangesAsync();
        }

        public async Task<ResetPasswordCode?> GetValidCodeAsync(string email, string code)
        {
            return await _context.ResetPasswordCodes
            .FirstOrDefaultAsync(x =>
                x.Email == email &&
                x.Code == code &&
                !x.IsUsed &&
                x.ExpiryDate > DateTime.UtcNow);
        }

        public async Task MarkAsUsedAsync(ResetPasswordCode resetPasswordCode)
        {
            resetPasswordCode.IsUsed = true;
            _context.ResetPasswordCodes.Update(resetPasswordCode);
            await _context.SaveChangesAsync();
        }
        public async Task InvalidatePreviousCodesAsync(string email)
        {
            var codes = await _context.ResetPasswordCodes
                .Where(x => x.Email == email && !x.IsUsed)
                .ToListAsync();

            foreach (var code in codes)
                code.IsUsed = true;

            await _context.SaveChangesAsync();
        }

    }
}
