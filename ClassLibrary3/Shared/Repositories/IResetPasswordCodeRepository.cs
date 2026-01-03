using HomeFinish.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IResetPasswordCodeRepository
    {
        Task AddAsync(ResetPasswordCode resetPasswordCode);
        Task<ResetPasswordCode?> GetValidCodeAsync(string email, string code);

        Task MarkAsUsedAsync(ResetPasswordCode resetPasswordCode);
        Task InvalidatePreviousCodesAsync(string email);

    }
}
