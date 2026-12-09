using Microsoft.AspNetCore.Identity;
using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetUsersAsync();

        Task<User> GetUserAsync(string userId);
    }
}
