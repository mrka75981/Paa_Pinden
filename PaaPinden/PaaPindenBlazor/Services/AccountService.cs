using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using PaaPindenBlazor.DTOs;
using System.Security.Claims;

namespace PaaPindenBlazor.Services
{
    public class AccountService
    {
        IHttpContextAccessor _httpContextAccessor;
        IIdentityAPIService _identityAPIService;
        SessionService _sessionService;

        public AccountService(IHttpContextAccessor httpContextAccessor, IIdentityAPIService identityAPIService, SessionService sessionService)
        {
            _httpContextAccessor = httpContextAccessor;
            _identityAPIService = identityAPIService;
            _sessionService = sessionService;
        }

        public async Task Login(LoginModel loginModel)
        {
            HttpContext? httpContext = _httpContextAccessor.HttpContext;

            await _identityAPIService.HandleLoginAsync(loginModel);

            if (_identityAPIService.ErrorMessage == null)
            {
                //now that the accesstoken belonging to the current session having to do with the user and identifying the user when making API calls,
                //we have the information needed to make and add a cookie for the user which will make [authorize] trip properly
                List<Claim> claims = new List<Claim>()
                {
                    new(ClaimTypes.NameIdentifier, _sessionService.UserId!),
                    new(ClaimTypes.Name, _sessionService.Email!)
                };
                claims.AddRange((_sessionService.Roles ?? new List<string>())
                    .Select(role => new Claim(ClaimTypes.Role, role)));

                ClaimsIdentity identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                if (httpContext != null)
                {
                    await httpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(identity));
                }
                //end of cookie stuff
            }
        }

        public async Task Logout()
        {
            HttpContext? httpContext = _httpContextAccessor.HttpContext;
            _sessionService.RemoveUserFromSession();

            if (httpContext != null)
            {
                await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }

        public async Task Register(RegisterModel registerModel)
        {
            await _identityAPIService.HandleRegisterAsync(registerModel);
        }

        public async Task ManageInfo(ManageInfoModel manageInfoModel)
        {
            await _identityAPIService.HandleManageInfoAsync(manageInfoModel);
            await Logout();
            await Login(new LoginModel() { Email = manageInfoModel.Email, Password = manageInfoModel.NewPassword });
        }
    }
}
