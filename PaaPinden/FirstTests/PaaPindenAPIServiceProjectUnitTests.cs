using Azure;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaaPindenAPI.Data;
using PaaPindenBlazor.DTOs;
using PaaPindenBlazor.Services;
using Shared.Models;
using System.Net.Http.Json;
using Tests.AuthServices;

namespace Tests;

[TestClass]
public class PaaPindenAPIServiceProjectUnitTests
{
    private string? _userId;
    private const string _testEmail = "kaede@weeb.dk";
    private const string _testPassword = "Asd!123";

    private PaaPindenContext? _paaPindenContextTest;
    private Project? _testInitializeProject;
    private Project? _testInitializeProject2;
    private Project? _testInitializeProject3;
    private ServiceProvider? _provider;
    private PaaPindenAPIService? _paaPindenAPIService;

    [TestInitialize]
    public async Task Init()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddScoped<TestHeaderHandler>();
        services.AddHttpClient("PaaPindenClient", client => client.BaseAddress = new Uri("https://localhost:7142/"))
            .AddHttpMessageHandler<TestHeaderHandler>();
        _provider = services.BuildServiceProvider();
        IHttpClientFactory factory = _provider.GetRequiredService<IHttpClientFactory>();
        _paaPindenAPIService = new PaaPindenAPIService(factory);

        TestHeaderHandler headerHandler = _provider.GetRequiredService<TestHeaderHandler>();
        using var httpClient = factory.CreateClient("PaaPindenClient");

        _paaPindenContextTest = new PaaPindenContext(new DbContextOptionsBuilder<PaaPindenContext>()
            .UseSqlServer("Data Source=localhost\\SQLEXPRESS;Initial Catalog=PaaPindenDb;Integrated Security=true;Encrypt=true;Trust Server Certificate=True").Options);
        _paaPindenContextTest.Database.EnsureDeleted();
        _paaPindenContextTest.Database.EnsureCreated();

        var registerResponse = await httpClient.PostAsJsonAsync("register", new{ Email = _testEmail, Password = _testPassword });
        var loginResponse = await httpClient.PostAsJsonAsync("login", new LoginModel() { Email = _testEmail, Password = _testPassword });
        if (loginResponse.IsSuccessStatusCode)
        {
            AccessTokenResponse? token = await loginResponse.Content.ReadFromJsonAsync<AccessTokenResponse>();
            if (token != null)
            {
                TestHeaderHandler.AccessToken = token.AccessToken;
            }
        }
        var userInfoResponse = await httpClient.GetAsync("account/me");
        if (userInfoResponse.IsSuccessStatusCode)
        {
            CurrentUserResponse? currentUserResponse = await userInfoResponse.Content.ReadFromJsonAsync<CurrentUserResponse>();
            if (currentUserResponse != null)
            {
                _userId = currentUserResponse.UserId;
            }
        }

        await DatabaseInit();
    }

    private async Task DatabaseInit()
    {
        _testInitializeProject = new Project()
        {
            Title = "First Project",
            Note = "This is a test project.",
            Needle = "Size 8",
            YarnType = "Wool",
            Recipe = "Test Recipe",
            Round = 10,
            Stitch = 20,
            UserId = _userId
        };
        
        _testInitializeProject2 = new Project()
        {
            Title = "Secound Project",
            Note = "This is also a test project.",
            Needle = "Size 10",
            YarnType = "Wool 2",
            Recipe = "Also Test Recipe",
            Round = 12,
            Stitch = 22,
            UserId = _userId
        };

        _testInitializeProject3 = new Project()
        {
            Title = "Not updated Project",
            Note = "This is also a test project.",
            Needle = "Size 10",
            YarnType = "Wool 2",
            Recipe = "Also Test Recipe",
            Round = 12,
            Stitch = 22,
            UserId = _userId
        };

        _paaPindenContextTest.Projects.Add(_testInitializeProject);
        _paaPindenContextTest.Projects.Add(_testInitializeProject2);
        _paaPindenContextTest.Projects.Add(_testInitializeProject3);
        _paaPindenContextTest.SaveChanges();
    }

    [TestMethod]
    public async Task GetProjectAsync()
    {
        // Arrange
        int projectId = _testInitializeProject.Id;

        // Act
        Project? project = await _paaPindenAPIService.GetProjectAsync(projectId);

        // Assert
        Assert.IsNotNull(project);
        Assert.AreEqual(_testInitializeProject.Title, project.Title);
        Assert.AreEqual(_testInitializeProject.Note, project.Note);
        Assert.AreEqual(_testInitializeProject.Needle, project.Needle);
        Assert.AreEqual(_testInitializeProject.YarnType, project.YarnType);
        Assert.AreEqual(_testInitializeProject.Recipe, project.Recipe);
        Assert.AreEqual(_testInitializeProject.Round, project.Round);
        Assert.AreEqual(_testInitializeProject.Stitch, project.Stitch);
        Assert.AreEqual(_testInitializeProject.UserId, project.UserId);

    }

    [TestMethod]
    public async Task GetUserProjectsAsync()
    {
        // Arrange
        string userId = _userId;

        // Act
        List<Project> userProjects = await _paaPindenAPIService.GetUserProjectsAsync(userId);

        // Assert
        Assert.IsNotNull(userProjects);
        Assert.IsTrue(userProjects.Count > 0);
        Assert.AreEqual(_testInitializeProject.Title, userProjects[0].Title);
        Assert.AreEqual(_testInitializeProject.Note, userProjects[0].Note);
        Assert.AreEqual(_testInitializeProject.Needle, userProjects[0].Needle);
        Assert.AreEqual(_testInitializeProject.YarnType, userProjects[0].YarnType);
        Assert.AreEqual(_testInitializeProject.Recipe, userProjects[0].Recipe);
        Assert.AreEqual(_testInitializeProject.Round, userProjects[0].Round);
        Assert.AreEqual(_testInitializeProject.Stitch, userProjects[0].Stitch);
        Assert.AreEqual(_testInitializeProject.UserId, userProjects[0].UserId);
        Assert.AreEqual(_testInitializeProject2.Title, userProjects[1].Title);
        Assert.AreEqual(_testInitializeProject2.Note, userProjects[1].Note);
        Assert.AreEqual(_testInitializeProject2.Needle, userProjects[1].Needle);
        Assert.AreEqual(_testInitializeProject2.YarnType, userProjects[1].YarnType);
        Assert.AreEqual(_testInitializeProject2.Recipe, userProjects[1].Recipe);
        Assert.AreEqual(_testInitializeProject2.Round, userProjects[1].Round);
        Assert.AreEqual(_testInitializeProject2.Stitch, userProjects[1].Stitch);
        Assert.AreEqual(_testInitializeProject2.UserId, userProjects[1].UserId);
    }

    [TestMethod]
    public async Task CreateProjectAsync()
    {
        // Arrange
        Project project = new Project
        {
            Title = "New Project",
            Note = "This is a new test project.",
            Needle = "Size 9",
            YarnType = "Good Wool",
            Recipe = "New Test Recipe",
            Round = 12,
            Stitch = 10,
            UserId = _userId
        };

        // Act
        await _paaPindenAPIService.CreateProjectAsync(project);

        // Assert
        Project? createdProject = _paaPindenContextTest.Projects.FirstOrDefault(p => p.Title == project.Title);
        Assert.IsNotNull(createdProject);
        Assert.AreEqual(project.Title, createdProject.Title);
        Assert.AreEqual(project.Note, createdProject.Note);
        Assert.AreEqual(project.Needle, createdProject.Needle);
        Assert.AreEqual(project.YarnType, createdProject.YarnType);
        Assert.AreEqual(project.Recipe, createdProject.Recipe);
        Assert.AreEqual(project.Round, createdProject.Round);
        Assert.AreEqual(project.Stitch, createdProject.Stitch);
        Assert.AreEqual(project.UserId, createdProject.UserId);
    }

    [TestMethod]
    public async Task UpdateProjectAsync()
    {
        // Arrange
        Project project = new Project
        {
            Id = _testInitializeProject3.Id,
            Title = "Updated Project",
            Note = "This is an updated test project.",
            Needle = "Size 10",
            YarnType = "Better Wool",
            Recipe = "Updated Test Recipe",
            Round = 15,
            Stitch = 12,
            UserId = _userId
        };

        // Act
        await _paaPindenAPIService.UpdateProjectAsync(project);

        // Assert
        Project? updatedProject = await _paaPindenContextTest.Projects
    .AsNoTracking()
    .FirstOrDefaultAsync(p => p.Id == project.Id);
        Assert.IsNotNull(updatedProject);
        Assert.AreEqual(project.Title, updatedProject.Title);
        Assert.AreEqual(project.Note, updatedProject.Note);
        Assert.AreEqual(project.Needle, updatedProject.Needle);
        Assert.AreEqual(project.YarnType, updatedProject.YarnType);
        Assert.AreEqual(project.Recipe, updatedProject.Recipe);
        Assert.AreEqual(project.Round, updatedProject.Round);
        Assert.AreEqual(project.Stitch, updatedProject.Stitch);
        Assert.AreEqual(project.UserId, updatedProject.UserId);
    }

    [TestMethod]
    public async Task DeleteProjectAsync()
    {
        // Arrange
        int projectId = _testInitializeProject.Id;

        // Act
        await _paaPindenAPIService.DeleteProjectAsync(projectId);

        // Assert
        Project? deletedProject = _paaPindenContextTest.Projects.FirstOrDefault(p => p.Id == projectId);
        Assert.IsNull(deletedProject);
    }
}
