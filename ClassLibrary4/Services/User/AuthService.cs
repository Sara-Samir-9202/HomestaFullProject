using AutoMapper;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.AuthModels;
using HomeFinish.Domain.Shared.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Infrastructure.Services.User
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Domain.Entities.User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IEmailSender emailSender;
        private readonly IDataProtector _protector;
        private readonly IHttpContextAccessor _httpContext;
        private readonly IUrlHelper _urlHelper;
        //public AuthService(
        //     UserManager<Domain.Entities.User> userManager,
        //RoleManager<IdentityRole> roleManager,
        //IConfiguration configuration,
        //IMapper mapper,
        //IEmailSender emailSender,
        //IDataProtector protector,
        //IHttpContextAccessor httpContext,
        //IUrlHelper urlHelper


        //    )
        //{
        //   // _userManager = userManager;
        //   // _roleManager = roleManager;
        //    //_configuration = configuration;
        //   // _mapper = mapper;
        //    //this.emailSender = emailSender;
        //   // _protector = protector;
        //  //  _httpContext = httpContext;
        //  //  _urlHelper = urlHelper;

        //}

        public async Task<string> GenerateConfirmEmailUrl(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = _protector.Protect(code);

            var request = _httpContext.HttpContext!.Request;

            var callbackUrl = request.Scheme + "://" + request.Host +
                  _urlHelper.Action("ConfirmEmail", "Auth",
                                    new { userId = user.Id, code = code });
            return callbackUrl;
        }

        public async Task<ProcessResult> EmailConfirmationAsync(string UserId, string code)
        {
            if (UserId == null || code == null)
            {
                return new ProcessResult { Message = "Invalid Email" };
            }

            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                return new ProcessResult { Message = "No user With this ID" };
            }

            code =/* Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));*/
                    _protector.Unprotect(code);
            var result = await _userManager.ConfirmEmailAsync(user, code);

            var processResult = new ProcessResult();
            processResult.Message = result.Succeeded ? "Thank You For Confirming Email" :
                                                        "Error Confirming Your Email";
            processResult.IsSucceeded = result.Succeeded;

            return processResult;
        }

    }
}
