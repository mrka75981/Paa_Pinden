using PaaPindenBlazor.DTOs;

namespace PaaPindenBlazor.Services
{
    public interface IIdentityAPIService
    {
        public string? ErrorMessage { get; }
        public bool IsBusy { get; }
        public string? SuccessMessage { get; }
        public List<string> ApiErrors { get; }

        Task HandleLoginAsync(LoginModel loginModel);
        void Logout();
        Task HandleRegisterAsync(RegisterModel registerModel);
    }
}
