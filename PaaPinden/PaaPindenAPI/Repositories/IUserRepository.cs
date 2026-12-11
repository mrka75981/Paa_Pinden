using Microsoft.AspNetCore.Identity;
using Shared.DTOs;
using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetUsersAsync();
        Task<User> GetUserAsync(string userId);
        Task UpdateUserAsync(UserDTO userDTO);
    }
}
