using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using PaaPindenBlazor.DTOs;
using Shared.DTOs;
using System.Security.Claims;

namespace PaaPindenBlazor.Services
{
    public class AccountService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IIdentityAPIService _identityAPIService;
        private readonly IPaaPindenAPIService _paaPindenAPIService;
        private readonly SessionService _sessionService;

        public AccountService(IHttpContextAccessor httpContextAccessor, IIdentityAPIService identityAPIService, IPaaPindenAPIService paaPindenAPIService, SessionService sessionService)
        {
            _httpContextAccessor = httpContextAccessor;
            _identityAPIService = identityAPIService;
            _paaPindenAPIService = paaPindenAPIService;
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

        //is supposed to; update the users username, email, phone number and profile picture. If no errors happen API side the user is logged out and null is returned. Else does not log the user out and returns errors. 
        public async Task<List<string>?> UpdateUserAsync(UserDTO userDTO)
        {
            userDTO.UserId = _sessionService.UserId;
            List<string>? errors = await _paaPindenAPIService.UpdateUserAsync(userDTO);
            if (errors != null)
            {
                await Logout();
            }

            return errors;
        }
    }
}
