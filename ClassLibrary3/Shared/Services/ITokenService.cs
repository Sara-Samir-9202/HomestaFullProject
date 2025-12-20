using HomeFinish.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Domain.Shared.Services
{
    public interface ITokenService
    {
        Task<string> CreateToken(User user);
    }
}
