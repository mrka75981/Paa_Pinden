
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Data;
using PaaPindenAPI.Repositories;
using Scalar.AspNetCore;
using System.Security.Claims;

namespace PaaPindenAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowPaaPindenBlazor", policy =>
                    policy.WithOrigins("https://localhost:7028")
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            builder.Services.AddControllers();

            builder.Services.AddIdentityCore<User>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<PaaPindenContext>()
                .AddApiEndpoints();

            builder.Services.AddAuthentication().AddBearerToken(IdentityConstants.BearerScheme);
            builder.Services.AddAuthorization();

            builder.Services.AddScoped<ICommentRepository, CommentRepository>();
            builder.Services.AddScoped<IKnittingPostRepository, KnittingPostRepository>();
            builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
<<<<<<< HEAD
            builder.Services.AddScoped<IChatRepository, ChatRepository>();
=======
            builder.Services.AddScoped<IUserRepository, UserRepository>();
>>>>>>> 5a38fb7df72afec2befdddda1087f13eb6c62514

            builder.Services.AddDbContext<PaaPindenContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("default")));
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowPaaPindenBlazor");

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapIdentityApi<User>();

            //minimal api endpoint because its the only one I need. 
            app.MapGet("/account/me", async (ClaimsPrincipal principal, UserManager<User> userManager) =>
            {
                User? user = await userManager.GetUserAsync(principal);

                string[] roles = Array.Empty<string>();
                if (user != null)
                {
                    string? userId = await userManager.GetUserIdAsync(user);
                    IList<string> assignedRoles = await userManager.GetRolesAsync(user);
                    roles = assignedRoles.ToArray();

                    return Results.Ok(new
                    {
                        UserId = userId,
                        Roles = roles
                    });
                }
                else
                {
                    return Results.NotFound();
                }
            }).RequireAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
