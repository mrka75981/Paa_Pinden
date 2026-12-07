using Microsoft.AspNetCore.Identity;
using PaaPindenAPI.Data;
using Shared.Models;

namespace PaaPindenBlazor.Services
{
    public interface ISearchService
    {
        string SearchTerm { get; set; }
        Task<List<KnittingPost>> SearchKnittingPosts(string searchTerm);
        Task<List<User>> SearchUser(string searchTerm);
    }
}
