using HomeFinish.Domain.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HomeFinish.Domain.Entities;
namespace HomeFinish.Infrastructure.Services.User
{
    public class TokenService : ITokenService
    {
        public Task<string> CreateToken(Domain.Entities.User user)
        {
            throw new NotImplementedException();
        }
    }
}
