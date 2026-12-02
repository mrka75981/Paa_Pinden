using PaaPindenBlazor.Components;
using PaaPindenBlazor.Services;

namespace PaaPindenBlazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<IPaaPindenAPIService, PaaPindenAPIService>();

            builder.Services.AddScoped<IFileModelService, FileModelService>();

            builder.Services.AddScoped<IConversionService, ConversionService>();
            builder.Services.AddScoped<ISearchService, SearchService>();

            builder.Services.AddHttpClient("PaaPindenClient", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5044/");
            });

            // Add services to the container.
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();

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

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
