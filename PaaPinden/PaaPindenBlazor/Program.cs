using Microsoft.AspNetCore.Authentication.Cookies;
using MudBlazor.Services;
using PaaPindenBlazor.Components;
using PaaPindenBlazor.Models;
using PaaPindenBlazor.Services;
using PaaPindenBlazor.Services.AuthServices;

namespace PaaPindenBlazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddMudServices();
            builder.Services.AddSignalR();

            builder.Services.AddScoped<SessionService>();
            builder.Services.AddScoped<AccountService>();
            builder.Services.AddScoped<ChatNavigationState>();

            builder.Services.AddScoped<IIdentityAPIService, IdentityAPIService>();
            builder.Services.AddScoped<IPaaPindenAPIService, PaaPindenAPIService>();
            builder.Services.AddScoped<IChatAPIService, ChatAPIService>();
            builder.Services.AddScoped<IFileModelService, FileModelService>();
            builder.Services.AddScoped<IConversionService, ConversionService>();
            builder.Services.AddScoped<ISearchService, SearchService>();

            builder.Services.AddTransient<AuthHeaderHandler>();

            //whatever httpclient you make out of this includes sessions accesstoken
            builder.Services.AddHttpClient("PaaPindenClient", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7142/");
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            //new stuff, keeps track of current session
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            builder.Services.AddHttpContextAccessor();
            //end of new stuff

            //more new stuff, authentication via [Authorize] is kinda ass without an assigned authentication service
            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie();
            //end of new stuff

            builder.Services.AddAuthorization();
            builder.Services.AddCascadingAuthenticationState();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            //app.UseRouting();
            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();
            app.MapHub<ChatHub>("/chathub");


            app.Run();
        }
    }
}
