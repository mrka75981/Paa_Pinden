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
            SearchTerm = searchTerm.ToLower();
            string[] terms = SearchTerm.Split(" ");
            List<KnittingPost> found = new List<KnittingPost>();

            for (int i = 0; i < terms.Length; i++)
            {
                List<KnittingPost> foundPosts = knittingPosts.Where(p => p.Title.ToLower().Contains(terms[i]) || p.KnittingPostContent.Text.ToLower().Contains(terms[i])).ToList();
                foreach  (KnittingPost knittingPost in foundPosts)
                {
                    if (!found.Contains(knittingPost))
                    {
                        found.Add(knittingPost);
                    }
                }
            }
            return found;
        }

        // TO-DO: Add search functionality for users, when users are implemented
        public async Task<List<User>> SearchUser(string searchTerm)
        {
            var users = await _paaPindenAPIService.GetUsersAsync();

            SearchTerm = searchTerm.ToLower();
            string[] terms = SearchTerm.Split(" ");
            List<User> found = new List<User>();

            for (int i = 0; i < terms.Length; i++)
            {
                List<User> foundUsers = users.Where(u => u.UserName.ToLower().Contains(terms[i]) || u.Email.ToLower().Contains(terms[i])).ToList();
                foreach (User user in foundUsers)
                {
                    if (!found.Contains(user))
                    {
                        found.Add(user);
                    }
                }
            }
            return found;
        }
    }
}
