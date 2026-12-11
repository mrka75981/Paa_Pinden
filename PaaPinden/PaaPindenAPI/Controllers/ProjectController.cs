using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PaaPindenAPI.Data;
using PaaPindenAPI.Repositories;
using Shared.DTOs;
using Shared.Models;

namespace PaaPindenAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectRepository _projectRepository;
        private readonly UserManager<User> _userManager;
        private readonly string? loggedUserId;

        public ProjectController(IProjectRepository projectRepository, UserManager<User> userManager)
        {
            _projectRepository = projectRepository;
            _userManager = userManager;
            loggedUserId = _userManager.GetUserId(User);
        }
        [HttpPost]
        public async Task<IActionResult> CreateProjectAsync(Project sentProject)
        {
            await _projectRepository.CreateProjectAsync(sentProject);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProjectAsync(int id)
        {

            await _projectRepository.DeleteProjectAsync(id, loggedUserId);
            return Ok();
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserProjectsAsync(string userId)
        {

            var projects = await _projectRepository.GetUserProjectsAsync(userId, loggedUserId);
            return Ok(projects);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProjectAsync(int id)
        {
            var project = await _projectRepository.GetProjectAsync(id, loggedUserId);
            return Ok(project);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProjectAsync(Project project)
        {
            await _projectRepository.UpdateProjectAsync(project, loggedUserId);
            return Ok();
        }
    }
}
