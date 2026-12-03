using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Data;

namespace PaaPindenAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly PaaPindenContext _paaPindenContext;

        public UserRepository(PaaPindenContext paaPindenContext)
        {
            _paaPindenContext = paaPindenContext;
        }

        public Task<User> GetUserAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<User>> GetUsersAsync()
        {
            List<User> users = await _paaPindenContext.Users.ToListAsync();
            if (users.Count <= 0)
            {
                // Do something
            }
            return users;
        }
    }
}
