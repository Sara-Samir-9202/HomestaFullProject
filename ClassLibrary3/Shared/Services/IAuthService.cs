using HomeFinish.Domain.Shared.AuthModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Domain.Shared.Services
{
    public interface IAuthService
    {
        public Task<string> GenerateConfirmEmailUrl(string email);
        Task<ProcessResult> EmailConfirmationAsync(string UserId, string code);
    }
}
