using Microsoft.AspNetCore.Identity;
using PaaPindenAPI.Data;
using Shared.Models;

namespace PaaPindenBlazor.Services
{
    public class SearchService : ISearchService
    {
        public string SearchTerm { get; set; } = string.Empty;
        private readonly IPaaPindenAPIService _paaPindenAPIService;

        public SearchService(IPaaPindenAPIService paaPindenAPIService)
        {
            _paaPindenAPIService = paaPindenAPIService;
        }

        public async Task<List<KnittingPost>> SearchKnittingPosts(string searchTerm)
        {
            var knittingPosts = await _paaPindenAPIService.GetAllKnittingPostAsync();
            SearchTerm = searchTerm.Trim();
            var terms = SearchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (terms.Length == 0)
            {
                return new List<KnittingPost>();
            }

            return knittingPosts
                .Where(post => terms.Any(term =>
                    (post.Title?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (post.KnittingPostContent?.Text?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)))
                .ToList();
        }

        public async Task<List<User>> SearchUser(string searchTerm)
        {
            var users = await _paaPindenAPIService.GetUsersAsync();
            SearchTerm = searchTerm.Trim();
            var terms = SearchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (terms.Length == 0)
            {
                return new List<User>();
            }

            return users
                .Where(user => terms.Any(term =>
                    (user.UserName?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (user.Email?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)))
                .ToList();
        }
    }
}
