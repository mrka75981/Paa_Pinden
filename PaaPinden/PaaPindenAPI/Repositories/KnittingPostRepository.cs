using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Data;
using Shared.Models;
using Shared.DTOs;

namespace PaaPindenAPI.Repositories
{
    public class KnittingPostRepository : IKnittingPostRepository
    {
        private readonly PaaPindenContext _paaPindenContext;

        public KnittingPostRepository(PaaPindenContext paaPindenContext)
        {
            _paaPindenContext = paaPindenContext;
        }

        public async Task CreateKnittingPostAsync(KnittingPost knittingPost)
        {
            if(knittingPost.Title == string.Empty || knittingPost.KnittingPostContent.Text == string.Empty)
                throw new ArgumentException();

            if (knittingPost.UserId == string.Empty)
                throw new ArgumentException();

            await _paaPindenContext.KnittingPosts.AddAsync(knittingPost);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task DeleteKnittingPostAsync(int id, string userId)
        {
            var knittingPost = await _paaPindenContext.KnittingPosts.FindAsync(id);

            if (knittingPost == null)
                throw new KeyNotFoundException();

            if (userId != knittingPost.UserId)
                throw new UnauthorizedAccessException();

            _paaPindenContext.KnittingPosts.Remove(knittingPost);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task<List<KnittingPost>> GetAllKnittingPostAsync()
        {
            List<KnittingPost> knittingPosts = await _paaPindenContext.KnittingPosts
                .Include(k => k.Comments)
                .Include(k => k.KnittingPostContent)
                .Include(k => k.KnittingPostContent.Videos)
                .Include(k => k.KnittingPostContent.Pictures).ToListAsync();

            return knittingPosts;
        }

        public async Task<KnittingPost> GetKnittingPostAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException();

            var knittingPost = await _paaPindenContext.KnittingPosts
                .Include(k => k.Comments)
                .Include(k => k.KnittingPostContent)
                .Include(k => k.KnittingPostContent.Videos)
                .Include(k => k.KnittingPostContent.Pictures)
                .SingleOrDefaultAsync(k => k.Id == id);

            if (knittingPost == null)
            throw new KeyNotFoundException();

            return knittingPost;
        }

        public async Task UpdateKnittingPostAsync(KnittingPost knittingPost)
        {

            if (knittingPost == null)
                throw new ArgumentException();

            var changeKnittingPost = await GetKnittingPostAsync(knittingPost.Id);

            if (changeKnittingPost == null)
                throw new KeyNotFoundException();

            changeKnittingPost.Title = knittingPost.Title;
            changeKnittingPost.KnittingPostContent = knittingPost.KnittingPostContent;

            await _paaPindenContext.SaveChangesAsync();
        }
    }
}
