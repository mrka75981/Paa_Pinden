using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PaaPindenAPI.Repositories;
using Shared.DTOs;
using Shared.Models;

namespace PaaPindenAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;

        public UserController(IUserRepository userRepository, UserManager<User> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsersAsync()
        {
            var users = await _userRepository.GetUsersAsync();
            if(users.Count <= 0)
                return NotFound();
            return Ok(users);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserAsync(string userId)
        {
            var users = await _userRepository.GetUserAsync(userId);
            if (users == null)
                return NotFound();
            return Ok(users);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateUserAsync(UserDTO userDTO)
        {
            try
            {
                string? userId = _userManager.GetUserId(User);
                if (userDTO.UserId != userId)
                {
                    throw new UnauthorizedAccessException();
                }

                await _userRepository.UpdateUserAsync(userDTO);
            }
            catch (Exception e)
            {
                List<string> errors = new List<string>();
                while (e.InnerException != null)
                {
                    errors.Add(e.Message);
                    e = e.InnerException;
                }
                return BadRequest(new ErrorsDTO() { Errors = errors });
            }

            return Ok();
        }
    }
}
