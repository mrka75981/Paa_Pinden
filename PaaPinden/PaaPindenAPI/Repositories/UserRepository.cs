using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Data;
using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly PaaPindenContext _paaPindenContext;

        public UserRepository(PaaPindenContext paaPindenContext)
        {
            _paaPindenContext = paaPindenContext;
        }

        public async Task<User> GetUserAsync(string userId)
        {
            List<User> users = await _paaPindenContext.Users.ToListAsync();
            var user = users.FirstOrDefault(u => u.Id == userId);
            return user;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            List<User> users = await _paaPindenContext.Users.ToListAsync();
            return users;
        }
    }
}
