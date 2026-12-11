using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using PaaPindenAPI.Data;
using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly PaaPindenContext _paaPindenContext;

        public CommentRepository(PaaPindenContext paaPindenContext)
        {
            _paaPindenContext = paaPindenContext;
        }

        public async Task CreateCommentAsync(Comment comment, string loggedUserId)
        {
            if (comment.UserId != loggedUserId)
                throw new UnauthorizedAccessException();

            if (comment.Text == null || comment.Text == string.Empty)
                throw new ArgumentException();

            await _paaPindenContext.Comments.AddAsync(comment);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task DeleteCommentAsync(int id, string loggedUserId)
        {
            var comment = await _paaPindenContext.Comments.FindAsync(id);

            if (comment == null)
                throw new KeyNotFoundException();

            if (comment.UserId != loggedUserId)
                throw new UnauthorizedAccessException();
            
                _paaPindenContext.Comments.Remove(comment);
                await _paaPindenContext.SaveChangesAsync();
            
        }

        public async Task<Comment> GetCommentAsync(int id)
        {
            var comment = await _paaPindenContext.Comments.SingleOrDefaultAsync(c => c.Id == id);
            if (comment == null)
                throw new KeyNotFoundException();
            return comment;
        }

        public async Task<List<Comment>> GetAllPostCommentsAsync(int id)
        {
            var knittingPostComments = await _paaPindenContext.Comments.Where(c => c.CommentKnittingPostId == id).ToListAsync();
            if (knittingPostComments != null)
            {
                return knittingPostComments;
            }
            return null;
        }

        public async Task UpdateCommentAsync(Comment comment, string loggedUserId)
        {
            var changeComment = await GetCommentAsync(comment.Id);

            if (changeComment == null)
                throw new KeyNotFoundException();

            if (changeComment.UserId != loggedUserId)
                throw new UnauthorizedAccessException();

            changeComment.Text = comment.Text;

            await _paaPindenContext.SaveChangesAsync();

        }
    }
}
