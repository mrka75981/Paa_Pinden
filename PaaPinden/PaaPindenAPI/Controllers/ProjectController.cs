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

        public ProjectController(IProjectRepository projectRepository, UserManager<User> userManager)
        {
            _projectRepository = projectRepository;
            _userManager = userManager;
        }
        [HttpPost]
        public async Task<IActionResult> CreateProjectAsync(Project sentProject)
        {
            if (sentProject == null)
            {
                return BadRequest();
            }
            await _projectRepository.CreateProjectAsync(sentProject);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProjectAsync(int id)
        {
            string? userId = _userManager.GetUserId(User);
            List<Project> projects = new List<Project>();
            if (userId != null)
            {
                projects = await _projectRepository.GetUserProjectsAsync(userId);
            }

            if (id < 0)
            {
                return BadRequest();
            }
            else if (!projects.Select(p => p.Id).Contains(id))
            {
                return Unauthorized();
            }
            await _projectRepository.DeleteProjectAsync(id);
            return Ok();
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserProjectsAsync(string userId)
        {
            if (userId == null)
            {
                return BadRequest();
            }
            var projects = await _projectRepository.GetUserProjectsAsync(userId);
            return Ok(projects);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProjectAsync(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }
            var project = await _projectRepository.GetProjectAsync(id);
            return Ok(project);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProjectAsync(Project project)
        {
            string? userId = _userManager.GetUserId(User);
            List<Project> projects = new List<Project>();
            if (userId != null)
            {
                projects = await _projectRepository.GetUserProjectsAsync(userId);
            }

            if (project == null || project.Id <= 0)
            {
                return BadRequest();
            }
            else if (!projects.Select(p => p.Id).Contains(project.Id))
            {
                return Unauthorized();
            }

            await _projectRepository.UpdateProjectAsync(project);
            return Ok();
        }
    }
}
