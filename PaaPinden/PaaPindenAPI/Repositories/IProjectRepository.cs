using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public interface IProjectRepository
    {
        Task<Project> GetProjectAsync(int id, string userId);
        Task<List<Project>> GetUserProjectsAsync(string userId, string loggedUser);
        Task CreateProjectAsync(Project project);
        Task UpdateProjectAsync(Project project, string userId);
        Task DeleteProjectAsync(int id, string userId);
    }
}
