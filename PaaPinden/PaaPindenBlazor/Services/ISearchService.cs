using Shared.Models;

namespace PaaPindenBlazor.Services
{
    public interface ISearchService
    {
        string SearchTerm { get; set; }
        Task<List<KnittingPost>> SearchKnittingPosts(string searchTerm);
        //List<ApplicationUser> SearchUsers(string searchTerm);
    }
}
