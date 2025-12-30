using HomeFinish.Application.Auth.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.AuthModels;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Shared.Services;
using HomeFinish.Infrastructure.Repositories;
using HomeFinish.Presentation.ActionResponseHandler;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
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
        private readonly SignInManager<User> _signInManager;



        public AuthController(
            IAuthRepository authRepository,
            ICartRepository cartRepository,
            IConfiguration configuration,
            IAuthService authService,
            IEmailSender emailSender,
            IGenerateCode generateCode,
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            IResetPasswordCodeRepository resetPasswordCode,
            SignInManager<User> signInManager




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
            _signInManager = signInManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _authRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                return Unauthorized(new { message = "Invalid email or password" });

            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized(new { message = "Invalid email or password" });

            if (!user.EmailConfirmed)
                return Unauthorized(new { message = "Please confirm your email first" });

            // ✅ Sign in
            await _signInManager.SignInAsync(user, false);

            //// ✅ Create Cart Automatically if not exists
            //var cart = await _cartRepository.GetActiveCartByUserIdAsync(user.Id);

            //if (cart == null)
            //{
            //    await _cartRepository.AddAsync(new Cart
            //    {
            //        UserId = user.Id,
            //        CreatedAt = DateTime.UtcNow,
            //        IsCheckedOut = false
            //    });

            //    await _cartRepository.SaveAsync();
            //}

            // ✅ Claims
            var claims = new[]
            {
    new Claim(ClaimTypes.NameIdentifier, user.Id),
    new Claim(ClaimTypes.Email, user.Email!)
};

            // ✅ JWT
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

            // تحقق من الإيميل
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return BadRequest(new { message = "Email is already in use" });

            // تحقق من الرولز
            if (!dto.Roles.Any(r => r.isSelected))
            {
                ModelState.AddModelError("Roles", "You must select at least one role");
                return BadRequest(ModelState);
            }

            // تحقق من الشروط
            if (!dto.AgreeTerms)
            {
                ModelState.AddModelError("AgreeTerms", "You must agree to the terms and conditions");
                return BadRequest(ModelState);
            }


            var newUser = new User()
            {

                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                UserName = dto.Email.Split('@')[0],
                EmailConfirmed = false
            };



            var result = await _userManager.CreateAsync(newUser, dto.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(error.Code, error.Description);

                return BadRequest(ModelState);
            }

            // إضافة الرولز
            await _userManager.AddToRolesAsync(
                newUser,

           dto.Roles.Where(r => r.isSelected).Select(r => r.roleName)
            );
            // الحصول على المستخدم
            var user = await _userManager.FindByEmailAsync(newUser.Email);

            // توليد كود تأكيد البريد
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            // بناء رابط التأكيد مباشرة باستخدام Url.Action
            var callbackUrl = Url.Action(
                "ConfirmEmail",        // Action
                "Auth",                // Controller
                new { userId = user.Id, code = code }, // Params
                Request.Scheme);       // http/https

            //// ترميز الرابط للأمان
            //var encodedUrl = HtmlEncoder.Default.Encode(callbackUrl);

            // إرسال الإيميل
            // إرسال الإيميل
            var isUserRole = dto.Roles.Any(r => r.isSelected && r.roleName.ToLower() == "user");

            if (isUserRole)
            {
                await _emailSender.SendEmailAsync(
                    newUser.Email!,
                    "Confirm Your Email",
                    $"Please confirm your account by <a href='{callbackUrl}'>clicking here</a>."
                );
            }
            else
            {
                var admins = (await _userManager.GetUsersInRoleAsync("Admin"));

                if (admins.Any())
                {
                    var sellerOrAdminRoleCallbackUrl = Url.Action(
                        "ResendEmailConfirmation",
                        "Auth",
                        new { userId = user.Id, code = code, email = user.Email },
                        Request.Scheme);

                    foreach (var admin in admins)
                    {
                        await _emailSender.SendEmailAsync(
                            admin.Email!,
                            $"New Registration: {dto.Roles.FirstOrDefault(r => r.isSelected)?.roleName}",
                            $@"<p><strong>Name:</strong> {dto.FirstName} {dto.LastName}</p>
                               <p><strong>Email:</strong> {dto.Email}</p>
                               <a href='{sellerOrAdminRoleCallbackUrl}'>Click here to approve this user</a>"
                        );
                    }
                }
                else
                {
                    // Fallback: If no admins exist, send the confirmation directly to the user
                    await _emailSender.SendEmailAsync(
                        newUser.Email!,
                        "Confirm Your Email",
                        $"Please confirm your account by <a href='{callbackUrl}'>clicking here</a>."
                    );
                }
            }


            return Ok(new { message = "User created successfully" });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return Ok(new { message = "Logged out successfully" });
        }
        [HttpGet("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation(string userId, string code, string email)
        {
            var callbackUrl = Url.Action(
                "ConfirmEmail",        // Action
                "Auth",                // Controller
                new { userId = userId, code = code }, // Params
                Request.Scheme);
            await _emailSender.SendEmailAsync(
                    email,
                    "Confirm Your Email",
                    $"Please confirm your account by <a href='{callbackUrl}'>clicking here</a>.");

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Confirmation email sent."
            });
        }

        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid input."
                });
            }

            if (userId == null || code == null)
            {
                return BadRequest("Invalid Email");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return BadRequest("No user With this ID");
            }

            //code =Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));

            var result = await _userManager.ConfirmEmailAsync(user, code);

            var processResult = new ProcessResult();
            processResult.Message = result.Succeeded ? "Thank You For Confirming Email" :
                                                        "Error Confirming Your Email";
            processResult.IsSucceeded = result.Succeeded;

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = processResult.Message,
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

//using HomeFinish.Application.Auth.DTOs;
//using HomeFinish.Domain.Entities;
//using HomeFinish.Domain.Shared.AuthModels;
//using HomeFinish.Domain.Shared.Repositories;
//using HomeFinish.Domain.Shared.Services;
//using HomeFinish.Infrastructure.Repositories;
//using HomeFinish.Presentation.ActionResponseHandler;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.DataProtection;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Identity.UI.Services;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.WebUtilities;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.ComponentModel.DataAnnotations;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using System.Text.Encodings.Web;
//using System.Text.RegularExpressions;
//using System.Threading.Tasks;

//namespace HomeFinish.Presentation.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class AuthController : ControllerBase
//    {
//        private readonly IAuthRepository _authRepository;
//        private readonly ICartRepository _cartRepository;
//        private readonly IConfiguration _configuration;
//        private readonly UserManager<User> _userManager;
//        private readonly RoleManager<IdentityRole> _roleManager;
//        private readonly IAuthService _authService;
//        private readonly IEmailSender _emailSender;
//        private readonly IGenerateCode _GenerateCode;
//        private readonly IResetPasswordCodeRepository _resetPasswordCode;
//        private readonly SignInManager<User> _signInManager;

//        public AuthController(
//            IAuthRepository authRepository,
//            ICartRepository cartRepository,
//            IConfiguration configuration,
//            IAuthService authService,
//            IEmailSender emailSender,
//            IGenerateCode generateCode,
//            UserManager<User> userManager,
//            RoleManager<IdentityRole> roleManager,
//            IResetPasswordCodeRepository resetPasswordCode,
//            SignInManager<User> signInManager)
//        {
//            _authRepository = authRepository;
//            _cartRepository = cartRepository;
//            _configuration = configuration;
//            _authService = authService;
//            _emailSender = emailSender;
//            _GenerateCode = generateCode;
//            _userManager = userManager;
//            _roleManager = roleManager;
//            _resetPasswordCode = resetPasswordCode;
//            _signInManager = signInManager;
//        }

//        [HttpPost("login")]
//        public async Task<IActionResult> Login([FromBody] LoginDto dto)
//        {
//            var user = await _authRepository.GetByEmailAsync(dto.Email);

//            if (user == null)
//                return Unauthorized(new { message = "Invalid email or password" });

//            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
//                return Unauthorized(new { message = "Invalid email or password" });

//            if (!user.EmailConfirmed)
//                return Unauthorized(new { message = "Please confirm your email first" });

//            // ✅ Sign in
//            await _signInManager.SignInAsync(user, false);

//            // ✅ Get User Roles
//            var roles = await _userManager.GetRolesAsync(user);
//            var role = roles.FirstOrDefault() ?? "Customer";

//            // ✅ Claims with Role
//            var claims = new List<Claim>
//            {
//                new Claim(ClaimTypes.NameIdentifier, user.Id),
//                new Claim(ClaimTypes.Email, user.Email!),
//                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
//                new Claim(ClaimTypes.Role, role)
//            };

//            // إضافة كل الـ roles لو في أكتر من واحد
//            foreach (var userRole in roles)
//            {
//                claims.Add(new Claim(ClaimTypes.Role, userRole));
//            }

//            // ✅ JWT
//            var key = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
//            );

//            var token = new JwtSecurityToken(
//                issuer: _configuration["Jwt:Issuer"],
//                audience: _configuration["Jwt:Audience"],
//                claims: claims,
//                expires: DateTime.UtcNow.AddMinutes(
//                    int.Parse(_configuration["Jwt:DurationInMinutes"]!)
//                ),
//                signingCredentials: new SigningCredentials(
//                    key, SecurityAlgorithms.HmacSha256)
//            );

//            return Ok(new
//            {
//                token = new JwtSecurityTokenHandler().WriteToken(token),
//                userId = user.Id,
//                email = user.Email,
//                firstName = user.FirstName,
//                lastName = user.LastName,
//                role = role
//            });
//        }

//        [HttpGet("register")]
//        public async Task<IActionResult> Register()
//        {
//            var Roles = await _roleManager.Roles.Select(r => new RolesOfUserDto
//            {
//                id = r.Id,
//                roleName = r.Name!,
//                isSelected = false
//            }).ToListAsync();

//            var response = new RegisterDto
//            {
//                Roles = Roles
//            };

//            return Ok(response);
//        }

//        [HttpPost("register")]
//        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);

//            // تحقق من الإيميل
//            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
//            if (existingUser != null)
//                return BadRequest(new { message = "Email is already in use" });

//            // تحقق من الرولز
//            if (!dto.Roles.Any(r => r.isSelected))
//            {
//                ModelState.AddModelError("Roles", "You must select at least one role");
//                return BadRequest(ModelState);
//            }

//            // تحقق من الشروط
//            if (!dto.AgreeTerms)
//            {
//                ModelState.AddModelError("AgreeTerms", "You must agree to the terms and conditions");
//                return BadRequest(ModelState);
//            }

//            var newUser = new User()
//            {
//                FirstName = dto.FirstName,
//                LastName = dto.LastName,
//                Email = dto.Email,
//                UserName = dto.Email.Split('@')[0],
//                EmailConfirmed = false
//            };

//            var result = await _userManager.CreateAsync(newUser, dto.Password);

//            if (!result.Succeeded)
//            {
//                foreach (var error in result.Errors)
//                    ModelState.AddModelError(error.Code, error.Description);

//                return BadRequest(ModelState);
//            }

//            // إضافة الرولز
//            await _userManager.AddToRolesAsync(
//                newUser,
//                dto.Roles.Where(r => r.isSelected).Select(r => r.roleName)
//            );

//            // الحصول على المستخدم
//            var user = await _userManager.FindByEmailAsync(newUser.Email);

//            // توليد كود تأكيد البريد
//            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

//            // بناء رابط التأكيد مباشرة باستخدام Url.Action
//            var callbackUrl = Url.Action(
//                "ConfirmEmail",
//                "Auth",
//                new { userId = user.Id, code = code },
//                Request.Scheme);

//            // ترميز الرابط للأمان
//            var encodedUrl = HtmlEncoder.Default.Encode(callbackUrl);

//            // إرسال الإيميل
//            await _emailSender.SendEmailAsync(
//                newUser.Email!,
//                "Confirm Your Email",
//                $"Please confirm your account by <a href='{encodedUrl}'>clicking here</a>."
//            );

//            return Ok(new { message = "User created successfully" });
//        }

//        [HttpPost("logout")]
//        public async Task<IActionResult> Logout()
//        {
//            await HttpContext.SignOutAsync();
//            return Ok(new { message = "Logged out successfully" });
//        }

//        [HttpPost("ResendEmailConfirmation")]
//        public async Task<IActionResult> ResendEmailConfirmation([EmailAddress, Required] string email)
//        {
//            var callBackUrl = await _authService.GenerateConfirmEmailUrl(email);
//            var encodedUrl = HtmlEncoder.Default.Encode(callBackUrl);

//            await _emailSender.SendEmailAsync(email, "Confirm Your Email",
//                $"Please confirm your account by <a href='{encodedUrl}'>clicking here</a>.");

//            return Ok(new ApiResponse<object>
//            {
//                Success = true,
//                Message = "Confirmation email sent."
//            });
//        }

//        [HttpGet("ConfirmEmail")]
//        public async Task<IActionResult> ConfirmEmail(string userId, string code)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(new ApiResponse<object>
//                {
//                    Success = false,
//                    Message = "Invalid input."
//                });
//            }

//            if (userId == null || code == null)
//            {
//                return BadRequest("Invalid Email");
//            }

//            var user = await _userManager.FindByIdAsync(userId);
//            if (user == null)
//            {
//                return BadRequest("No user With this ID");
//            }

//            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));

//            var result = await _userManager.ConfirmEmailAsync(user, code);

//            var processResult = new ProcessResult();
//            processResult.Message = result.Succeeded ? "Thank You For Confirming Email" :
//                                                        "Error Confirming Your Email";
//            processResult.IsSucceeded = result.Succeeded;

//            return Ok(new ApiResponse<object>
//            {
//                Success = true,
//                Message = processResult.Message,
//                Data = result
//            });
//        }

//        [HttpPost("ForgetPassword")]
//        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto dto)
//        {
//            var user = await _userManager.FindByEmailAsync(dto.Email);
//            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
//            {
//                return BadRequest(new ApiResponse<object>
//                {
//                    Success = false,
//                    Message = "User not found or email not confirmed."
//                });
//            }

//            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
//            var code = _GenerateCode.GenerateRandomCode();

//            var reset = new ResetPasswordCode
//            {
//                Email = dto.Email,
//                Code = code,
//                Token = token,
//                ExpiryDate = DateTime.UtcNow.AddMinutes(10),
//                IsUsed = false
//            };

//            await _resetPasswordCode.AddAsync(reset);

//            await _emailSender.SendEmailAsync(
//                dto.Email,
//                "Reset Password",
//                $"كود إعادة تعيين كلمة المرور: {code}"
//            );

//            return Ok(new ApiResponse<object>
//            {
//                Success = true,
//                Message = "Password reset code sent to your email."
//            });
//        }

//        [HttpPost("ResetPassword")]
//        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
//        {
//            var record = await _resetPasswordCode.GetValidCodeAsync(dto.Email, dto.Code);

//            if (record == null)
//                return BadRequest("the code is wrong or not valid");

//            var user = await _userManager.FindByEmailAsync(dto.Email);
//            if (user == null)
//                return BadRequest("The Email Address is wrong");

//            var result = await _userManager.ResetPasswordAsync(
//                user,
//                record.Token,
//                dto.NewPassword
//            );

//            if (!result.Succeeded)
//                return BadRequest(result.Errors);

//            await _resetPasswordCode.MarkAsUsedAsync(record);

//            return Ok("The Password has been changed");
//        }
//    }
//}