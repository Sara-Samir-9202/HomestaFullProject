using HomeFinish.Application.Auth.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HomeFinish.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IConfiguration _configuration;

        public AuthController(
            IAuthRepository authRepository,
            ICartRepository cartRepository,
            IConfiguration configuration)
        {
            _authRepository = authRepository;
            _cartRepository = cartRepository;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _authRepository.GetByEmailAsync(dto.Email);

            if (user == null || user.PasswordHash != dto.Password)
                return Unauthorized(new { message = "Invalid email or password" });

            // ✅ Create Cart Automatically if not exists
            var cart = await _cartRepository.GetActiveCartByUserIdAsync(user.Id);

            if (cart == null)
            {
                var newCart = new Cart
                {
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsCheckedOut = false
                };

                await _cartRepository.AddAsync(newCart);
                await _cartRepository.SaveAsync();
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    int.Parse(_configuration["Jwt:DurationInMinutes"]!)
                ),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                userId = user.Id
            });
        }
    }
}
