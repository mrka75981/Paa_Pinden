using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Data;
using Shared.DTOs;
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
            User? user = users.FirstOrDefault(u => u.Id == userId);
            return user!;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            List<User> users = await _paaPindenContext.Users.ToListAsync();
            return users;
        }

        public async Task UpdateUserAsync(UserDTO userDTO)
        {
            List<User> users = await _paaPindenContext.Users.ToListAsync();
            User? userToBeEdited = users.FirstOrDefault(u => u.Id == userDTO.UserId);
            if (userToBeEdited != null)
            {
                userToBeEdited.UserName = userDTO.UserName;
                userToBeEdited.NormalizedUserName = userDTO.UserName?.ToUpper();
                userToBeEdited.Email = userDTO.Email;
                userToBeEdited.NormalizedEmail = userDTO.Email?.ToUpper();
                userToBeEdited.PhoneNumber = userDTO.PhoneNumber;
                userToBeEdited.ProfilePictureName = userDTO.ProfilePictureName;

                await _paaPindenContext.SaveChangesAsync();
            }
        }
    }
}
