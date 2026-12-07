using Microsoft.AspNetCore.Mvc;
using PaaPindenAPI.Repositories;

namespace PaaPindenAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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
    }
}
