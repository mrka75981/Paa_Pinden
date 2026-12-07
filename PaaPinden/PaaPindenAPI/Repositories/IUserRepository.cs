using Microsoft.AspNetCore.Identity;
using PaaPindenAPI.Data;

namespace PaaPindenAPI.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetUsersAsync();

        Task<User> GetUserAsync(string userId);
    }
}
