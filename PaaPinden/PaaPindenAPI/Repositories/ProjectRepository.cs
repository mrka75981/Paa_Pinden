using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Data;
using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly PaaPindenContext _paaPindenContext;

        public ProjectRepository(PaaPindenContext paaPindenContext)
        {
            _paaPindenContext = paaPindenContext;
        }
        public async Task CreateProjectAsync(Project project)
        {
            if (project.Title == string.Empty || project.Needle == string.Empty || project.Recipe == string.Empty ||
                project.Round == 0 || project.Stitch == 0 || project.Title == string.Empty || project.UserId == string.Empty || project.YarnType == string.Empty)
                throw new ArgumentException();

            await _paaPindenContext.Projects.AddAsync(project);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task DeleteProjectAsync(int id, string userId)
        {
            if (id <= 0)
                throw new ArgumentException();

            var project = await _paaPindenContext.Projects.FindAsync(id);

            if (project == null)
                throw new KeyNotFoundException();

            if (project.UserId != userId)
                throw new UnauthorizedAccessException();

            _paaPindenContext.Projects.Remove(project);
            await _paaPindenContext.SaveChangesAsync();

        }

        public async Task<Project> GetProjectAsync(int id, string UserId)
        {

            if (id <= 0)
                throw new ArgumentException();

            var project = await _paaPindenContext.Projects.FindAsync(id);
            
            if (project == null) 
                throw new KeyNotFoundException();

            if (project.UserId != UserId)
                throw new UnauthorizedAccessException();

            return project;
        }

        public async Task<List<Project>> GetUserProjectsAsync(string userId, string loggedUserId)
        {
            if (userId == null)
                throw new ArgumentException();

            if (loggedUserId == null)
                throw new UnauthorizedAccessException(); 

            var projects = await _paaPindenContext.Projects.Where(c => c.UserId == userId).ToListAsync();

            if (projects == null)
                throw new KeyNotFoundException();

            if (projects.All(c => c.UserId == loggedUserId))
                return projects;

            throw new UnauthorizedAccessException();
        }

        public async Task UpdateProjectAsync(Project project, string userId)
        {
            if (project.Title == string.Empty || project.Needle == string.Empty || project.Recipe == string.Empty ||
            project.Round == 0 || project.Stitch == 0 || project.Title == string.Empty || project.UserId == string.Empty || project.YarnType == string.Empty)
                throw new ArgumentException();

            var changeProject = await GetProjectAsync(project.Id, userId);

            changeProject.Needle = project.Needle;
            changeProject.Note = project.Note;
            changeProject.PicturePath = project.PicturePath;
            changeProject.Recipe = project.Recipe;
            changeProject.Round = project.Round;
            changeProject.Stitch = project.Stitch;
            changeProject.Title = project.Title;
            changeProject.YarnType = project.YarnType;

            await _paaPindenContext.SaveChangesAsync();
        }
    }
}
