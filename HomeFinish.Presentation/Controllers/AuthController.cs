using HomeFinish.Application.Auth.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Shared.Services;
using HomeFinish.Infrastructure.Repositories;
using HomeFinish.Presentation.ActionResponseHandler;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace HomeFinish.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IAuthService _authService;
        private readonly IEmailSender _emailSender;
        private readonly IGenerateCode _GenerateCode;
        private readonly IResetPasswordCodeRepository _resetPasswordCode;

        public AuthController(
            IAuthRepository authRepository,
            ICartRepository cartRepository,
            IConfiguration configuration,
            IAuthService authService,
            IEmailSender emailSender,
            IGenerateCode generateCode,
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            IResetPasswordCodeRepository resetPasswordCode


            )
        {
            _authRepository = authRepository;
            _cartRepository = cartRepository;
            _configuration = configuration;
            _authService = authService;
            _emailSender = emailSender;
            _GenerateCode = generateCode;
            _userManager = userManager;
            _roleManager = roleManager;
            _resetPasswordCode = resetPasswordCode;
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
        [HttpGet("register")]
        public async Task<IActionResult> Register()
        {
            var Roles = await _roleManager.Roles.Select(r => new RolesOfUserDto
            {
                id = r.Id,
                roleName = r.Name!,
                isSelected = false
            }).ToListAsync();
            var response = new RegisterDto
            {
                Roles = Roles
            };
            return Ok(response);
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var existingUser = await _authRepository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                return BadRequest(new { message = "Email is already in use" });
            }
            if (!dto.Roles.Any(r => r.isSelected))
            {
                ModelState.AddModelError("Roles", "you must select at least one role for the user you add");
                return BadRequest(ModelState);
            }
            if(dto.AgreeTerms==false)
            {
                ModelState.AddModelError("AgreeTerms", "you must agree to the terms and conditions");
                return BadRequest(ModelState);
            }

            var newUser = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                UserName = dto.Email,
                PasswordHash = dto.Password
            };
            var result = await _userManager.CreateAsync(newUser, dto.Password);
            if (!result.Succeeded)
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("Roles", item.Description);
                }
            await _userManager.AddToRolesAsync(newUser, dto.Roles.Where(r => r.isSelected).Select(r => r.roleName));
            return Ok("Created");
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return Ok(new { message = "Logged out successfully" });
        }
        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation([EmailAddress, Required] string email)
        {
            var callBackUrl = await _authService.GenerateConfirmEmailUrl(email);
            var encodedUrl = HtmlEncoder.Default.Encode(callBackUrl);

            await _emailSender.SendEmailAsync(email, "Confirm Your Email",
                $"Please confirm your account by <a href='{encodedUrl}'>clicking here</a>.");

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Confirmation email sent."
            });
        }

        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid input."
                });
            }

            var result = await _authService.EmailConfirmationAsync(dto.userId, dto.code);

            if (!result.IsSucceeded)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result.Message
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result.Message,
                Data = result
            });
        }
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "User not found or email not confirmed."
                });
            }
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var code = _GenerateCode.GenerateRandomCode();

            var reset = new ResetPasswordCode
            {
                Email = dto.Email,
                Code = code,
                Token = token,
                ExpiryDate = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            };
           await _resetPasswordCode.AddAsync(reset);
            await _emailSender.SendEmailAsync(
       dto.Email,
       "Reset Password",
       $"كود إعادة تعيين كلمة المرور: {code}"
   );
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Password reset code sent to your email."
            });




        }
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var record = await _resetPasswordCode
        .GetValidCodeAsync(dto.Email, dto.Code);

            if (record == null)
                return BadRequest("the code is wrong or not valid");

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return BadRequest("The Email Address is wrong");

            var result = await _userManager.ResetPasswordAsync(
                user,
                record.Token,
                dto.NewPassword
            );

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _resetPasswordCode.MarkAsUsedAsync(record);

            return Ok("The Password has been changed");
        }

    }
}
