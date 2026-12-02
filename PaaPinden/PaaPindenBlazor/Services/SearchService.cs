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
            SearchTerm = searchTerm.ToLower();
            return knittingPosts.Where(p => p.Title.Contains(SearchTerm) || p.KnittingPostContent.Text.Contains(SearchTerm)).ToList();
        }

        // TO-DO: Add search functionality for users, when users are implemented
    }
}
