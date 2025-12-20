using HomeFinish.Domain.Shared.Repositories;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace HomeFinish.Application.Common.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string UserId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                if (user == null)
                    return string.Empty;

                // غالبًا الـ UserId موجود في Claim type "sub" أو "nameidentifier"
                return user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            }
        }
    }
}

